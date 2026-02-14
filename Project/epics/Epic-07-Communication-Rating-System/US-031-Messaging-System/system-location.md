# System Location - US-031: Messaging System

## Frontend Implementation

### Next.js 14 Application Structure
```
src/
├── app/
│   ├── messages/
│   │   ├── page.tsx                 # Main messaging interface
│   │   ├── compose/
│   │   │   └── page.tsx            # New message composer
│   │   ├── thread/
│   │   │   └── [threadId]/
│   │   │       └── page.tsx        # Message thread view
│   │   └── components/
│   │       ├── MessageList.tsx     # Message list component
│   │       ├── MessageThread.tsx   # Thread display
│   │       ├── MessageComposer.tsx # Message composition
│   │       ├── AttachmentUpload.tsx # File upload handler
│   │       └── MessageSearch.tsx   # Search functionality
│   └── api/
│       └── messages/
│           ├── route.ts            # Main messages API endpoint
│           ├── send/
│           │   └── route.ts        # Send message endpoint
│           ├── thread/
│           │   └── [id]/
│           │       └── route.ts    # Thread-specific operations
│           └── attachments/
│               └── route.ts        # File attachment handling
```

### React Components Location
```
src/components/messaging/
├── MessageInterface.tsx           # Main messaging container
├── Sidebar/
│   ├── MessageSidebar.tsx        # Navigation sidebar
│   ├── FolderList.tsx           # Folder navigation
│   └── MessageFilters.tsx       # Filter controls
├── Composer/
│   ├── MessageComposer.tsx      # Message composition form
│   ├── RecipientSelector.tsx    # User selection autocomplete
│   ├── RichTextEditor.tsx       # Message body editor
│   └── AttachmentManager.tsx    # File attachment handling
├── Thread/
│   ├── MessageBubble.tsx        # Individual message display
│   ├── MessageHeader.tsx        # Thread header information
│   ├── TypingIndicator.tsx      # Real-time typing status
│   └── MessageStatus.tsx        # Delivery/read status
└── Common/
    ├── MessagePreview.tsx       # Message list item
    ├── UserAvatar.tsx          # User profile pictures
    └── TimeStamp.tsx           # Timestamp formatting
```

### State Management (Zustand)
```typescript
// src/stores/messageStore.ts
interface MessageStore {
  messages: Message[];
  threads: MessageThread[];
  activeThread: string | null;
  unreadCount: number;
  isTyping: Record<string, boolean>;
  
  // Actions
  sendMessage: (threadId: string, content: string, attachments?: File[]) => Promise<void>;
  markAsRead: (messageIds: string[]) => Promise<void>;
  createThread: (recipientId: string, eventId?: string) => Promise<string>;
  loadMessages: (threadId: string, page?: number) => Promise<Message[]>;
  searchMessages: (query: string) => Promise<Message[]>;
  setTyping: (threadId: string, isTyping: boolean) => void;
}
```

## Backend Implementation

### Node.js API Structure
```
backend/
├── src/
│   ├── modules/messaging/
│   │   ├── controllers/
│   │   │   ├── messageController.ts    # Message CRUD operations
│   │   │   ├── threadController.ts     # Thread management
│   │   │   └── attachmentController.ts # File handling
│   │   ├── services/
│   │   │   ├── MessageService.ts       # Core messaging logic
│   │   │   ├── ThreadService.ts        # Thread management
│   │   │   ├── AttachmentService.ts    # File processing
│   │   │   ├── NotificationService.ts  # Message notifications
│   │   │   └── ModerationService.ts    # Content filtering
│   │   ├── models/
│   │   │   ├── Message.ts              # Message entity
│   │   │   ├── MessageThread.ts        # Thread entity
│   │   │   ├── MessageParticipant.ts   # Thread participants
│   │   │   └── MessageAttachment.ts    # File attachments
│   │   ├── validators/
│   │   │   ├── messageValidator.ts     # Input validation
│   │   │   └── attachmentValidator.ts  # File validation
│   │   └── middleware/
│   │       ├── messageAuth.ts          # Message access control
│   │       ├── rateLimiter.ts         # Message rate limiting
│   │       └── contentModerator.ts    # Content filtering
│   └── websocket/
│       └── messageSocket.ts           # Real-time messaging
```

### API Endpoints
```
Base URL: /api/v1/messages

POST   /threads                     # Create new message thread
GET    /threads                     # Get user's message threads
GET    /threads/:threadId           # Get specific thread messages
POST   /threads/:threadId/messages  # Send message to thread
PUT    /messages/:messageId/read    # Mark message as read
DELETE /messages/:messageId         # Delete message
GET    /search                      # Search messages
POST   /attachments                 # Upload file attachment
GET    /attachments/:attachmentId   # Download attachment
PUT    /threads/:threadId/typing    # Update typing status
GET    /unread-count               # Get unread message count
```

