# System Location - US-032: Public QA Forum

## Frontend Implementation

### Next.js 14 Application Structure
```
src/
├── app/
│   ├── events/
│   │   └── [eventId]/
│   │       └── forum/
│   │           ├── page.tsx              # Event forum main page
│   │           ├── ask/
│   │           │   └── page.tsx          # Question submission
│   │           ├── question/
│   │           │   └── [questionId]/
│   │           │       └── page.tsx      # Question detail view
│   │           └── components/
│   │               ├── QuestionList.tsx  # Forum questions list
│   │               ├── QuestionCard.tsx  # Question preview card
│   │               ├── AnswerList.tsx    # Question answers
│   │               └── ForumNavigation.tsx
│   └── api/
│       └── forum/
│           ├── questions/
│           │   ├── route.ts              # Question CRUD operations
│           │   ├── [questionId]/
│           │   │   ├── route.ts          # Specific question ops
│           │   │   └── answers/
│           │   │       └── route.ts      # Answer operations
│           │   └── vote/
│           │       └── route.ts          # Voting system
│           ├── search/
│           │   └── route.ts              # Forum search
│           └── moderate/
│               └── route.ts              # Moderation actions
```

### React Components Architecture
```
src/components/forum/
├── QuestionInterface/
│   ├── QuestionComposer.tsx             # New question form
│   ├── QuestionEditor.tsx               # Rich text editor
│   ├── CategorySelector.tsx             # Question categorization
│   ├── AttachmentUploader.tsx           # File upload handling
│   └── AnonymousToggle.tsx              # Privacy settings
├── QuestionDisplay/
│   ├── QuestionCard.tsx                 # Question preview
│   ├── QuestionDetails.tsx              # Full question view
│   ├── QuestionMeta.tsx                 # Author, timestamp, stats
│   ├── VotingWidget.tsx                 # Upvote/downvote controls
│   └── ShareButton.tsx                  # Social sharing
├── AnswerInterface/
│   ├── AnswerComposer.tsx               # Answer submission form
│   ├── AnswerCard.tsx                   # Answer display
│   ├── BestAnswerBadge.tsx              # Best answer indicator
│   ├── AnswerActions.tsx                # Answer interaction buttons
│   └── AnswerEditor.tsx                 # Answer editing interface
├── ForumNavigation/
│   ├── CategoryFilter.tsx               # Filter by category
│   ├── SortControls.tsx                 # Sort options
│   ├── SearchInterface.tsx              # Search and filtering
│   ├── Pagination.tsx                   # Page navigation
│   └── ForumBreadcrumb.tsx              # Navigation path
└── Common/
    ├── UserReputation.tsx               # User reputation display
    ├── ContentModerator.tsx             # Content flagging
    ├── NotificationSettings.tsx         # User preferences
    └── ForumAnalytics.tsx               # Admin analytics
```

### State Management (Zustand)
```typescript
// src/stores/forumStore.ts
interface ForumStore {
  // Questions state
  questions: Question[];
  currentQuestion: Question | null;
  questionFilters: ForumFilters;
  
  // Answers state
  answers: Record<string, Answer[]>;
  bestAnswers: Record<string, string>;
  
  // UI state
  isLoading: boolean;
  searchQuery: string;
  selectedCategory: string;
  sortOrder: 'newest' | 'popular' | 'unanswered';
  
  // User interaction
  userVotes: Record<string, 'up' | 'down'>;
  userReputation: number;
  
  // Actions
  loadQuestions: (eventId: string, filters: ForumFilters) => Promise<Question[]>;
  postQuestion: (question: NewQuestion) => Promise<string>;
  submitAnswer: (questionId: string, answer: NewAnswer) => Promise<void>;
  voteOnContent: (contentId: string, type: 'question' | 'answer', direction: 'up' | 'down') => Promise<void>;
  selectBestAnswer: (questionId: string, answerId: string) => Promise<void>;
  searchContent: (query: string) => Promise<SearchResult[]>;
  moderateContent: (contentId: string, action: ModerationAction) => Promise<void>;
}

interface Question {
  id: string;
  eventId: string;
  authorId: string;
  authorName: string;
  isAnonymous: boolean;
  title: string;
  content: string;
  category: QuestionCategory;
  priority: 'normal' | 'high' | 'urgent';
  attachments: Attachment[];
  votes: number;
  answerCount: number;
  viewCount: number;
  bestAnswerId?: string;
  createdAt: Date;
  updatedAt: Date;
  status: 'open' | 'answered' | 'resolved' | 'closed';
  tags: string[];
}
```

