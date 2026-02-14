# US-014: Application Tracking - System Location

## Technical Implementation Details

### Frontend Implementation
- **Framework**: Next.js 14 with React 18 and TypeScript
- **Location**: `/src/pages/vendor/applications`
- **Main Components**: `/src/components/vendor/applications/`
  - `ApplicationDashboard.tsx` - Main tracking dashboard
  - `ApplicationList.tsx` - Application list view
  - `ApplicationCard.tsx` - Individual application card
  - `ApplicationDetails.tsx` - Detailed application view
  - `StatusTimeline.tsx` - Status progression timeline
  - `ApplicationFilters.tsx` - Filtering and search interface
  - `ApplicationAnalytics.tsx` - Performance analytics
  - `NotificationSettings.tsx` - Notification preferences

### State Management
- **Library**: Redux Toolkit with RTK Query
- **Store Location**: `/src/store/vendor/applicationsSlice.js`
- **API Slice**: `/src/store/api/applicationsApiSlice.js`
- **Real-time Updates**: Socket.io integration
- **Local Storage**: Filter preferences and view settings

### Backend Services
- **API Controller**: `/src/controllers/vendor/applicationTrackingController.js`
- **Service Layer**: `/src/services/applicationTrackingService.js`
- **Status Service**: `/src/services/applicationStatusService.js`
- **Analytics Service**: `/src/services/applicationAnalyticsService.js`
- **Notification Service**: `/src/services/applicationNotificationService.js`

### Database Schema
```sql
-- Application status history
CREATE TABLE application_status_history (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    application_id UUID NOT NULL REFERENCES applications(id),
    previous_status VARCHAR(50),
    new_status VARCHAR(50) NOT NULL,
    changed_by UUID NOT NULL REFERENCES users(id),
    change_reason TEXT,
    automated BOOLEAN DEFAULT false,
    created_at TIMESTAMP DEFAULT NOW(),
    metadata JSONB
);

-- Application tracking metadata
CREATE TABLE application_tracking (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    application_id UUID NOT NULL REFERENCES applications(id),
    vendor_id UUID NOT NULL REFERENCES vendors(id),
    last_viewed TIMESTAMP DEFAULT NOW(),
    view_count INTEGER DEFAULT 0,
    notification_preferences JSONB,
    vendor_notes TEXT,
    is_archived BOOLEAN DEFAULT false,
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);
```

### API Endpoints
```
# Application Tracking
GET    /api/v1/vendor/applications
GET    /api/v1/vendor/applications/:id
PUT    /api/v1/vendor/applications/:id/notes
POST   /api/v1/vendor/applications/:id/withdraw
GET    /api/v1/vendor/applications/:id/timeline

# Analytics and Reports
GET    /api/v1/vendor/applications/analytics
GET    /api/v1/vendor/applications/performance
POST   /api/v1/vendor/applications/export
```

### Real-time Communication
- **WebSocket Namespace**: `/vendor-applications`
- **Event Types**:
  - `status_updated` - Application status changes
  - `timeline_updated` - New timeline events
  - `notification_received` - New notifications
- **Connection Management**: Automatic reconnection with exponential backoff

### Performance Optimization
- **Database Indices**:
  ```sql
  CREATE INDEX idx_applications_vendor_status ON applications(vendor_id, status);
  CREATE INDEX idx_status_history_application ON application_status_history(application_id, created_at);
  CREATE INDEX idx_tracking_vendor ON application_tracking(vendor_id, is_archived);
  ```
- **Caching Strategy**: Redis cache for application lists and analytics
- **Lazy Loading**: Pagination for large application lists

### Security Implementation
- **Authorization**: JWT-based authentication with vendor scope
- **Data Isolation**: Strict vendor-specific data filtering
- **Rate Limiting**: API rate limits per vendor account
- **Audit Logging**: Complete audit trail for all tracking actions

### Integration Points
- **Application Management**: Bidirectional sync with application system
- **Event Management**: Integration with event lifecycle tracking
- **Notification Engine**: Integration with platform notification system
- **Analytics Platform**: Data pipeline for business intelligence