## Database Schema (PostgreSQL)

### Message Tables
```sql
-- Message threads table
CREATE TABLE message_threads (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    event_id UUID REFERENCES events(id),
    subject VARCHAR(200) NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    updated_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    is_archived BOOLEAN DEFAULT FALSE,
    metadata JSONB DEFAULT '{}'
);

-- Thread participants table
CREATE TABLE message_participants (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    thread_id UUID REFERENCES message_threads(id) ON DELETE CASCADE,
    user_id UUID REFERENCES users(id) ON DELETE CASCADE,
    joined_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    last_read_at TIMESTAMP WITH TIME ZONE,
    is_muted BOOLEAN DEFAULT FALSE,
    UNIQUE(thread_id, user_id)
);

-- Messages table
CREATE TABLE messages (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    thread_id UUID REFERENCES message_threads(id) ON DELETE CASCADE,
    sender_id UUID REFERENCES users(id) ON DELETE CASCADE,
    content TEXT NOT NULL,
    content_type VARCHAR(20) DEFAULT 'text',
    priority VARCHAR(10) DEFAULT 'normal',
    sent_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    edited_at TIMESTAMP WITH TIME ZONE,
    is_deleted BOOLEAN DEFAULT FALSE,
    metadata JSONB DEFAULT '{}',
    search_vector tsvector
);

-- Message attachments table
CREATE TABLE message_attachments (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    message_id UUID REFERENCES messages(id) ON DELETE CASCADE,
    filename VARCHAR(255) NOT NULL,
    original_name VARCHAR(255) NOT NULL,
    content_type VARCHAR(100) NOT NULL,
    file_size BIGINT NOT NULL,
    file_path VARCHAR(500) NOT NULL,
    uploaded_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    virus_scan_status VARCHAR(20) DEFAULT 'pending',
    virus_scan_result JSONB
);

-- Message read status table
CREATE TABLE message_read_status (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    message_id UUID REFERENCES messages(id) ON DELETE CASCADE,
    user_id UUID REFERENCES users(id) ON DELETE CASCADE,
    read_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    UNIQUE(message_id, user_id)
);

-- Message moderation logs
CREATE TABLE message_moderation_logs (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    message_id UUID REFERENCES messages(id),
    action VARCHAR(50) NOT NULL,
    reason TEXT,
    moderator_id UUID REFERENCES users(id),
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    details JSONB
);
```

### Database Indexes
```sql
-- Performance indexes
CREATE INDEX idx_messages_thread_sent ON messages(thread_id, sent_at DESC);
CREATE INDEX idx_messages_sender ON messages(sender_id);
CREATE INDEX idx_participants_user_thread ON message_participants(user_id, thread_id);
CREATE INDEX idx_read_status_user_message ON message_read_status(user_id, message_id);
CREATE INDEX idx_threads_event ON message_threads(event_id);
CREATE INDEX idx_threads_updated ON message_threads(updated_at DESC);
CREATE INDEX idx_attachments_message ON message_attachments(message_id);

-- Full-text search index
CREATE INDEX idx_messages_search ON messages USING GIN(search_vector);

-- Arabic text search support
CREATE INDEX idx_messages_content_arabic ON messages USING GIN(to_tsvector('arabic', content));
```

## Real-time Communication

### WebSocket Implementation
```typescript
// Real-time message handling
interface MessageSocketEvents {
  'message:new': (message: Message) => void;
  'message:read': (messageId: string, readBy: string) => void;
  'thread:typing': (threadId: string, userId: string, isTyping: boolean) => void;
  'thread:updated': (threadId: string) => void;
  'user:online': (userId: string) => void;
  'user:offline': (userId: string) => void;
}

// Socket server setup
const io = new Server(server, {
  cors: {
    origin: process.env.FRONTEND_URL,
    credentials: true
  }
});

// Room management
io.use(socketAuth); // JWT authentication middleware
io.on('connection', (socket) => {
  socket.join(`user:${socket.userId}`);
  // Join thread rooms based on user participation
  joinUserThreadRooms(socket);
});
```

### Redis Cache Configuration
```typescript
// Message caching strategy
interface MessageCache {
  // Active thread cache (hot data)
  'thread:messages:{threadId}': Message[];
  
  // User online status
  'user:online:{userId}': boolean;
  
  // Typing indicators
  'typing:{threadId}': Record<string, boolean>;
  
  // Unread counts
  'unread:{userId}': number;
  
  // Recent searches
  'search:{userId}': SearchResult[];
}

// Cache configuration
const redisConfig = {
  host: process.env.REDIS_HOST,
  port: process.env.REDIS_PORT,
  password: process.env.REDIS_PASSWORD,
  db: 2, // Dedicated DB for messaging
  keyPrefix: 'msg:',
  ttl: {
    messages: 3600,      // 1 hour
    onlineStatus: 300,   // 5 minutes
    typing: 30,          // 30 seconds
    unreadCount: 1800,   // 30 minutes
  }
};
```