## Backend Implementation

### Node.js API Structure
```
backend/
├── src/
│   ├── modules/forum/
│   │   ├── controllers/
│   │   │   ├── questionController.ts     # Question CRUD operations
│   │   │   ├── answerController.ts       # Answer management
│   │   │   ├── voteController.ts         # Voting system
│   │   │   ├── searchController.ts       # Search functionality
│   │   │   └── moderationController.ts   # Content moderation
│   │   ├── services/
│   │   │   ├── QuestionService.ts        # Core question logic
│   │   │   ├── AnswerService.ts          # Answer processing
│   │   │   ├── VotingService.ts          # Vote management
│   │   │   ├── SearchService.ts          # Search implementation
│   │   │   ├── ModerationService.ts      # Content filtering
│   │   │   ├── ReputationService.ts      # User reputation
│   │   │   └── NotificationService.ts    # Forum notifications
│   │   ├── models/
│   │   │   ├── Question.ts               # Question entity
│   │   │   ├── Answer.ts                 # Answer entity
│   │   │   ├── Vote.ts                   # Vote entity
│   │   │   ├── ForumParticipant.ts       # Event participants
│   │   │   └── ModerationLog.ts          # Moderation history
│   │   ├── validators/
│   │   │   ├── questionValidator.ts      # Question validation
│   │   │   ├── answerValidator.ts        # Answer validation
│   │   │   └── searchValidator.ts        # Search input validation
│   │   └── middleware/
│   │       ├── forumAuth.ts              # Forum access control
│   │       ├── contentFilter.ts          # Content moderation
│   │       ├── rateLimiter.ts           # Rate limiting
│   │       └── cacheManager.ts          # Response caching
│   └── websocket/
│       └── forumSocket.ts                # Real-time updates
```

### API Endpoints
```
Base URL: /api/v1/forum

GET    /events/:eventId/questions        # Get event questions
POST   /events/:eventId/questions        # Create new question
GET    /questions/:questionId            # Get specific question
PUT    /questions/:questionId            # Update question
DELETE /questions/:questionId            # Delete question
POST   /questions/:questionId/answers    # Submit answer
PUT    /answers/:answerId                # Update answer
DELETE /answers/:answerId               # Delete answer
POST   /questions/:questionId/vote       # Vote on question
POST   /answers/:answerId/vote          # Vote on answer
POST   /questions/:questionId/best-answer/:answerId  # Select best answer
GET    /search                          # Search forum content
POST   /questions/:questionId/follow     # Follow question updates
PUT    /questions/:questionId/moderate   # Moderate content
GET    /analytics/:eventId              # Forum analytics
GET    /reputation/:userId              # User reputation
POST   /attachments                     # Upload attachments
GET    /trending/:eventId               # Trending questions
```

## Database Schema (PostgreSQL)

