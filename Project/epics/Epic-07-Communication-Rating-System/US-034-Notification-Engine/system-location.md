# System Location - US-034: Notification Engine

## Frontend Implementation

### Next.js 14 Application Structure
```
src/
├── app/
│   ├── notifications/
│   │   ├── page.tsx                  # Notification center main page
│   │   ├── preferences/
│   │   │   └── page.tsx              # Notification preferences
│   │   ├── history/
│   │   │   └── page.tsx              # Notification history
│   │   └── components/
│   │       ├── NotificationCenter.tsx # Main notification interface
│   │       ├── NotificationList.tsx   # List of notifications
│   │       ├── PreferencesPanel.tsx   # Settings panel
│   │       └── NotificationToast.tsx  # Toast notifications
│   └── api/
│       └── notifications/
│           ├── route.ts              # Notification CRUD operations
│           ├── send/
│           │   └── route.ts          # Send notification endpoint
│           ├── preferences/
│           │   └── route.ts          # User preferences management
│           ├── mark-read/
│           │   └── route.ts          # Mark notifications as read
│           ├── subscribe/
│           │   └── route.ts          # Push notification subscription
│           ├── unsubscribe/
│           │   └── route.ts          # Unsubscribe management
│           └── webhook/
│               └── route.ts          # External service webhooks
```

### React Components Architecture
```
src/components/notifications/
├── NotificationUI/
│   ├── NotificationBell.tsx         # Header notification bell
│   ├── NotificationDropdown.tsx     # Dropdown notification list
│   ├── NotificationToast.tsx        # Toast notification component
│   ├── NotificationBanner.tsx       # System-wide banner notifications
│   └── NotificationCenter.tsx       # Full notification management
├── PreferencesUI/
│   ├── PreferencesForm.tsx          # Notification preferences form
│   ├── ChannelSettings.tsx          # Channel-specific settings
│   ├── CategorySettings.tsx         # Category-based preferences
│   ├── ScheduleSettings.tsx         # Timing and scheduling
│   └── DeviceManagement.tsx         # Push notification devices
├── NotificationDisplay/
│   ├── NotificationCard.tsx         # Individual notification display
│   ├── NotificationList.tsx         # Paginated notification list
│   ├── NotificationFilter.tsx       # Filter and search interface
│   ├── BulkActions.tsx             # Multi-select actions
│   └── NotificationDetail.tsx       # Detailed notification view
├── RealTime/
│   ├── WebSocketProvider.tsx        # Real-time connection management
│   ├── PushNotificationManager.tsx # Service worker integration
│   ├── OnlineStatusProvider.tsx     # User online status tracking
│   └── NotificationQueue.tsx        # Offline notification queuing
└── Analytics/
    ├── DeliveryStatus.tsx           # Notification delivery tracking
    ├── EngagementMetrics.tsx        # User engagement analytics
    ├── ChannelPerformance.tsx       # Channel effectiveness metrics
    └── NotificationInsights.tsx     # AI-powered insights
```

### State Management (Zustand)
```typescript
// src/stores/notificationStore.ts
interface NotificationStore {
  // Notifications state
  notifications: Notification[];
  unreadCount: number;
  preferences: NotificationPreferences;
  
  // UI state
  showToast: boolean;
  currentToast: ToastNotification | null;
  isConnected: boolean;
  lastSyncTime: Date;
  
  // Real-time state
  webSocketConnection: WebSocket | null;
  pushSubscription: PushSubscription | null;
  
  // Actions
  loadNotifications: (page?: number, filters?: NotificationFilters) => Promise<Notification[]>;
  markAsRead: (notificationIds: string[]) => Promise<void>;
  markAllAsRead: () => Promise<void>;
  deleteNotifications: (notificationIds: string[]) => Promise<void>;
  updatePreferences: (preferences: Partial<NotificationPreferences>) => Promise<void>;
  subscribeToRealTime: () => void;
  unsubscribeFromRealTime: () => void;
  showToastNotification: (notification: ToastNotification) => void;
  dismissToast: () => void;
  syncOfflineNotifications: () => Promise<void>;
}

interface Notification {
  id: string;
  userId: string;
  type: NotificationType;
  category: NotificationCategory;
  title: string;
  message: string;
  metadata: NotificationMetadata;
  channels: DeliveryChannel[];
  isRead: boolean;
  isUrgent: boolean;
  createdAt: Date;
  readAt?: Date;
  expiresAt?: Date;
  actions: NotificationAction[];
  relatedEntityId?: string;
  relatedEntityType?: string;
}

interface NotificationPreferences {
  emailEnabled: boolean;
  pushEnabled: boolean;
  smsEnabled: boolean;
  inAppEnabled: boolean;
  quietHoursStart: string;
  quietHoursEnd: string;
  emailFrequency: 'immediate' | 'hourly' | 'daily' | 'weekly';
  language: 'ar' | 'en';
  categories: Record<NotificationCategory, CategoryPreferences>;
}
```

