# System Location - US-033: Rating Review System

## Frontend Implementation

### Next.js 14 Application Structure
```
src/
├── app/
│   ├── profiles/
│   │   └── [userId]/
│   │       ├── page.tsx              # User profile with ratings
│   │       ├── reviews/
│   │       │   ├── page.tsx          # All reviews for user
│   │       │   └── new/
│   │       │       └── page.tsx      # Submit new review
│   │       └── components/
│   │           ├── RatingOverview.tsx # Rating summary
│   │           ├── ReviewsList.tsx    # List of reviews
│   │           └── RatingStats.tsx    # Rating analytics
│   ├── reviews/
│   │   ├── page.tsx                  # My reviews dashboard
│   │   ├── [reviewId]/
│   │   │   ├── page.tsx              # Review details
│   │   │   └── edit/
│   │   │       └── page.tsx          # Edit review
│   │   └── pending/
│   │       └── page.tsx              # Pending review requests
│   └── api/
│       └── ratings/
│           ├── route.ts              # Rating CRUD operations
│           ├── submit/
│           │   └── route.ts          # Submit new rating
│           ├── reviews/
│           │   ├── route.ts          # Review management
│           │   └── [reviewId]/
│           │       ├── route.ts      # Specific review operations
│           │       ├── response/
│           │       │   └── route.ts  # Review responses
│           │       ├── helpful/
│           │       │   └── route.ts  # Helpful voting
│           │       └── report/
│           │           └── route.ts  # Report review
│           ├── analytics/
│           │   └── route.ts          # Rating analytics
│           └── moderate/
│               └── route.ts          # Moderation actions
```

### React Components Architecture
```
src/components/ratings/
├── RatingSubmission/
│   ├── RatingForm.tsx               # Main rating submission form
│   ├── StarRating.tsx               # Interactive star rating widget
│   ├── CategoryRatings.tsx          # Multi-category rating interface
│   ├── ReviewTextArea.tsx           # Rich text review input
│   ├── ProjectContext.tsx           # Project details form
│   ├── AttachmentUpload.tsx         # Supporting documents
│   └── PrivacySettings.tsx          # Review visibility options
├── RatingDisplay/
│   ├── RatingOverview.tsx           # Profile rating summary
│   ├── RatingBreakdown.tsx          # Category-wise ratings
│   ├── ReviewCard.tsx               # Individual review display
│   ├── ReviewsList.tsx              # Paginated reviews list
│   ├── RatingDistribution.tsx       # Rating histogram
│   └── TrendIndicator.tsx           # Rating trend over time
├── RatingInteraction/
│   ├── HelpfulVoting.tsx            # Helpful/not helpful buttons
│   ├── ReviewResponse.tsx           # Response to review
│   ├── ReportReview.tsx             # Report inappropriate content
│   ├── ShareReview.tsx              # Social sharing
│   └── ReviewActions.tsx            # Action buttons container
├── RatingFilters/
│   ├── RatingFilter.tsx             # Filter by star rating
│   ├── DateFilter.tsx               # Filter by date range
│   ├── ProjectTypeFilter.tsx        # Filter by project category
│   ├── ReviewSearch.tsx             # Search reviews
│   └── SortControls.tsx             # Sort options
├── RatingAnalytics/
│   ├── RatingChart.tsx              # Rating visualization
│   ├── PerformanceMetrics.tsx       # Business performance stats
│   ├── ComparisonView.tsx           # Industry comparison
│   └── TrendAnalysis.tsx            # Historical trend analysis
└── Common/
    ├── RatingBadge.tsx              # Rating score display
    ├── RecommendationBadge.tsx      # Recommendation indicator
    ├── VerificationBadge.tsx        # Verified review indicator
    ├── AnonymousIndicator.tsx       # Anonymous review marker
    └── ReviewModerationStatus.tsx   # Moderation status display
```

