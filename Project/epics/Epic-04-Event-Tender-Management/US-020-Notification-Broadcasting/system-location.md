# US-020: Notification Broadcasting - System Location

## Technical Implementation Details

### Frontend Implementation
- **Framework**: Next.js 14 with React 18 and TypeScript
- **Location**: `/src/pages/notifications` and `/src/components/notifications/`
- **Core Components**: `/src/components/notifications/`
  - `NotificationCenter.tsx` - Main notification center interface
  - `NotificationList.tsx` - List of user notifications
  - `NotificationItem.tsx` - Individual notification component
  - `NotificationPreferences.tsx` - User preference settings
  - `NotificationComposer.tsx` - Admin notification creation
  - `NotificationAnalytics.tsx` - Analytics dashboard
  - `RealTimeNotifications.tsx` - Real-time notification handler
  - `PushNotificationSetup.tsx` - Push notification configuration
  - `NotificationTemplates.tsx` - Template management
  - `BulkNotificationSender.tsx` - Bulk notification tools

### Backend Services
- **Notification Service**: `/src/services/notificationService.js`
- **Email Service**: `/src/services/emailService.js`
- **SMS Service**: `/src/services/smsService.js`
- **Push Service**: `/src/services/pushNotificationService.js`
- **Template Service**: `/src/services/templateService.js`
- **Analytics Service**: `/src/services/notificationAnalyticsService.js`
- **Queue Service**: `/src/services/notificationQueueService.js`
- **Targeting Service**: `/src/services/targetingService.js`

### Database Schema
```sql
-- Notification templates
CREATE TABLE notification_templates (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(100) NOT NULL,
    type VARCHAR(50) NOT NULL, -- email, sms, push, in_app
    category VARCHAR(50) NOT NULL,
    subject_template TEXT,
    body_template TEXT NOT NULL,
    variables JSONB,
    is_active BOOLEAN DEFAULT true,
    language VARCHAR(5) DEFAULT 'en',
    created_by UUID NOT NULL REFERENCES users(id),
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- User notification preferences
CREATE TABLE user_notification_preferences (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id),
    notification_type VARCHAR(50) NOT NULL,
    email_enabled BOOLEAN DEFAULT true,
    sms_enabled BOOLEAN DEFAULT false,
    push_enabled BOOLEAN DEFAULT true,
    in_app_enabled BOOLEAN DEFAULT true,
    frequency VARCHAR(20) DEFAULT 'instant', -- instant, daily, weekly
    quiet_hours_start TIME,
    quiet_hours_end TIME,
    timezone VARCHAR(50),
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW(),
    UNIQUE(user_id, notification_type)
);

-- Notification queue
CREATE TABLE notification_queue (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id),
    template_id UUID REFERENCES notification_templates(id),
    type VARCHAR(50) NOT NULL,
    channel VARCHAR(20) NOT NULL, -- email, sms, push, in_app
    subject TEXT,
    content TEXT NOT NULL,
    data JSONB,
    priority INTEGER DEFAULT 3, -- 1=critical, 2=high, 3=medium, 4=low
    status VARCHAR(20) DEFAULT 'pending', -- pending, processing, sent, failed
    scheduled_for TIMESTAMP DEFAULT NOW(),
    sent_at TIMESTAMP,
    attempts INTEGER DEFAULT 0,
    max_attempts INTEGER DEFAULT 3,
    error_message TEXT,
    created_at TIMESTAMP DEFAULT NOW()
);

-- Notification delivery tracking
CREATE TABLE notification_delivery (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    queue_id UUID NOT NULL REFERENCES notification_queue(id),
    user_id UUID NOT NULL REFERENCES users(id),
    channel VARCHAR(20) NOT NULL,
    status VARCHAR(20) NOT NULL, -- sent, delivered, opened, clicked, failed
    external_id VARCHAR(255), -- provider message ID
    delivery_time TIMESTAMP,
    opened_at TIMESTAMP,
    clicked_at TIMESTAMP,
    error_code VARCHAR(50),
    error_message TEXT,
    metadata JSONB
);

-- In-app notifications
CREATE TABLE in_app_notifications (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id),
    title VARCHAR(200) NOT NULL,
    content TEXT NOT NULL,
    type VARCHAR(50) NOT NULL,
    priority INTEGER DEFAULT 3,
    action_url TEXT,
    action_text VARCHAR(50),
    image_url TEXT,
    is_read BOOLEAN DEFAULT false,
    read_at TIMESTAMP,
    expires_at TIMESTAMP,
    created_at TIMESTAMP DEFAULT NOW()
);

-- Push notification tokens
CREATE TABLE push_notification_tokens (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id),
    device_token VARCHAR(500) NOT NULL,
    platform VARCHAR(20) NOT NULL, -- ios, android, web
    device_id VARCHAR(255),
    app_version VARCHAR(50),
    is_active BOOLEAN DEFAULT true,
    last_used TIMESTAMP DEFAULT NOW(),
    created_at TIMESTAMP DEFAULT NOW(),
    UNIQUE(device_token, platform)
);

-- Notification analytics
CREATE TABLE notification_analytics (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    date DATE NOT NULL,
    notification_type VARCHAR(50) NOT NULL,
    channel VARCHAR(20) NOT NULL,
    total_sent INTEGER DEFAULT 0,
    total_delivered INTEGER DEFAULT 0,
    total_opened INTEGER DEFAULT 0,
    total_clicked INTEGER DEFAULT 0,
    total_failed INTEGER DEFAULT 0,
    bounce_rate DECIMAL(5,2),
    open_rate DECIMAL(5,2),
    click_rate DECIMAL(5,2),
    created_at TIMESTAMP DEFAULT NOW(),
    UNIQUE(date, notification_type, channel)
);
```