## File Storage and CDN

### AWS S3 Configuration
```typescript
// Attachment storage configuration
const s3Config = {
  bucket: process.env.AWS_S3_MESSAGES_BUCKET,
  region: 'me-south-1', // Saudi Arabia region
  keyPrefix: 'message-attachments/',
  encryption: 'AES256',
  lifecycle: {
    activeStorage: 90,      // days
    coldStorage: 365,       // days
    deletion: 2555          // 7 years
  }
};

// File upload handling
export class AttachmentService {
  async uploadAttachment(file: Buffer, metadata: FileMetadata): Promise<string> {
    const key = `${metadata.threadId}/${metadata.messageId}/${metadata.filename}`;
    
    // Virus scanning before upload
    await this.scanForVirus(file);
    
    // Upload to S3 with encryption
    const result = await s3.upload({
      Bucket: s3Config.bucket,
      Key: key,
      Body: file,
      ContentType: metadata.contentType,
      ServerSideEncryption: 'AES256',
      Metadata: {
        originalName: metadata.originalName,
        uploadedBy: metadata.uploadedBy,
        threadId: metadata.threadId
      }
    }).promise();
    
    return result.Location;
  }
}
```

## Security Implementation

### Authentication Middleware
```typescript
// Message-specific authorization
export const messageAuthMiddleware = async (req: Request, res: Response, next: NextFunction) => {
  try {
    const user = req.user; // From JWT auth
    const { threadId, messageId } = req.params;
    
    if (threadId) {
      const hasAccess = await MessageService.checkThreadAccess(user.id, threadId);
      if (!hasAccess) {
        return res.status(403).json({ error: 'Access denied to thread' });
      }
    }
    
    if (messageId) {
      const hasAccess = await MessageService.checkMessageAccess(user.id, messageId);
      if (!hasAccess) {
        return res.status(403).json({ error: 'Access denied to message' });
      }
    }
    
    next();
  } catch (error) {
    res.status(401).json({ error: 'Authentication failed' });
  }
};
```

### Content Moderation Integration
```typescript
// Content filtering service
export class ContentModerationService {
  async moderateMessage(content: string, language: 'ar' | 'en'): Promise<ModerationResult> {
    const checks = await Promise.all([
      this.checkProfanity(content, language),
      this.checkSpam(content),
      this.checkPersonalInfo(content),
      this.checkExternalContacts(content)
    ]);
    
    return {
      isAllowed: checks.every(check => check.passed),
      flags: checks.filter(check => !check.passed).map(check => check.flag),
      confidence: Math.min(...checks.map(check => check.confidence))
    };
  }
  
  private async checkProfanity(content: string, language: string): Promise<CheckResult> {
    // Integration with Arabic/English profanity detection
    // Saudi cultural context filtering
  }
  
  private async checkExternalContacts(content: string): Promise<CheckResult> {
    // Detect email, phone, external URLs
    // Prevent circumventing platform communication
  }
}
```

## Monitoring and Analytics

### Message Metrics Collection
```typescript
// Analytics tracking
interface MessageMetrics {
  totalMessages: number;
  threadsCreated: number;
  averageResponseTime: number;
  attachmentsUploaded: number;
  moderationActions: number;
  userEngagement: {
    dailyActiveUsers: number;
    messageVolume: number;
    responseRate: number;
  };
}

// Performance monitoring
const messageMonitoring = {
  deliveryLatency: histogram('message_delivery_seconds'),
  messageCount: counter('messages_sent_total'),
  threadActivity: counter('thread_activity_total'),
  moderationActions: counter('moderation_actions_total'),
  attachmentUploads: counter('attachments_uploaded_total')
};
```

## Integration Points

### ZATCA Integration
```typescript
// Audit logging for compliance
export class ZATCAAuditService {
  async logBusinessCommunication(message: Message): Promise<void> {
    if (message.isBusinessCritical) {
      await zatcaAPI.submitAuditLog({
        entityId: message.senderCompanyId,
        action: 'BUSINESS_COMMUNICATION',
        timestamp: message.sentAt,
        details: {
          recipientType: message.recipientType,
          messageType: message.contentType,
          eventReference: message.eventId
        },
        digitalSignature: await this.generateSignature(message)
      });
    }
  }
}
```

### MOC API Integration
```typescript
// Government entity verification
export class MOCIntegrationService {
  async verifyGovernmentEntity(userId: string): Promise<boolean> {
    const user = await User.findById(userId);
    if (user.organizationType !== 'government') return false;
    
    const verification = await mocAPI.verifyEntity({
      organizationId: user.organizationId,
      documentNumber: user.verificationDocument
    });
    
    return verification.isValid && verification.status === 'active';
  }
}
```