### State Management (Zustand)
```typescript
// src/stores/ratingStore.ts
interface RatingStore {
  // Rating data
  userRatings: Record<string, UserRating>;
  reviews: Record<string, Review[]>;
  myReviews: Review[];
  
  // UI state
  filters: ReviewFilters;
  sortOrder: SortOrder;
  selectedReview: Review | null;
  isSubmitting: boolean;
  
  // Analytics
  ratingAnalytics: RatingAnalytics;
  industryBenchmarks: IndustryBenchmark[];
  
  // Actions
  submitRating: (rating: NewRating) => Promise<string>;
  loadUserRatings: (userId: string) => Promise<UserRating>;
  loadReviews: (userId: string, filters: ReviewFilters) => Promise<Review[]>;
  updateReview: (reviewId: string, updates: Partial<Review>) => Promise<void>;
  deleteReview: (reviewId: string) => Promise<void>;
  respondToReview: (reviewId: string, response: string) => Promise<void>;
  voteHelpful: (reviewId: string, isHelpful: boolean) => Promise<void>;
  reportReview: (reviewId: string, reason: string, details: string) => Promise<void>;
  loadAnalytics: (userId: string) => Promise<RatingAnalytics>;
  moderateReview: (reviewId: string, action: ModerationAction) => Promise<void>;
}

interface Review {
  id: string;
  authorId: string;
  targetId: string;
  projectId?: string;
  overallRating: number;
  categoryRatings: CategoryRatings;
  reviewText: string;
  projectContext: ProjectContext;
  isAnonymous: boolean;
  wouldRecommend: boolean;
  helpfulVotes: number;
  notHelpfulVotes: number;
  hasResponse: boolean;
  response?: ReviewResponse;
  attachments: ReviewAttachment[];
  createdAt: Date;
  updatedAt: Date;
  status: ReviewStatus;
  moderationFlags: ModerationFlag[];
}

interface CategoryRatings {
  quality: number;
  timeliness: number;
  communication: number;
  value: number;
  professionalism: number;
}
```

## Backend Implementation

### Node.js API Structure
```
backend/
├── src/
│   ├── modules/ratings/
│   │   ├── controllers/
│   │   │   ├── ratingController.ts       # Rating CRUD operations
│   │   │   ├── reviewController.ts       # Review management
│   │   │   ├── analyticsController.ts    # Rating analytics
│   │   │   ├── moderationController.ts   # Content moderation
│   │   │   └── reportController.ts       # Abuse reporting
│   │   ├── services/
│   │   │   ├── RatingService.ts          # Core rating logic
│   │   │   ├── ReviewService.ts          # Review processing
│   │   │   ├── ValidationService.ts      # Rating validation
│   │   │   ├── AnalyticsService.ts       # Rating analytics
│   │   │   ├── ModerationService.ts      # Content moderation
│   │   │   ├── NotificationService.ts    # Rating notifications
│   │   │   ├── ReputationService.ts      # Reputation calculation
│   │   │   └── ReportService.ts          # Abuse handling
│   │   ├── models/
│   │   │   ├── Rating.ts                 # Rating entity
│   │   │   ├── Review.ts                 # Review entity
│   │   │   ├── ReviewResponse.ts         # Response entity
│   │   │   ├── HelpfulVote.ts           # Helpful vote entity
│   │   │   ├── ReviewReport.ts          # Abuse report entity
│   │   │   ├── RatingAnalytics.ts       # Analytics entity
│   │   │   └── ModerationLog.ts         # Moderation history
│   │   ├── validators/
│   │   │   ├── ratingValidator.ts        # Rating validation rules
│   │   │   ├── reviewValidator.ts        # Review validation
│   │   │   ├── responseValidator.ts      # Response validation
│   │   │   └── reportValidator.ts        # Report validation
│   │   └── middleware/
│   │       ├── ratingAuth.ts             # Rating authorization
│   │       ├── relationshipValidator.ts  # Business relationship check
│   │       ├── contentModerator.ts       # Automated moderation
│   │       ├── ratingLimiter.ts          # Rate limiting
│   │       └── analyticsTracker.ts       # Analytics collection
│   └── jobs/
│       ├── ratingAggregation.ts          # Rating score calculation
│       ├── reviewReminders.ts            # Review reminder system
│       ├── analyticsProcessor.ts         # Analytics computation
│       └── moderationProcessor.ts        # Moderation queue processing
```