## Backend Implementation

### Node.js Notification Service Structure
```
backend/
├── src/
│   ├── modules/notifications/
│   │   ├── controllers/
│   │   │   ├── notificationController.ts    # Main notification API
│   │   │   ├── preferencesController.ts     # User preferences
│   │   │   ├── deliveryController.ts        # Delivery management
│   │   │   ├── webhookController.ts         # External webhooks
│   │   │   └── analyticsController.ts       # Notification analytics
│   │   ├── services/
│   │   │   ├── NotificationService.ts       # Core notification logic
│   │   │   ├── DeliveryService.ts          # Multi-channel delivery
│   │   │   ├── TemplateService.ts          # Template management
│   │   │   ├── PreferencesService.ts       # User preferences
│   │   │   ├── SchedulingService.ts        # Notification scheduling
│   │   │   ├── AnalyticsService.ts         # Delivery analytics
│   │   │   └── PersonalizationService.ts    # Content personalization
│   │   ├── channels/
│   │   │   ├── EmailChannel.ts             # Email delivery
│   │   │   ├── SMSChannel.ts               # SMS delivery
│   │   │   ├── PushChannel.ts              # Push notifications
│   │   │   ├── InAppChannel.ts             # In-app notifications
│   │   │   ├── WhatsAppChannel.ts          # WhatsApp integration
│   │   │   └── WebhookChannel.ts           # Webhook delivery
│   │   ├── models/
│   │   │   ├── Notification.ts             # Notification entity
│   │   │   ├── NotificationTemplate.ts     # Template entity
│   │   │   ├── UserPreferences.ts          # Preferences entity
│   │   │   ├── DeliveryLog.ts              # Delivery tracking
│   │   │   ├── NotificationQueue.ts        # Queue management
│   │   │   └── AnalyticsData.ts            # Analytics entity
│   │   ├── processors/
│   │   │   ├── NotificationProcessor.ts    # Main processing logic
│   │   │   ├── BatchProcessor.ts           # Batch processing
│   │   │   ├── ScheduledProcessor.ts       # Scheduled notifications
│   │   │   └── RetryProcessor.ts           # Failed notification retries
│   │   ├── validators/
│   │   │   ├── notificationValidator.ts    # Notification validation
│   │   │   ├── preferencesValidator.ts     # Preferences validation
│   │   │   └── templateValidator.ts        # Template validation
│   │   └── middleware/
│   │       ├── notificationAuth.ts         # Authorization middleware
│   │       ├── rateLimiter.ts              # Rate limiting
│   │       ├── contentFilter.ts            # Content filtering
│   │       └── deliveryTracker.ts          # Delivery tracking
│   ├── websocket/
│   │   └── notificationSocket.ts           # Real-time notifications
│   ├── workers/
│   │   ├── emailWorker.ts                  # Email delivery worker
│   │   ├── smsWorker.ts                    # SMS delivery worker
│   │   ├── pushWorker.ts                   # Push notification worker
│   │   └── analyticsWorker.ts              # Analytics processing
│   └── jobs/
│       ├── notificationScheduler.ts        # Scheduled notifications
│       ├── digestProcessor.ts              # Email digest generation
│       ├── cleanupProcessor.ts             # Old notification cleanup
│       └── analyticsAggregator.ts          # Analytics aggregation
```