### Forum Tables
```sql
-- Questions table
CREATE TABLE forum_questions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    event_id UUID REFERENCES events(id) ON DELETE CASCADE,
    author_id UUID REFERENCES users(id) ON DELETE SET NULL,
    title VARCHAR(200) NOT NULL,
    content TEXT NOT NULL,
    content_html TEXT,
    category VARCHAR(50) NOT NULL,
    priority VARCHAR(20) DEFAULT 'normal',
    is_anonymous BOOLEAN DEFAULT FALSE,
    status VARCHAR(20) DEFAULT 'open',
    vote_score INTEGER DEFAULT 0,
    view_count INTEGER DEFAULT 0,
    answer_count INTEGER DEFAULT 0,
    best_answer_id UUID,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    updated_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    closed_at TIMESTAMP WITH TIME ZONE,
    moderation_status VARCHAR(20) DEFAULT 'approved',
    moderated_at TIMESTAMP WITH TIME ZONE,
    moderator_id UUID REFERENCES users(id),
    search_vector tsvector,
    tags TEXT[],
    metadata JSONB DEFAULT '{}'
);

-- Answers table
CREATE TABLE forum_answers (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    question_id UUID REFERENCES forum_questions(id) ON DELETE CASCADE,
    author_id UUID REFERENCES users(id) ON DELETE SET NULL,
    content TEXT NOT NULL,
    content_html TEXT,
    answer_type VARCHAR(50) DEFAULT 'direct_solution',
    confidence_level INTEGER DEFAULT 3,
    is_best_answer BOOLEAN DEFAULT FALSE,
    vote_score INTEGER DEFAULT 0,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    updated_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    moderation_status VARCHAR(20) DEFAULT 'approved',
    moderated_at TIMESTAMP WITH TIME ZONE,
    moderator_id UUID REFERENCES users(id),
    search_vector tsvector,
    metadata JSONB DEFAULT '{}'
);

-- Votes table
CREATE TABLE forum_votes (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    content_type VARCHAR(20) NOT NULL, -- 'question' or 'answer'
    content_id UUID NOT NULL,
    user_id UUID REFERENCES users(id) ON DELETE CASCADE,
    vote_direction VARCHAR(10) NOT NULL, -- 'up' or 'down'
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    UNIQUE(content_type, content_id, user_id)
);

-- Forum participants table
CREATE TABLE forum_participants (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    event_id UUID REFERENCES events(id) ON DELETE CASCADE,
    user_id UUID REFERENCES users(id) ON DELETE CASCADE,
    role VARCHAR(50) NOT NULL,
    joined_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    last_activity TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    reputation_score INTEGER DEFAULT 0,
    questions_asked INTEGER DEFAULT 0,
    answers_provided INTEGER DEFAULT 0,
    best_answers_count INTEGER DEFAULT 0,
    is_moderator BOOLEAN DEFAULT FALSE,
    notification_preferences JSONB DEFAULT '{}',
    UNIQUE(event_id, user_id)
);

-- Question attachments table
CREATE TABLE forum_attachments (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    question_id UUID REFERENCES forum_questions(id),
    answer_id UUID REFERENCES forum_answers(id),
    filename VARCHAR(255) NOT NULL,
    original_name VARCHAR(255) NOT NULL,
    content_type VARCHAR(100) NOT NULL,
    file_size BIGINT NOT NULL,
    file_path VARCHAR(500) NOT NULL,
    uploaded_by UUID REFERENCES users(id),
    uploaded_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    virus_scan_status VARCHAR(20) DEFAULT 'pending',
    download_count INTEGER DEFAULT 0
);

-- Question followers table
CREATE TABLE question_followers (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    question_id UUID REFERENCES forum_questions(id) ON DELETE CASCADE,
    user_id UUID REFERENCES users(id) ON DELETE CASCADE,
    followed_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    notification_enabled BOOLEAN DEFAULT TRUE,
    UNIQUE(question_id, user_id)
);

-- Forum moderation logs
CREATE TABLE forum_moderation_logs (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    content_type VARCHAR(20) NOT NULL,
    content_id UUID NOT NULL,
    action VARCHAR(50) NOT NULL,
    reason TEXT,
    moderator_id UUID REFERENCES users(id),
    automated BOOLEAN DEFAULT FALSE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    details JSONB
);

-- Forum analytics table
CREATE TABLE forum_analytics (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    event_id UUID REFERENCES events(id),
    date DATE NOT NULL,
    questions_posted INTEGER DEFAULT 0,
    answers_posted INTEGER DEFAULT 0,
    unique_participants INTEGER DEFAULT 0,
    votes_cast INTEGER DEFAULT 0,
    best_answers_selected INTEGER DEFAULT 0,
    average_response_time INTERVAL,
    popular_categories JSONB,
    engagement_metrics JSONB
);
```