### API Endpoints
```
Base URL: /api/v1/ratings

POST   /reviews                         # Submit new review
GET    /users/:userId/ratings          # Get user's rating summary
GET    /users/:userId/reviews          # Get user's reviews
PUT    /reviews/:reviewId              # Update review
DELETE /reviews/:reviewId              # Delete review
POST   /reviews/:reviewId/response     # Respond to review
PUT    /reviews/:reviewId/helpful      # Vote helpful/not helpful
POST   /reviews/:reviewId/report       # Report review abuse
GET    /reviews/:reviewId              # Get specific review
POST   /relationships/verify           # Verify business relationship
GET    /analytics/:userId              # Get rating analytics
GET    /benchmarks/:industry           # Get industry benchmarks
POST   /moderate/review/:reviewId      # Moderate review content
GET    /pending-reviews/:userId        # Get pending review requests
POST   /reminders/dismiss              # Dismiss review reminder
GET    /export/:userId                 # Export user's rating data
PUT    /reviews/:reviewId/visibility   # Change review visibility
GET    /trending/reviews               # Get trending positive/negative reviews
```

## Database Schema (PostgreSQL)

### Rating Tables
```sql
-- Ratings table (overall rating summary for each user)
CREATE TABLE user_ratings (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID REFERENCES users(id) ON DELETE CASCADE,
    overall_rating DECIMAL(3,2) DEFAULT 0,
    total_reviews INTEGER DEFAULT 0,
    quality_avg DECIMAL(3,2) DEFAULT 0,
    timeliness_avg DECIMAL(3,2) DEFAULT 0,
    communication_avg DECIMAL(3,2) DEFAULT 0,
    value_avg DECIMAL(3,2) DEFAULT 0,
    professionalism_avg DECIMAL(3,2) DEFAULT 0,
    recommendation_percentage DECIMAL(5,2) DEFAULT 0,
    last_review_date TIMESTAMP WITH TIME ZONE,
    rating_trend VARCHAR(20) DEFAULT 'stable',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    updated_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    UNIQUE(user_id)
);

-- Individual reviews table
CREATE TABLE reviews (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    author_id UUID REFERENCES users(id) ON DELETE SET NULL,
    target_id UUID REFERENCES users(id) ON DELETE CASCADE,
    project_id UUID REFERENCES projects(id),
    event_id UUID REFERENCES events(id),
    overall_rating INTEGER NOT NULL CHECK (overall_rating >= 1 AND overall_rating <= 5),
    quality_rating INTEGER CHECK (quality_rating >= 1 AND quality_rating <= 5),
    timeliness_rating INTEGER CHECK (timeliness_rating >= 1 AND timeliness_rating <= 5),
    communication_rating INTEGER CHECK (communication_rating >= 1 AND communication_rating <= 5),
    value_rating INTEGER CHECK (value_rating >= 1 AND value_rating <= 5),
    professionalism_rating INTEGER CHECK (professionalism_rating >= 1 AND professionalism_rating <= 5),
    review_text TEXT NOT NULL,
    project_type VARCHAR(100),
    project_value_range VARCHAR(50),
    project_duration VARCHAR(50),
    would_recommend BOOLEAN DEFAULT TRUE,
    is_anonymous BOOLEAN DEFAULT FALSE,
    visibility VARCHAR(20) DEFAULT 'public',
    helpful_votes INTEGER DEFAULT 0,
    not_helpful_votes INTEGER DEFAULT 0,
    has_response BOOLEAN DEFAULT FALSE,
    status VARCHAR(20) DEFAULT 'active',
    moderation_status VARCHAR(20) DEFAULT 'approved',
    moderation_reason TEXT,
    moderated_by UUID REFERENCES users(id),
    moderated_at TIMESTAMP WITH TIME ZONE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    updated_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    search_vector tsvector
);

-- Review responses table
CREATE TABLE review_responses (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    review_id UUID REFERENCES reviews(id) ON DELETE CASCADE,
    responder_id UUID REFERENCES users(id) ON DELETE CASCADE,
    response_text TEXT NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    updated_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    UNIQUE(review_id)
);

-- Review helpful votes table
CREATE TABLE review_helpful_votes (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    review_id UUID REFERENCES reviews(id) ON DELETE CASCADE,
    user_id UUID REFERENCES users(id) ON DELETE CASCADE,
    is_helpful BOOLEAN NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    UNIQUE(review_id, user_id)
);

-- Business relationship verification table
CREATE TABLE business_relationships (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    company_id UUID REFERENCES users(id) ON DELETE CASCADE,
    vendor_id UUID REFERENCES users(id) ON DELETE CASCADE,
    project_id UUID REFERENCES projects(id),
    event_id UUID REFERENCES events(id),
    relationship_type VARCHAR(50) NOT NULL,
    start_date TIMESTAMP WITH TIME ZONE NOT NULL,
    end_date TIMESTAMP WITH TIME ZONE,
    status VARCHAR(20) DEFAULT 'active',
    contract_value DECIMAL(15,2),
    verification_status VARCHAR(20) DEFAULT 'pending',
    verified_by UUID REFERENCES users(id),
    verified_at TIMESTAMP WITH TIME ZONE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    UNIQUE(company_id, vendor_id, project_id)
);

-- Review attachments table
CREATE TABLE review_attachments (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    review_id UUID REFERENCES reviews(id) ON DELETE CASCADE,
    filename VARCHAR(255) NOT NULL,
    original_name VARCHAR(255) NOT NULL,
    content_type VARCHAR(100) NOT NULL,
    file_size BIGINT NOT NULL,
    file_path VARCHAR(500) NOT NULL,
    uploaded_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    virus_scan_status VARCHAR(20) DEFAULT 'pending'
);

-- Review reports table
CREATE TABLE review_reports (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    review_id UUID REFERENCES reviews(id) ON DELETE CASCADE,
    reporter_id UUID REFERENCES users(id) ON DELETE SET NULL,
    reason VARCHAR(100) NOT NULL,
    details TEXT,
    status VARCHAR(20) DEFAULT 'pending',
    investigated_by UUID REFERENCES users(id),
    investigated_at TIMESTAMP WITH TIME ZONE,
    resolution TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);

-- Rating analytics table
CREATE TABLE rating_analytics (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID REFERENCES users(id) ON DELETE CASCADE,
    date DATE NOT NULL,
    reviews_received INTEGER DEFAULT 0,
    reviews_given INTEGER DEFAULT 0,
    average_rating_received DECIMAL(3,2),
    average_rating_given DECIMAL(3,2),
    helpful_votes_received INTEGER DEFAULT 0,
    response_rate DECIMAL(5,2),
    recommendation_rate DECIMAL(5,2),
    UNIQUE(user_id, date)
);

-- Industry rating benchmarks table
CREATE TABLE industry_benchmarks (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    industry VARCHAR(100) NOT NULL,
    region VARCHAR(100),
    average_overall_rating DECIMAL(3,2),
    average_quality_rating DECIMAL(3,2),
    average_timeliness_rating DECIMAL(3,2),
    average_communication_rating DECIMAL(3,2),
    average_value_rating DECIMAL(3,2),
    average_professionalism_rating DECIMAL(3,2),
    sample_size INTEGER,
    calculation_date DATE NOT NULL,
    UNIQUE(industry, region, calculation_date)
);

-- Rating moderation logs
CREATE TABLE rating_moderation_logs (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    content_type VARCHAR(20) NOT NULL, -- 'review' or 'response'
    content_id UUID NOT NULL,
    action VARCHAR(50) NOT NULL,
    reason TEXT,
    moderator_id UUID REFERENCES users(id),
    automated BOOLEAN DEFAULT FALSE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    details JSONB
);
```