### API Endpoints
```
Base URL: /api/v1/notifications

GET    /notifications                   # Get user's notifications
POST   /notifications                   # Create new notification
PUT    /notifications/:id/read         # Mark notification as read
PUT    /notifications/mark-all-read    # Mark all as read
DELETE /notifications/:id              # Delete notification
DELETE /notifications/bulk             # Bulk delete notifications

GET    /preferences                    # Get notification preferences
PUT    /preferences                    # Update notification preferences
POST   /preferences/reset              # Reset to default preferences

POST   /send                           # Send notification (admin)
POST   /send/bulk                      # Send bulk notifications (admin)
POST   /send/broadcast                 # Broadcast to all users (admin)

GET    /templates                      # Get notification templates
POST   /templates                      # Create template (admin)
PUT    /templates/:id                  # Update template (admin)

GET    /analytics/delivery             # Delivery analytics
GET    /analytics/engagement           # User engagement metrics
GET    /analytics/channel-performance  # Channel performance data

POST   /webhook/email-delivery         # Email service webhooks
POST   /webhook/sms-delivery          # SMS service webhooks
POST   /webhook/push-delivery         # Push service webhooks

POST   /subscribe/push                # Subscribe to push notifications
DELETE /unsubscribe/push              # Unsubscribe from push
POST   /subscribe/email               # Subscribe to email
DELETE /unsubscribe/email             # Unsubscribe from email

GET    /history                       # Notification history
GET    /stats                         # User notification statistics
```

## Database Schema (PostgreSQL)