### Database Indexes
```sql
-- Performance indexes
CREATE INDEX idx_questions_event_created ON forum_questions(event_id, created_at DESC);
CREATE INDEX idx_questions_author ON forum_questions(author_id);
CREATE INDEX idx_questions_status ON forum_questions(status);
CREATE INDEX idx_questions_category ON forum_questions(category);
CREATE INDEX idx_answers_question ON forum_answers(question_id, created_at);
CREATE INDEX idx_answers_author ON forum_answers(author_id);
CREATE INDEX idx_votes_content ON forum_votes(content_type, content_id);
CREATE INDEX idx_votes_user ON forum_votes(user_id);
CREATE INDEX idx_participants_event ON forum_participants(event_id);
CREATE INDEX idx_attachments_question ON forum_attachments(question_id);
CREATE INDEX idx_followers_question ON question_followers(question_id);
CREATE INDEX idx_followers_user ON question_followers(user_id);

-- Search indexes
CREATE INDEX idx_questions_search ON forum_questions USING GIN(search_vector);
CREATE INDEX idx_answers_search ON forum_answers USING GIN(search_vector);
CREATE INDEX idx_questions_tags ON forum_questions USING GIN(tags);

-- Arabic text search
CREATE INDEX idx_questions_arabic ON forum_questions USING GIN(to_tsvector('arabic', title || ' ' || content));
CREATE INDEX idx_answers_arabic ON forum_answers USING GIN(to_tsvector('arabic', content));
```

## Search Implementation

### Elasticsearch Integration
```typescript
// Search service configuration
interface SearchConfig {
  elasticsearch: {
    host: process.env.ELASTICSEARCH_HOST,
    index: 'forum_content',
    mappings: {
      questions: {
        title: { type: 'text', analyzer: 'standard' },
        content: { type: 'text', analyzer: 'standard' },
        title_ar: { type: 'text', analyzer: 'arabic' },
        content_ar: { type: 'text', analyzer: 'arabic' },
        category: { type: 'keyword' },
        tags: { type: 'keyword' },
        author: { type: 'keyword' },
        created_at: { type: 'date' },
        vote_score: { type: 'integer' },
        answer_count: { type: 'integer' }
      },
      answers: {
        content: { type: 'text', analyzer: 'standard' },
        content_ar: { type: 'text', analyzer: 'arabic' },
        question_id: { type: 'keyword' },
        answer_type: { type: 'keyword' },
        is_best_answer: { type: 'boolean' },
        vote_score: { type: 'integer' }
      }
    }
  }
}

export class ForumSearchService {
  async searchContent(query: string, filters: SearchFilters): Promise<SearchResults> {
    const searchQuery = {
      index: 'forum_content',
      body: {
        query: {
          bool: {
            must: [
              {
                multi_match: {
                  query: query,
                  fields: ['title^2', 'content', 'title_ar^2', 'content_ar'],
                  type: 'best_fields',
                  fuzziness: 'AUTO'
                }
              }
            ],
            filter: this.buildFilters(filters)
          }
        },
        highlight: {
          fields: {
            title: {},
            content: {},
            title_ar: {},
            content_ar: {}
          }
        },
        sort: this.buildSort(filters.sortBy),
        from: filters.offset,
        size: filters.limit
      }
    };
    
    return await this.elasticsearchClient.search(searchQuery);
  }
}
```

## Real-time Features

### WebSocket Implementation
```typescript
// Real-time forum updates
interface ForumSocketEvents {
  'question:new': (question: Question) => void;
  'question:updated': (questionId: string, updates: Partial<Question>) => void;
  'answer:new': (answer: Answer) => void;
  'answer:best_selected': (questionId: string, answerId: string) => void;
  'vote:updated': (contentId: string, contentType: string, newScore: number) => void;
  'user:typing': (questionId: string, userId: string) => void;
  'moderation:action': (contentId: string, action: string) => void;
}

// Socket server setup for forum
io.of('/forum').on('connection', (socket) => {
  socket.on('join:event', (eventId: string) => {
    socket.join(`event:${eventId}`);
  });
  
  socket.on('join:question', (questionId: string) => {
    socket.join(`question:${questionId}`);
  });
  
  socket.on('typing:start', (questionId: string) => {
    socket.to(`question:${questionId}`).emit('user:typing', {
      questionId,
      userId: socket.userId,
      isTyping: true
    });
  });
});
```

### Redis Cache Strategy
```typescript
// Forum content caching
interface ForumCache {
  // Hot questions (trending, popular)
  'hot:questions:{eventId}': Question[];
  
  // User reputation cache
  'reputation:{userId}': number;
  
  // Vote counts
  'votes:{contentType}:{contentId}': number;
  
  // Search results cache
  'search:{hash}': SearchResult[];
  
  // User notifications
  'notifications:{userId}': Notification[];
}

export class ForumCacheService {
  async cacheHotQuestions(eventId: string): Promise<void> {
    const hotQuestions = await this.getHotQuestions(eventId);
    await this.redis.setex(
      `hot:questions:${eventId}`,
      300, // 5 minutes
      JSON.stringify(hotQuestions)
    );
  }
  
  async invalidateQuestionCache(questionId: string): Promise<void> {
    const question = await Question.findById(questionId);
    await this.redis.del(`hot:questions:${question.eventId}`);
    await this.redis.del(`search:*`); // Invalidate search cache
  }
}
```