### Database Indexes
```sql
-- Performance indexes
CREATE INDEX idx_ratings_user ON user_ratings(user_id);
CREATE INDEX idx_reviews_target ON reviews(target_id, created_at DESC);
CREATE INDEX idx_reviews_author ON reviews(author_id);
CREATE INDEX idx_reviews_project ON reviews(project_id);
CREATE INDEX idx_reviews_event ON reviews(event_id);
CREATE INDEX idx_reviews_rating ON reviews(overall_rating);
CREATE INDEX idx_reviews_status ON reviews(status, moderation_status);
CREATE INDEX idx_responses_review ON review_responses(review_id);
CREATE INDEX idx_helpful_votes_review ON review_helpful_votes(review_id);
CREATE INDEX idx_relationships_company ON business_relationships(company_id);
CREATE INDEX idx_relationships_vendor ON business_relationships(vendor_id);
CREATE INDEX idx_reports_review ON review_reports(review_id);
CREATE INDEX idx_analytics_user_date ON rating_analytics(user_id, date);

-- Search indexes
CREATE INDEX idx_reviews_search ON reviews USING GIN(search_vector);
CREATE INDEX idx_reviews_text_search ON reviews USING GIN(to_tsvector('english', review_text));
CREATE INDEX idx_reviews_arabic_search ON reviews USING GIN(to_tsvector('arabic', review_text));

-- Composite indexes for common queries
CREATE INDEX idx_reviews_target_rating ON reviews(target_id, overall_rating DESC, created_at DESC);
CREATE INDEX idx_reviews_public_active ON reviews(target_id, visibility, status, created_at DESC) 
    WHERE visibility = 'public' AND status = 'active';
```