### Notification Tables
```sql
-- Main notifications table
CREATE TABLE notifications (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID REFERENCES users(id) ON DELETE CASCADE,
    type VARCHAR(50) NOT NULL,
    category VARCHAR(50) NOT NULL,
    title VARCHAR(200) NOT NULL,
    message TEXT NOT NULL,
    metadata JSONB DEFAULT '{}',
    priority INTEGER DEFAULT 1, -- 1=low, 2=normal, 3=high, 4=urgent, 5=critical
    is_read BOOLEAN DEFAULT FALSE,
    is_archived BOOLEAN DEFAULT FALSE,
    related_entity_type VARCHAR(50),
    related_entity_id UUID,
    expires_at TIMESTAMP WITH TIME ZONE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    read_at TIMESTAMP WITH TIME ZONE,
    archived_at TIMESTAMP WITH TIME ZONE,
    source VARCHAR(100) DEFAULT 'system',
    reference_id VARCHAR(100),
    actions JSONB DEFAULT '[]'
);

-- User notification preferences
CREATE TABLE user_notification_preferences (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID REFERENCES users(id) ON DELETE CASCADE,
    email_enabled BOOLEAN DEFAULT TRUE,
    push_enabled BOOLEAN DEFAULT TRUE,
    sms_enabled BOOLEAN DEFAULT FALSE,
    in_app_enabled BOOLEAN DEFAULT TRUE,
    quiet_hours_start TIME DEFAULT '22:00',
    quiet_hours_end TIME DEFAULT '07:00',
    timezone VARCHAR(50) DEFAULT 'Asia/Riyadh',
    email_frequency VARCHAR(20) DEFAULT 'daily',
    language VARCHAR(5) DEFAULT 'ar',
    categories JSONB DEFAULT '{}',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    updated_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    UNIQUE(user_id)
);

-- Notification delivery tracking
CREATE TABLE notification_deliveries (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    notification_id UUID REFERENCES notifications(id) ON DELETE CASCADE,
    channel VARCHAR(20) NOT NULL, -- 'email', 'sms', 'push', 'in_app', 'webhook'
    status VARCHAR(20) DEFAULT 'pending', -- 'pending', 'sent', 'delivered', 'failed', 'bounced'
    recipient VARCHAR(255) NOT NULL, -- email, phone, device_id, etc.
    sent_at TIMESTAMP WITH TIME ZONE,
    delivered_at TIMESTAMP WITH TIME ZONE,
    failed_at TIMESTAMP WITH TIME ZONE,
    error_message TEXT,
    retry_count INTEGER DEFAULT 0,
    external_id VARCHAR(255), -- tracking ID from external service
    cost_amount DECIMAL(10,4), -- delivery cost (e.g., SMS cost)
    metadata JSONB DEFAULT '{}'
);

-- Notification templates
CREATE TABLE notification_templates (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(100) NOT NULL,
    type VARCHAR(50) NOT NULL,
    category VARCHAR(50) NOT NULL,
    language VARCHAR(5) NOT NULL,
    channel VARCHAR(20) NOT NULL,
    subject_template TEXT,
    body_template TEXT NOT NULL,
    html_template TEXT,
    variables JSONB DEFAULT '[]',
    is_active BOOLEAN DEFAULT TRUE,
    version INTEGER DEFAULT 1,
    created_by UUID REFERENCES users(id),
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    updated_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    UNIQUE(name, type, language, channel, version)
);

-- Notification queue for processing
CREATE TABLE notification_queue (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    notification_id UUID REFERENCES notifications(id) ON DELETE CASCADE,
    channel VARCHAR(20) NOT NULL,
    scheduled_for TIMESTAMP WITH TIME ZONE NOT NULL,
    priority INTEGER DEFAULT 1,
    status VARCHAR(20) DEFAULT 'pending',
    retry_count INTEGER DEFAULT 0,
    max_retries INTEGER DEFAULT 3,
    last_attempted TIMESTAMP WITH TIME ZONE,
    error_message TEXT,
    metadata JSONB DEFAULT '{}'
);

-- Push notification subscriptions
CREATE TABLE push_subscriptions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID REFERENCES users(id) ON DELETE CASCADE,
    endpoint TEXT NOT NULL,
    p256dh_key TEXT NOT NULL,
    auth_key TEXT NOT NULL,
    user_agent TEXT,
    device_type VARCHAR(50),
    is_active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    last_used TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    UNIQUE(user_id, endpoint)
);

-- Email/SMS unsubscribe tokens
CREATE TABLE unsubscribe_tokens (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID REFERENCES users(id) ON DELETE CASCADE,
    channel VARCHAR(20) NOT NULL, -- 'email' or 'sms'
    token VARCHAR(255) NOT NULL,
    category VARCHAR(50), -- specific category to unsubscribe from
    expires_at TIMESTAMP WITH TIME ZONE,
    used_at TIMESTAMP WITH TIME ZONE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    UNIQUE(token)
);

-- Notification analytics aggregations
CREATE TABLE notification_analytics (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    date DATE NOT NULL,
    hour INTEGER, -- for hourly aggregations
    channel VARCHAR(20) NOT NULL,
    type VARCHAR(50) NOT NULL,
    category VARCHAR(50) NOT NULL,
    notifications_sent INTEGER DEFAULT 0,
    notifications_delivered INTEGER DEFAULT 0,
    notifications_opened INTEGER DEFAULT 0,
    notifications_clicked INTEGER DEFAULT 0,
    notifications_failed INTEGER DEFAULT 0,
    total_cost DECIMAL(10,4) DEFAULT 0,
    unique_recipients INTEGER DEFAULT 0,
    UNIQUE(date, hour, channel, type, category)
);

-- User notification statistics
CREATE TABLE user_notification_stats (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID REFERENCES users(id) ON DELETE CASCADE,
    date DATE NOT NULL,
    notifications_received INTEGER DEFAULT 0,
    notifications_read INTEGER DEFAULT 0,
    notifications_clicked INTEGER DEFAULT 0,
    average_read_time INTERVAL,
    preferred_channels JSONB DEFAULT '[]',
    UNIQUE(user_id, date)
);

-- Notification rate limiting
CREATE TABLE notification_rate_limits (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    identifier VARCHAR(255) NOT NULL, -- user_id, ip_address, etc.
    identifier_type VARCHAR(50) NOT NULL, -- 'user', 'ip', 'api_key'
    channel VARCHAR(20) NOT NULL,
    window_start TIMESTAMP WITH TIME ZONE NOT NULL,
    window_duration INTERVAL NOT NULL,
    request_count INTEGER DEFAULT 0,
    limit_count INTEGER NOT NULL,
    UNIQUE(identifier, identifier_type, channel, window_start)
);
```

