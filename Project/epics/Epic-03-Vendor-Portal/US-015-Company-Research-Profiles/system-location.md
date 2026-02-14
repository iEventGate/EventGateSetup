# US-015: Company Research Profiles - System Location

## Technical Implementation Details

### Frontend Implementation
- **Framework**: Next.js 14 with React 18 and TypeScript
- **Location**: `/src/pages/companies/[companyId]`
- **Main Components**: `/src/components/companies/profile/`
  - `CompanyProfile.tsx` - Main profile page container
  - `CompanyHeader.tsx` - Profile header with key information
  - `CompanyOverview.tsx` - Basic company information section
  - `PerformanceMetrics.tsx` - Business performance dashboard
  - `RatingsAndReviews.tsx` - Review and rating system
  - `RecentActivity.tsx` - Recent events and activity
  - `ContactInformation.tsx` - Contact details section
  - `SimilarCompanies.tsx` - Related company suggestions
  - `CompanyStatistics.tsx` - Analytics and charts
  - `ProfileActions.tsx` - Action buttons (follow, save, share)

### State Management
- **Library**: Redux Toolkit with RTK Query
- **Store Location**: `/src/store/companies/companyProfileSlice.js`
- **API Slice**: `/src/store/api/companyProfileApiSlice.js`
- **Cache Management**: React Query for profile caching
- **Local Storage**: User preferences and followed companies

### Backend Services
- **API Controller**: `/src/controllers/company/companyProfileController.js`
- **Service Layer**: `/src/services/companyProfileService.js`
- **Analytics Service**: `/src/services/companyAnalyticsService.js`
- **Rating Service**: `/src/services/companyRatingService.js`
- **Verification Service**: `/src/services/companyVerificationService.js`

### Database Schema
```sql
-- Company profile extended information
CREATE TABLE company_profiles (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    company_id UUID NOT NULL REFERENCES companies(id),
    description TEXT,
    website_url VARCHAR(255),
    establishment_date DATE,
    company_size VARCHAR(20),
    headquarters_address TEXT,
    branch_locations JSONB,
    business_categories JSONB,
    social_media_links JSONB,
    profile_completeness INTEGER DEFAULT 0,
    last_updated TIMESTAMP DEFAULT NOW(),
    is_public BOOLEAN DEFAULT true
);

-- Company ratings and reviews
CREATE TABLE company_reviews (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    company_id UUID NOT NULL REFERENCES companies(id),
    vendor_id UUID NOT NULL REFERENCES vendors(id),
    event_id UUID REFERENCES events(id),
    overall_rating INTEGER CHECK (overall_rating >= 1 AND overall_rating <= 5),
    communication_rating INTEGER CHECK (communication_rating >= 1 AND communication_rating <= 5),
    payment_rating INTEGER CHECK (payment_rating >= 1 AND payment_rating <= 5),
    professionalism_rating INTEGER CHECK (professionalism_rating >= 1 AND professionalism_rating <= 5),
    review_text TEXT,
    is_anonymous BOOLEAN DEFAULT false,
    is_verified BOOLEAN DEFAULT false,
    helpful_votes INTEGER DEFAULT 0,
    created_at TIMESTAMP DEFAULT NOW(),
    UNIQUE(company_id, vendor_id, event_id)
);

-- Company performance metrics
CREATE TABLE company_metrics (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    company_id UUID NOT NULL REFERENCES companies(id),
    total_events INTEGER DEFAULT 0,
    active_events INTEGER DEFAULT 0,
    completed_events INTEGER DEFAULT 0,
    average_project_value DECIMAL(15,2),
    average_response_time INTERVAL,
    payment_reliability_score DECIMAL(3,2),
    vendor_satisfaction_score DECIMAL(3,2),
    last_calculated TIMESTAMP DEFAULT NOW(),
    calculation_period DATE
);

-- Company profile views and interactions
CREATE TABLE company_profile_interactions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    company_id UUID NOT NULL REFERENCES companies(id),
    viewer_id UUID REFERENCES users(id),
    interaction_type VARCHAR(50) NOT NULL,
    interaction_data JSONB,
    created_at TIMESTAMP DEFAULT NOW(),
    ip_address INET,
    user_agent TEXT
);
```