## Rating Calculation Engine

### Rating Aggregation Service
```typescript
export class RatingAggregationService {
  async updateUserRating(userId: string): Promise<UserRating> {
    const reviews = await this.getActiveReviews(userId);
    
    if (reviews.length === 0) {
      return this.createEmptyRating(userId);
    }
    
    // Calculate weighted averages
    const weights = this.calculateReviewWeights(reviews);
    const overallRating = this.calculateWeightedAverage(
      reviews.map(r => r.overallRating), 
      weights
    );
    
    const categoryAverages = {
      quality: this.calculateWeightedAverage(reviews.map(r => r.qualityRating), weights),
      timeliness: this.calculateWeightedAverage(reviews.map(r => r.timelinessRating), weights),
      communication: this.calculateWeightedAverage(reviews.map(r => r.communicationRating), weights),
      value: this.calculateWeightedAverage(reviews.map(r => r.valueRating), weights),
      professionalism: this.calculateWeightedAverage(reviews.map(r => r.professionalismRating), weights)
    };
    
    const recommendationPercentage = this.calculateRecommendationRate(reviews);
    const trend = this.calculateRatingTrend(reviews);
    
    return await UserRating.upsert({
      userId,
      overallRating,
      totalReviews: reviews.length,
      ...categoryAverages,
      recommendationPercentage,
      ratingTrend: trend,
      lastReviewDate: Math.max(...reviews.map(r => r.createdAt)),
      updatedAt: new Date()
    });
  }
  
  private calculateReviewWeights(reviews: Review[]): number[] {
    const now = new Date();
    return reviews.map(review => {
      const daysSinceReview = (now.getTime() - review.createdAt.getTime()) / (1000 * 60 * 60 * 24);
      const recencyWeight = Math.exp(-daysSinceReview / 365); // Decay over 1 year
      
      const authorCredibility = this.getAuthorCredibilityScore(review.authorId);
      
      return recencyWeight * authorCredibility;
    });
  }
}
```

## Content Moderation System

### Automated Review Moderation
```typescript
export class ReviewModerationService {
  async moderateReview(reviewId: string): Promise<ModerationResult> {
    const review = await Review.findById(reviewId);
    
    const moderationChecks = await Promise.all([
      this.checkContentAuthenticity(review),
      this.checkLanguageAppropriateness(review),
      this.checkBusinessRelationship(review),
      this.checkCulturalCompliance(review),
      this.checkPersonalInformation(review),
      this.checkCompetitiveInformation(review)
    ]);
    
    const result = this.aggregateModerationResults(moderationChecks);
    
    if (!result.approved) {
      await this.flagReviewForModeration(reviewId, result);
    }
    
    return result;
  }
  
  private async checkBusinessRelationship(review: Review): Promise<CheckResult> {
    const relationship = await BusinessRelationship.findOne({
      where: {
        companyId: review.authorUserType === 'company' ? review.authorId : review.targetId,
        vendorId: review.authorUserType === 'vendor' ? review.authorId : review.targetId,
        status: 'completed'
      }
    });
    
    return {
      passed: !!relationship,
      confidence: relationship ? 1.0 : 0.0,
      reason: relationship ? 'Valid business relationship' : 'No business relationship found'
    };
  }
  
  private async checkCulturalCompliance(review: Review): Promise<CheckResult> {
    // Saudi cultural sensitivity analysis
    const culturalFlags = await this.culturalAnalysisAPI.analyze(review.reviewText);
    
    return {
      passed: culturalFlags.length === 0,
      confidence: 1.0 - (culturalFlags.length * 0.2),
      reason: culturalFlags.length > 0 ? `Cultural sensitivity flags: ${culturalFlags.join(', ')}` : 'Culturally appropriate'
    };
  }
}
```

## Analytics and Insights