### Database Indexes
```sql
-- Performance indexes
CREATE INDEX idx_notifications_user_created ON notifications(user_id, created_at DESC);
CREATE INDEX idx_notifications_user_unread ON notifications(user_id, is_read, created_at DESC);
CREATE INDEX idx_notifications_type_category ON notifications(type, category);
CREATE INDEX idx_notifications_expires ON notifications(expires_at) WHERE expires_at IS NOT NULL;
CREATE INDEX idx_deliveries_notification ON notification_deliveries(notification_id);
CREATE INDEX idx_deliveries_status_channel ON notification_deliveries(status, channel);
CREATE INDEX idx_queue_scheduled ON notification_queue(scheduled_for, priority DESC) WHERE status = 'pending';
CREATE INDEX idx_queue_retry ON notification_queue(last_attempted, retry_count) WHERE status = 'failed';
CREATE INDEX idx_push_subscriptions_user ON push_subscriptions(user_id, is_active);
CREATE INDEX idx_analytics_date_channel ON notification_analytics(date, channel);
CREATE INDEX idx_user_stats_date ON user_notification_stats(user_id, date);
CREATE INDEX idx_rate_limits_lookup ON notification_rate_limits(identifier, identifier_type, channel);

-- Cleanup indexes
CREATE INDEX idx_notifications_cleanup ON notifications(created_at) WHERE is_archived = TRUE;
CREATE INDEX idx_deliveries_cleanup ON notification_deliveries(sent_at);
```

## Message Queue System (Redis/Bull)

### Queue Configuration
```typescript
// Queue setup for different notification channels
import { Queue, Worker } from 'bullmq';
import Redis from 'ioredis';

const redis = new Redis({
  host: process.env.REDIS_HOST,
  port: parseInt(process.env.REDIS_PORT || '6379'),
  password: process.env.REDIS_PASSWORD,
  db: 3 // Dedicated database for notifications
});

// Queue definitions
export const emailQueue = new Queue('email-notifications', {
  connection: redis,
  defaultJobOptions: {
    removeOnComplete: 100,
    removeOnFail: 50,
    attempts: 3,
    backoff: {
      type: 'exponential',
      delay: 2000
    }
  }
});

export const smsQueue = new Queue('sms-notifications', {
  connection: redis,
  defaultJobOptions: {
    removeOnComplete: 100,
    removeOnFail: 50,
    attempts: 5,
    backoff: {
      type: 'exponential',
      delay: 5000
    }
  }
});

export const pushQueue = new Queue('push-notifications', {
  connection: redis,
  defaultJobOptions: {
    removeOnComplete: 200,
    removeOnFail: 100,
    attempts: 3,
    backoff: {
      type: 'exponential',
      delay: 1000
    }
  }
});

// High priority queue for urgent notifications
export const urgentQueue = new Queue('urgent-notifications', {
  connection: redis,
  defaultJobOptions: {
    removeOnComplete: 50,
    removeOnFail: 50,
    attempts: 5,
    backoff: {
      type: 'exponential',
      delay: 500
    },
    priority: 10
  }
});
```