### Notification Queue Processing
```javascript
// Redis-based notification queue processor
class NotificationQueueProcessor {
  constructor() {
    this.redis = new Redis(process.env.REDIS_URL);
    this.processors = {
      email: new EmailProcessor(),
      sms: new SMSProcessor(),
      push: new PushProcessor(),
      in_app: new InAppProcessor()
    };
  }
  
  async processQueue() {
    while (true) {
      try {
        // Get next notification from priority queue
        const notification = await this.redis.bzpopmin(
          'notification_queue:critical',
          'notification_queue:high', 
          'notification_queue:medium',
          'notification_queue:low',
          10
        );
        
        if (notification) {
          await this.processNotification(JSON.parse(notification[2]));
        }
      } catch (error) {
        console.error('Queue processing error:', error);
        await this.sleep(5000);
      }
    }
  }
  
  async processNotification(notification) {
    const processor = this.processors[notification.channel];
    if (!processor) {
      throw new Error(`No processor for channel: ${notification.channel}`);
    }
    
    try {
      await processor.send(notification);
      await this.markAsSent(notification.id);
    } catch (error) {
      await this.handleRetry(notification, error);
    }
  }
}
```

### Email Service Implementation
```javascript
// Email service using SendGrid
class EmailService {
  constructor() {
    this.sendgrid = require('@sendgrid/mail');
    this.sendgrid.setApiKey(process.env.SENDGRID_API_KEY);
  }
  
  async sendEmail(notification) {
    const msg = {
      to: notification.recipient_email,
      from: process.env.FROM_EMAIL,
      subject: notification.subject,
      html: notification.html_content,
      text: notification.text_content,
      tracking_settings: {
        click_tracking: { enable: true },
        open_tracking: { enable: true },
        subscription_tracking: { enable: false }
      },
      custom_args: {
        notification_id: notification.id,
        user_id: notification.user_id
      }
    };
    
    const response = await this.sendgrid.send(msg);
    return {
      external_id: response[0].headers['x-message-id'],
      status: 'sent'
    };
  }
  
  async handleWebhook(event) {
    // Handle SendGrid webhook events
    const { event: eventType, sg_message_id, timestamp } = event;
    
    await this.updateDeliveryStatus({
      external_id: sg_message_id,
      status: eventType,
      timestamp: new Date(timestamp * 1000)
    });
  }
}
```

### SMS Service Implementation
```javascript
// SMS service using Twilio
class SMSService {
  constructor() {
    this.twilio = require('twilio')(
      process.env.TWILIO_ACCOUNT_SID,
      process.env.TWILIO_AUTH_TOKEN
    );
  }
  
  async sendSMS(notification) {
    const message = await this.twilio.messages.create({
      body: notification.content,
      from: process.env.TWILIO_PHONE_NUMBER,
      to: notification.recipient_phone,
      statusCallback: `${process.env.API_URL}/webhooks/sms/status`,
      provideFeedback: true
    });
    
    return {
      external_id: message.sid,
      status: 'sent'
    };
  }
  
  async handleStatusWebhook(event) {
    const { MessageSid, MessageStatus, Timestamp } = event;
    
    await this.updateDeliveryStatus({
      external_id: MessageSid,
      status: MessageStatus,
      timestamp: new Date(Timestamp)
    });
  }
}
```

### Push Notification Service
```javascript
// Push notification service using Firebase
class PushNotificationService {
  constructor() {
    this.admin = require('firebase-admin');
    this.messaging = this.admin.messaging();
  }
  
  async sendPushNotification(notification) {
    const message = {
      token: notification.device_token,
      notification: {
        title: notification.title,
        body: notification.content,
        image: notification.image_url
      },
      data: {
        notification_id: notification.id,
        action_url: notification.action_url || '',
        type: notification.type
      },
      android: {
        priority: notification.priority === 1 ? 'high' : 'normal',
        notification: {
          channel_id: 'fa3al_notifications',
          sound: 'default'
        }
      },
      apns: {
        payload: {
          aps: {
            sound: 'default',
            badge: notification.badge_count || 0,
            'content-available': 1
          }
        }
      }
    };
    
    const response = await this.messaging.send(message);
    return {
      external_id: response,
      status: 'sent'
    };
  }
}
```