### Rating Analytics Service
```typescript
export class RatingAnalyticsService {
  async generateUserAnalytics(userId: string, timeframe: string): Promise<RatingAnalytics> {
    const user = await User.findById(userId);
    const reviews = await this.getReviewsInTimeframe(userId, timeframe);
    
    const analytics = {
      userId,
      timeframe,
      reviewsReceived: reviews.received.length,
      reviewsGiven: reviews.given.length,
      averageRatingReceived: this.calculateAverage(reviews.received.map(r => r.overallRating)),
      averageRatingGiven: this.calculateAverage(reviews.given.map(r => r.overallRating)),
      categoryBreakdown: this.calculateCategoryBreakdown(reviews.received),
      trendAnalysis: await this.calculateTrends(userId, timeframe),
      industryComparison: await this.getIndustryBenchmark(user.industry),
      recommendationRate: this.calculateRecommendationRate(reviews.received),
      responseRate: await this.calculateResponseRate(userId),
      helpfulnessScore: await this.calculateHelpfulnessScore(userId)
    };
    
    await this.cacheAnalytics(userId, analytics);
    return analytics;
  }
  
  async generateIndustryBenchmarks(): Promise<void> {
    const industries = await this.getActiveIndustries();
    
    for (const industry of industries) {
      const industryUsers = await User.findAll({ where: { industry } });
      const allReviews = await this.getIndustryReviews(industry);
      
      const benchmark = {
        industry,
        region: 'Saudi Arabia',
        averageOverallRating: this.calculateAverage(allReviews.map(r => r.overallRating)),
        averageQualityRating: this.calculateAverage(allReviews.map(r => r.qualityRating)),
        averageTimelinessRating: this.calculateAverage(allReviews.map(r => r.timelinessRating)),
        averageCommunicationRating: this.calculateAverage(allReviews.map(r => r.communicationRating)),
        averageValueRating: this.calculateAverage(allReviews.map(r => r.valueRating)),
        averageProfessionalismRating: this.calculateAverage(allReviews.map(r => r.professionalismRating)),
        sampleSize: allReviews.length,
        calculationDate: new Date()
      };
      
      await IndustryBenchmark.upsert(benchmark);
    }
  }
}
```

## Integration Points

### ZATCA Business Verification
```typescript
export class ZATCAIntegrationService {
  async verifyBusinessTransaction(companyId: string, vendorId: string, projectValue: number): Promise<boolean> {
    try {
      const verification = await zatcaAPI.verifyBusinessRelationship({
        companyTaxId: await this.getCompanyTaxId(companyId),
        vendorTaxId: await this.getVendorTaxId(vendorId),
        transactionValue: projectValue,
        verificationDate: new Date()
      });
      
      return verification.isValid && verification.status === 'confirmed';
    } catch (error) {
      console.error('ZATCA verification error:', error);
      return false; // Fail secure - require manual verification
    }
  }
  
  async auditRatingSubmission(review: Review): Promise<void> {
    if (review.projectValue && review.projectValue > 100000) { // SAR 100k threshold
      await zatcaAPI.submitAuditEntry({
        entityId: review.authorId,
        action: 'BUSINESS_PERFORMANCE_REVIEW',
        timestamp: review.createdAt,
        details: {
          targetEntity: review.targetId,
          projectValue: review.projectValue,
          overallRating: review.overallRating,
          businessRelationshipId: review.relationshipId
        },
        digitalSignature: await this.generateReviewSignature(review)
      });
    }
  }
}
```

### MOC Business Registration Verification
```typescript
export class MOCIntegrationService {
  async verifyBusinessLicense(userId: string): Promise<BusinessLicenseStatus> {
    const user = await User.findById(userId);
    
    const verification = await mocAPI.verifyBusinessLicense({
      licenseNumber: user.businessLicense,
      organizationName: user.organizationName,
      organizationType: user.organizationType
    });
    
    return {
      isValid: verification.status === 'active',
      licenseType: verification.licenseType,
      expiryDate: verification.expiryDate,
      allowedActivities: verification.activities,
      complianceStatus: verification.compliance
    };
  }
  
  async reportRatingTrends(): Promise<void> {
    // Quarterly reporting to MOC on platform rating trends
    const trendReport = await this.generateQuarterlyTrendReport();
    
    await mocAPI.submitMarketReport({
      reportType: 'PLATFORM_RATING_TRENDS',
      period: trendReport.period,
      industryBreakdown: trendReport.industries,
      qualityMetrics: trendReport.metrics,
      marketHealth: trendReport.healthIndicators
    });
  }
}
```