### Worker Implementation
```typescript
// Email worker
const emailWorker = new Worker('email-notifications', async (job) => {
  const { notificationId, recipient, templateData } = job.data;
  
  try {
    const result = await EmailService.sendEmail({
      to: recipient,
      template: templateData.template,
      data: templateData.data,
      language: templateData.language
    });
    
    await NotificationDelivery.create({
      notificationId,
      channel: 'email',
      status: 'sent',
      recipient,
      sentAt: new Date(),
      externalId: result.messageId
    });
    
    return { success: true, messageId: result.messageId };
  } catch (error) {
    await NotificationDelivery.create({
      notificationId,
      channel: 'email',
      status: 'failed',
      recipient,
      failedAt: new Date(),
      errorMessage: error.message
    });
    
    throw error;
  }
}, { connection: redis });

// SMS worker
const smsWorker = new Worker('sms-notifications', async (job) => {
  const { notificationId, recipient, message, language } = job.data;
  
  try {
    const result = await SMSService.sendSMS({
      to: recipient,
      message,
      language
    });
    
    await NotificationDelivery.create({
      notificationId,
      channel: 'sms',
      status: 'sent',
      recipient,
      sentAt: new Date(),
      externalId: result.sid,
      costAmount: result.cost
    });
    
    return { success: true, sid: result.sid };
  } catch (error) {
    await NotificationDelivery.create({
      notificationId,
      channel: 'sms',
      status: 'failed',
      recipient,
      failedAt: new Date(),
      errorMessage: error.message
    });
    
    throw error;
  }
}, { connection: redis });
```

## Real-time Communication (WebSocket)

### WebSocket Server Setup
```typescript
// Real-time notification server
import { Server } from 'socket.io';
import jwt from 'jsonwebtoken';

const io = new Server(server, {
  cors: {
    origin: process.env.FRONTEND_URL,
    credentials: true
  },
  transports: ['websocket', 'polling']
});

// Authentication middleware
io.use(async (socket, next) => {
  try {
    const token = socket.handshake.auth.token;
    const decoded = jwt.verify(token, process.env.JWT_SECRET);
    const user = await User.findById(decoded.userId);
    
    socket.userId = user.id;
    socket.userRole = user.role;
    socket.join(`user:${user.id}`);
    
    next();
  } catch (error) {
    next(new Error('Authentication failed'));
  }
});

// Connection handling
io.on('connection', (socket) => {
  console.log(`User ${socket.userId} connected`);
  
  // Mark user as online
  UserPresence.setOnline(socket.userId);
  
  // Send pending notifications
  socket.on('request:notifications', async () => {
    const notifications = await NotificationService.getPendingNotifications(socket.userId);
    socket.emit('notifications:batch', notifications);
  });
  
  // Mark notifications as read
  socket.on('notification:read', async (notificationIds) => {
    await NotificationService.markAsRead(socket.userId, notificationIds);
    socket.emit('notification:read_confirmed', notificationIds);
  });
  
  // Handle disconnection
  socket.on('disconnect', () => {
    console.log(`User ${socket.userId} disconnected`);
    UserPresence.setOffline(socket.userId);
  });
});

// Notification broadcasting
export class RealTimeNotificationService {
  static async sendToUser(userId: string, notification: Notification) {
    io.to(`user:${userId}`).emit('notification:new', notification);
  }
  
  static async sendToRole(role: string, notification: Notification) {
    io.to(`role:${role}`).emit('notification:broadcast', notification);
  }
  
  static async sendSystemNotification(notification: Notification) {
    io.emit('notification:system', notification);
  }
}
```

## External Service Integrations

