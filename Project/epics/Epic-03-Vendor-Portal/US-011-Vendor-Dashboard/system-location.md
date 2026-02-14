# US-011: Vendor Dashboard - System Location

## Technical Implementation Details

### Frontend Implementation
- **Framework**: Next.js 14 with React 18
- **Location**: `/src/pages/vendor/dashboard`
- **Components**: `/src/components/vendor/dashboard/`
  - `DashboardOverview.tsx` - Main dashboard container
  - `MetricsCards.tsx` - Key performance indicators
  - `RecentActivities.tsx` - Activity feed widget
  - `ActiveApplications.tsx` - Current applications overview
  - `FinancialOverview.tsx` - Wallet and earnings summary
  - `QuickActions.tsx` - Action buttons and shortcuts
  - `PerformanceCharts.tsx` - Analytics visualizations

### Backend Services
- **API Endpoint**: `/api/v1/vendor/dashboard`
- **Service Location**: `/src/services/vendorDashboardService.js`
- **Controllers**: `/src/controllers/vendor/dashboardController.js`
- **Middleware**: 
  - Authentication: `/src/middleware/auth.js`
  - Vendor verification: `/src/middleware/vendorVerification.js`
  - Rate limiting: `/src/middleware/rateLimit.js`

### Database Schema
- **Primary Tables**:
  - `vendors` - Vendor profile information
  - `applications` - Application submissions and status
  - `wallet_transactions` - Financial transaction history
  - `vendor_activities` - Activity log tracking
  - `vendor_ratings` - Rating and review data
  - `notifications` - User notification system

### API Endpoints
```
GET /api/v1/vendor/dashboard/overview
GET /api/v1/vendor/dashboard/metrics
GET /api/v1/vendor/dashboard/activities
GET /api/v1/vendor/dashboard/applications
GET /api/v1/vendor/dashboard/financial
GET /api/v1/vendor/dashboard/performance
POST /api/v1/vendor/dashboard/refresh
```

### Security Implementation
- **Authentication**: JWT token validation
- **Authorization**: Vendor role-based access control
- **Data Isolation**: Vendor-specific data queries with user_id filtering
- **Session Management**: Redis-based session storage
- **Rate Limiting**: 100 requests per minute per vendor
- **Data Validation**: Input sanitization and validation middleware

### Caching Strategy
- **Client-side**: React Query with 5-minute stale time
- **Server-side**: Redis caching for frequently accessed data
- **CDN**: Static assets cached for dashboard components
- **Database**: Query result caching for metrics and performance data

### Real-time Features
- **WebSocket Connection**: Socket.io for real-time notifications
- **Event Handling**: Application status updates, new messages, payment confirmations
- **Connection Management**: Automatic reconnection with exponential backoff
- **Namespace**: `/vendor-dashboard` for vendor-specific events

### Performance Monitoring
- **Metrics Collection**: Application performance monitoring (APM)
- **Error Tracking**: Sentry integration for error logging
- **Analytics**: Google Analytics for user interaction tracking
- **Performance Budgets**: Core Web Vitals monitoring

### Integration Points
- **Payment Gateway**: Moyasar API integration for wallet balance
- **Document Service**: Internal document verification system
- **Notification Service**: Internal messaging and notification system
- **Analytics Service**: Business intelligence data collection
- **External APIs**: MOC API for business verification status

### Deployment Configuration
- **Environment**: AWS ECS containers
- **Load Balancing**: Application Load Balancer with health checks
- **Auto-scaling**: Based on CPU utilization and request volume
- **Database**: Amazon RDS PostgreSQL with read replicas
- **File Storage**: Amazon S3 for document and asset storage
- **CDN**: CloudFront for static asset delivery

### Mobile Responsiveness
- **Responsive Design**: CSS Grid and Flexbox for layout adaptation
- **Touch Optimization**: Touch-friendly button sizes and interactions
- **Performance**: Optimized for mobile networks with lazy loading
- **PWA Features**: Progressive Web App capabilities for mobile experience

### Testing Strategy
- **Unit Tests**: Jest for component and service testing
- **Integration Tests**: API endpoint testing with supertest
- **E2E Tests**: Playwright for full user journey testing
- **Performance Tests**: Load testing with Artillery
- **Security Tests**: OWASP compliance and vulnerability scanning