## Content Moderation

### Automated Moderation Service
```typescript
export class ForumModerationService {
  async moderateContent(content: string, contentType: 'question' | 'answer'): Promise<ModerationResult> {
    const checks = await Promise.all([
      this.checkProfanity(content),
      this.checkSpam(content),
      this.checkBusinessRules(content),
      this.checkCulturalCompliance(content),
      this.checkPersonalInfo(content)
    ]);
    
    return {
      approved: checks.every(check => check.passed),
      flags: checks.filter(check => !check.passed).map(check => check.reason),
      confidence: Math.min(...checks.map(check => check.confidence)),
      requiresHumanReview: checks.some(check => check.confidence < 0.8)
    };
  }
  
  private async checkCulturalCompliance(content: string): Promise<CheckResult> {
    // Saudi cultural sensitivity checking
    // Islamic values compliance
    // Business communication standards
  }
  
  private async checkBusinessRules(content: string): Promise<CheckResult> {
    // Prevent competitive information sharing
    // Ensure event-related content only
    // Check for policy violations
  }
}
```

## Analytics and Reporting

### Forum Analytics Service
```typescript
export class ForumAnalyticsService {
  async generateEventForumReport(eventId: string): Promise<ForumReport> {
    const metrics = await this.db.query(`
      SELECT 
        COUNT(DISTINCT fq.id) as total_questions,
        COUNT(DISTINCT fa.id) as total_answers,
        COUNT(DISTINCT fp.user_id) as unique_participants,
        AVG(fa.created_at - fq.created_at) as avg_response_time,
        COUNT(DISTINCT CASE WHEN fa.is_best_answer THEN fa.id END) as best_answers
      FROM forum_questions fq
      LEFT JOIN forum_answers fa ON fq.id = fa.question_id
      LEFT JOIN forum_participants fp ON fq.event_id = fp.event_id
      WHERE fq.event_id = $1
    `, [eventId]);
    
    return {
      eventId,
      generatedAt: new Date(),
      totalQuestions: metrics.total_questions,
      totalAnswers: metrics.total_answers,
      uniqueParticipants: metrics.unique_participants,
      averageResponseTime: metrics.avg_response_time,
      bestAnswersSelected: metrics.best_answers,
      engagement: await this.calculateEngagementScore(eventId),
      popularCategories: await this.getPopularCategories(eventId),
      topContributors: await this.getTopContributors(eventId)
    };
  }
}
```

## Integration Points

### ZATCA Compliance Integration
```typescript
export class ZATCAForumService {
  async auditBusinessQuestion(question: Question): Promise<void> {
    if (this.isBusinessCritical(question)) {
      await zatcaAPI.submitAuditEntry({
        entityId: question.authorId,
        action: 'BUSINESS_INQUIRY',
        timestamp: question.createdAt,
        eventReference: question.eventId,
        questionCategory: question.category,
        digitalSignature: await this.generateQuestionSignature(question)
      });
    }
  }
  
  private isBusinessCritical(question: Question): boolean {
    return ['commercial', 'legal', 'technical'].includes(question.category) ||
           question.content.includes('contract') ||
           question.content.includes('payment');
  }
}
```

### Notification Integration
```typescript
export class ForumNotificationService {
  async sendQuestionNotification(question: Question): Promise<void> {
    const participants = await this.getEventParticipants(question.eventId);
    
    const notifications = participants.map(participant => ({
      userId: participant.userId,
      type: 'NEW_QUESTION',
      title: `New question in ${question.event.title}`,
      message: question.title,
      actionUrl: `/events/${question.eventId}/forum/question/${question.id}`,
      eventId: question.eventId
    }));
    
    await this.notificationService.sendBatch(notifications);
  }
  
  async sendAnswerNotification(answer: Answer): Promise<void> {
    // Notify question author
    // Notify question followers
    // Update reputation scores
  }
}
```