### Email Service Integration (AWS SES)
```typescript
import AWS from 'aws-sdk';

export class EmailService {
  private ses: AWS.SES;
  
  constructor() {
    this.ses = new AWS.SES({
      region: 'me-south-1', // Saudi Arabia region
      accessKeyId: process.env.AWS_ACCESS_KEY_ID,
      secretAccessKey: process.env.AWS_SECRET_ACCESS_KEY
    });
  }
  
  async sendEmail(params: EmailParams): Promise<EmailResult> {
    const template = await TemplateService.getTemplate({
      type: params.template,
      language: params.language,
      channel: 'email'
    });
    
    const renderedContent = await TemplateService.renderTemplate(template, params.data);
    
    const emailParams = {
      Source: process.env.FROM_EMAIL,
      Destination: {
        ToAddresses: [params.to]
      },
      Message: {
        Subject: {
          Data: renderedContent.subject,
          Charset: params.language === 'ar' ? 'UTF-8' : 'UTF-8'
        },
        Body: {
          Html: {
            Data: renderedContent.html,
            Charset: 'UTF-8'
          },
          Text: {
            Data: renderedContent.text,
            Charset: 'UTF-8'
          }
        }
      },
      ConfigurationSetName: 'notification-tracking'
    };
    
    const result = await this.ses.sendEmail(emailParams).promise();
    
    return {
      messageId: result.MessageId,
      success: true
    };
  }
}
```

### SMS Service Integration (Twilio)
```typescript
import twilio from 'twilio';

export class SMSService {
  private client: twilio.Twilio;
  
  constructor() {
    this.client = twilio(
      process.env.TWILIO_ACCOUNT_SID,
      process.env.TWILIO_AUTH_TOKEN
    );
  }
  
  async sendSMS(params: SMSParams): Promise<SMSResult> {
    try {
      const message = await this.client.messages.create({
        body: params.message,
        from: process.env.TWILIO_PHONE_NUMBER,
        to: params.to,
        statusCallback: `${process.env.API_URL}/api/notifications/webhook/sms-delivery`
      });
      
      return {
        sid: message.sid,
        success: true,
        cost: parseFloat(message.price || '0')
      };
    } catch (error) {
      throw new Error(`SMS delivery failed: ${error.message}`);
    }
  }
  
  async getDeliveryStatus(sid: string): Promise<DeliveryStatus> {
    const message = await this.client.messages(sid).fetch();
    return {
      status: message.status,
      updatedAt: message.dateUpdated
    };
  }
}
```

### Push Notification Service (Firebase)
```typescript
import admin from 'firebase-admin';

export class PushNotificationService {
  private messaging: admin.messaging.Messaging;
  
  constructor() {
    if (!admin.apps.length) {
      admin.initializeApp({
        credential: admin.credential.cert({
          projectId: process.env.FIREBASE_PROJECT_ID,
          clientEmail: process.env.FIREBASE_CLIENT_EMAIL,
          privateKey: process.env.FIREBASE_PRIVATE_KEY?.replace(/\\n/g, '\n')
        })
      });
    }
    
    this.messaging = admin.messaging();
  }
  
  async sendToDevice(token: string, notification: PushNotificationData): Promise<string> {
    const message = {
      token,
      notification: {
        title: notification.title,
        body: notification.body,
        imageUrl: notification.imageUrl
      },
      data: notification.data,
      android: {
        priority: 'high' as const,
        notification: {
          icon: 'ic_notification',
          color: '#1976d2',
          sound: 'default'
        }
      },
      apns: {
        payload: {
          aps: {
            badge: notification.badge,
            sound: 'default'
          }
        }
      },
      webpush: {
        notification: {
          icon: '/icons/notification-icon.png',
          badge: '/icons/badge-icon.png',
          requireInteraction: notification.requireInteraction
        }
      }
    };
    
    const result = await this.messaging.send(message);
    return result;
  }
  
  async sendToMultipleDevices(tokens: string[], notification: PushNotificationData): Promise<admin.messaging.BatchResponse> {
    const message = {
      tokens,
      notification: {
        title: notification.title,
        body: notification.body
      },
      data: notification.data
    };
    
    const response = await this.messaging.sendMulticast(message);
    
    // Handle failed tokens
    if (response.failureCount > 0) {
      const failedTokens: string[] = [];
      response.responses.forEach((resp, idx) => {
        if (!resp.success) {
          failedTokens.push(tokens[idx]);
        }
      });
      
      // Remove invalid tokens from database
      await this.removeInvalidTokens(failedTokens);
    }
    
    return response;
  }
  
  private async removeInvalidTokens(tokens: string[]): Promise<void> {
    await PushSubscription.destroy({
      where: {
        endpoint: {
          [Op.in]: tokens
        }
      }
    });
  }
}
```