### API Endpoints
```
# Company Profile
GET    /api/v1/companies/:id/profile
GET    /api/v1/companies/:id/public-profile
PUT    /api/v1/companies/:id/profile
GET    /api/v1/companies/:id/metrics
GET    /api/v1/companies/:id/reviews

# Company Discovery
GET    /api/v1/companies/search
GET    /api/v1/companies/similar/:id
GET    /api/v1/companies/featured
GET    /api/v1/companies/by-category/:category

# Ratings and Reviews
POST   /api/v1/companies/:id/reviews
GET    /api/v1/companies/:id/reviews/:reviewId
PUT    /api/v1/companies/:id/reviews/:reviewId/helpful
DELETE /api/v1/companies/:id/reviews/:reviewId

# Profile Interactions
POST   /api/v1/companies/:id/follow
POST   /api/v1/companies/:id/save
POST   /api/v1/companies/:id/share
GET    /api/v1/companies/:id/analytics
```

### Profile Analytics Implementation
- **View Tracking**: Track profile views with user attribution
- **Interaction Analytics**: Monitor clicks, follows, and saves
- **Search Analytics**: Track how users discover profiles
- **Conversion Metrics**: Measure profile-to-contact conversion
- **Performance Metrics**: Monitor profile load times and engagement

### Rating and Review System
- **Review Validation**: Automated validation for review authenticity
- **Sentiment Analysis**: NLP analysis of review content
- **Moderation Queue**: Manual review for flagged content
- **Review Aggregation**: Real-time calculation of average ratings
- **Review Helpfulness**: Community voting on review quality

### Search and Discovery
- **Elasticsearch Integration**: Full-text search across company profiles
- **Faceted Search**: Filter by industry, size, location, rating
- **Recommendation Engine**: ML-based similar company suggestions
- **Trending Companies**: Algorithm for trending company identification
- **Geographic Search**: Location-based company discovery

### Caching Strategy
- **Profile Cache**: Redis cache for complete profile data (30 minutes)
- **Metrics Cache**: Redis cache for performance metrics (1 hour)
- **Review Cache**: Redis cache for review summaries (15 minutes)
- **Search Cache**: Elasticsearch caching for search results
- **CDN Cache**: Static assets cached globally via CloudFront

### Security and Privacy
- **Data Masking**: Sensitive information masked based on user permissions
- **Access Control**: Role-based access to different profile sections
- **Privacy Settings**: Company-controlled privacy preferences
- **Audit Logging**: Complete audit trail for profile access
- **GDPR Compliance**: Data protection and right-to-be-forgotten

### Performance Optimization
- **Database Indexing**:
  ```sql
  CREATE INDEX idx_company_profiles_company ON company_profiles(company_id);
  CREATE INDEX idx_reviews_company_rating ON company_reviews(company_id, overall_rating);
  CREATE INDEX idx_metrics_company_period ON company_metrics(company_id, calculation_period);
  CREATE INDEX idx_interactions_company_type ON company_profile_interactions(company_id, interaction_type);
  ```
- **Query Optimization**: Optimized queries for profile data aggregation
- **Image Optimization**: Automatic image resizing and WebP conversion
- **Lazy Loading**: Progressive loading of profile sections

### Real-time Features
- **Live Updates**: Real-time updates for metrics and reviews
- **WebSocket Integration**: Live notifications for profile interactions
- **Activity Feeds**: Real-time activity updates
- **Instant Search**: Live search results as user types
- **Dynamic Recommendations**: Real-time similar company updates

### Mobile Optimization
- **Responsive Design**: Mobile-first responsive profile layout
- **Touch Interactions**: Touch-optimized interface elements
- **Progressive Loading**: Optimized for mobile network conditions
- **App Integration**: Deep linking support for mobile applications
- **Offline Capability**: Cached profile viewing when offline

### Integration Points
- **Event Management**: Integration with company event listings
- **Messaging System**: Direct integration with platform messaging
- **Vendor Management**: Cross-reference with vendor interactions
- **Analytics Platform**: Data pipeline to business intelligence
- **External APIs**: Integration with government verification APIs

### Monitoring and Analytics
- **Profile Performance**: Monitor profile view patterns and engagement
- **Search Analytics**: Track company discovery patterns
- **Review Analytics**: Monitor review quality and sentiment trends
- **Business Intelligence**: Company profile insights for platform optimization
- **User Behavior**: Track how vendors use company profiles

### Testing Strategy
- **Unit Tests**: Jest for component and service testing
- **Integration Tests**: API endpoint testing with real data
- **E2E Tests**: Playwright for complete user journey testing
- **Performance Tests**: Load testing for popular company profiles
- **Accessibility Tests**: WCAG compliance for profile accessibility