### Real-time Notification Handler
```typescript
// WebSocket-based real-time notifications
class RealTimeNotificationHandler {
  private io: Server;
  private userSockets: Map<string, string[]> = new Map();
  
  constructor(server: any) {
    this.io = new Server(server, {
      cors: {
        origin: process.env.FRONTEND_URL,
        credentials: true
      }
    });
    
    this.setupSocketHandlers();
  }
  
  setupSocketHandlers() {
    this.io.on('connection', (socket) => {
      socket.on('user_connected', (userId: string) => {
        this.addUserSocket(userId, socket.id);
        socket.join(`user_${userId}`);
      });
      
      socket.on('mark_notification_read', async (notificationId: string) => {
        await this.markNotificationAsRead(notificationId);
      });
      
      socket.on('disconnect', () => {
        this.removeUserSocket(socket.id);
      });
    });
  }
  
  async sendRealTimeNotification(userId: string, notification: any) {
    this.io.to(`user_${userId}`).emit('new_notification', notification);
    
    // Update unread count
    const unreadCount = await this.getUnreadCount(userId);
    this.io.to(`user_${userId}`).emit('unread_count_updated', unreadCount);
  }
}
```

### API Endpoints
```
# User Notifications
GET    /api/v1/notifications
POST   /api/v1/notifications/mark-read
POST   /api/v1/notifications/mark-all-read
DELETE /api/v1/notifications/:notificationId
GET    /api/v1/notifications/unread-count

# Notification Preferences
GET    /api/v1/notifications/preferences
PUT    /api/v1/notifications/preferences
POST   /api/v1/notifications/preferences/reset

# Admin Notification Management
POST   /api/v1/admin/notifications/send
POST   /api/v1/admin/notifications/bulk-send
GET    /api/v1/admin/notifications/templates
POST   /api/v1/admin/notifications/templates
PUT    /api/v1/admin/notifications/templates/:templateId

# Notification Analytics
GET    /api/v1/admin/notifications/analytics
GET    /api/v1/admin/notifications/delivery-report
POST   /api/v1/admin/notifications/analytics/export

# Push Notification Management
POST   /api/v1/notifications/register-device
DELETE /api/v1/notifications/unregister-device
PUT    /api/v1/notifications/update-device-token

# Webhooks
POST   /api/v1/webhooks/sendgrid
POST   /api/v1/webhooks/twilio
POST   /api/v1/webhooks/firebase
```

### Caching Strategy
```javascript
// Multi-level caching for notifications
const notificationCache = {
  // Level 1: In-memory for user preferences
  userPreferences: new Map(),
  
  // Level 2: Redis for templates and settings
  templates: redis,
  
  async getUserPreferences(userId) {
    // Try L1 cache
    if (this.userPreferences.has(userId)) {
      return this.userPreferences.get(userId);
    }
    
    // Try L2 cache
    const cached = await this.templates.get(`user_prefs:${userId}`);
    if (cached) {
      const prefs = JSON.parse(cached);
      this.userPreferences.set(userId, prefs);
      return prefs;
    }
    
    // Fetch from database
    const prefs = await db.getUserNotificationPreferences(userId);
    this.userPreferences.set(userId, prefs);
    await this.templates.setex(`user_prefs:${userId}`, 3600, JSON.stringify(prefs));
    
    return prefs;
  }
};
```

### Machine Learning for Optimization
```python
# ML service for notification optimization
class NotificationOptimizer:
    def __init__(self):
        self.model = self.load_trained_model()
        self.feature_pipeline = self.build_feature_pipeline()
    
    def optimize_send_time(self, user_id, notification_type):
        # Get user behavior features
        features = self.get_user_features(user_id, notification_type)
        
        # Predict optimal send times
        optimal_times = self.model.predict_optimal_times(features)
        
        return {
            'best_time': optimal_times[0],
            'alternative_times': optimal_times[1:3],
            'confidence': self.model.predict_confidence(features)
        }
    
    def predict_engagement(self, user_id, notification_content):
        features = self.extract_content_features(notification_content)
        user_features = self.get_user_engagement_history(user_id)
        
        combined_features = np.concatenate([features, user_features])
        
        return {
            'open_probability': self.model.predict_open_rate(combined_features),
            'click_probability': self.model.predict_click_rate(combined_features),
            'engagement_score': self.model.predict_engagement(combined_features)
        }
```

### Performance Monitoring
- **Real-time Metrics**: Monitor delivery rates, latency, and error rates
- **Queue Monitoring**: Track queue depth and processing times
- **Channel Performance**: Monitor performance by delivery channel
- **User Engagement**: Track open rates, click rates, and conversions
- **System Health**: Monitor database performance and API response times
- **Alert System**: Real-time alerts for system issues and performance degradation