## Analytics and Monitoring

### Notification Analytics Service
```typescript
export class NotificationAnalyticsService {
  async trackDelivery(notificationId: string, channel: string, status: string, metadata: any = {}): Promise<void> {
    await NotificationDelivery.update(
      { 
        status,
        deliveredAt: status === 'delivered' ? new Date() : null,
        metadata
      },
      { where: { notificationId, channel } }
    );
    
    // Update aggregated analytics
    await this.updateAnalyticsAggregation(notificationId, channel, status);
  }
  
  async trackEngagement(notificationId: string, action: string, metadata: any = {}): Promise<void> {
    const notification = await Notification.findById(notificationId);
    
    if (action === 'opened') {
      await Notification.update(
        { readAt: new Date() },
        { where: { id: notificationId } }
      );
    }
    
    // Track in analytics
    await NotificationEngagement.create({
      notificationId,
      action,
      metadata,
      timestamp: new Date()
    });
  }
  
  async generateDeliveryReport(timeframe: string): Promise<DeliveryReport> {
    const report = await NotificationAnalytics.findAll({
      where: {
        date: {
          [Op.gte]: this.getTimeframeStart(timeframe)
        }
      },
      group: ['channel', 'type'],
      attributes: [
        'channel',
        'type',
        [sequelize.fn('SUM', sequelize.col('notifications_sent')), 'totalSent'],
        [sequelize.fn('SUM', sequelize.col('notifications_delivered')), 'totalDelivered'],
        [sequelize.fn('SUM', sequelize.col('notifications_opened')), 'totalOpened'],
        [sequelize.fn('SUM', sequelize.col('notifications_failed')), 'totalFailed']
      ]
    });
    
    return this.formatDeliveryReport(report);
  }
  
  private async updateAnalyticsAggregation(notificationId: string, channel: string, status: string): Promise<void> {
    const notification = await Notification.findById(notificationId);
    const today = new Date().toISOString().split('T')[0];
    const hour = new Date().getHours();
    
    const updateFields: any = {};
    updateFields[`notifications_${status}`] = sequelize.literal(`notifications_${status} + 1`);
    
    await NotificationAnalytics.upsert({
      date: today,
      hour,
      channel,
      type: notification.type,
      category: notification.category,
      ...updateFields
    });
  }
}
```

## ZATCA and MOC Integration

### ZATCA Audit Integration
```typescript
export class ZATCANotificationService {
  async auditBusinessNotification(notification: Notification): Promise<void> {
    if (this.requiresZATCAAudit(notification)) {
      await zatcaAPI.submitAuditEntry({
        entityId: notification.userId,
        action: 'BUSINESS_NOTIFICATION',
        timestamp: notification.createdAt,
        notificationType: notification.type,
        category: notification.category,
        businessContext: notification.metadata.businessContext,
        digitalSignature: await this.generateNotificationSignature(notification)
      });
    }
  }
  
  private requiresZATCAAudit(notification: Notification): boolean {
    const auditableTypes = [
      'payment_received',
      'invoice_generated',
      'contract_awarded',
      'tax_document_ready'
    ];
    
    return auditableTypes.includes(notification.type);
  }
}
```

### MOC Compliance Reporting
```typescript
export class MOCNotificationReporting {
  async generateComplianceReport(): Promise<void> {
    const quarterlyStats = await this.getQuarterlyNotificationStats();
    
    await mocAPI.submitComplianceReport({
      reportType: 'PLATFORM_NOTIFICATION_COMPLIANCE',
      period: quarterlyStats.period,
      totalNotifications: quarterlyStats.total,
      businessNotifications: quarterlyStats.business,
      governmentNotifications: quarterlyStats.government,
      deliverySuccessRate: quarterlyStats.successRate,
      userSatisfactionMetrics: quarterlyStats.satisfaction,
      complianceViolations: quarterlyStats.violations
    });
  }
}
```