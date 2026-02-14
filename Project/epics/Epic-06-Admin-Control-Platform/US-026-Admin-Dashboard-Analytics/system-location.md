# US-026: Admin Dashboard Analytics - System Location

## Frontend Implementation

### Next.js 14 Application Structure
```
/src/app/admin/
├── dashboard/
│   ├── page.tsx                    # Main dashboard page
│   ├── layout.tsx                  # Admin layout wrapper
│   ├── loading.tsx                 # Loading states
│   └── components/
│       ├── DashboardOverview.tsx   # KPI cards component
│       ├── UserAnalytics.tsx       # User metrics display
│       ├── FinancialMetrics.tsx    # Financial dashboard
│       ├── EventAnalytics.tsx      # Event statistics
│       ├── SystemHealth.tsx        # Performance monitoring
│       ├── ComplianceReports.tsx   # Audit and compliance
│       └── CustomizableDashboard.tsx # Layout configuration
├── analytics/
│   ├── real-time/
│   ├── reports/
│   └── exports/
└── components/
    ├── charts/                     # Reusable chart components
    ├── widgets/                    # Dashboard widgets
    └── filters/                    # Filter components
```

### React Components Location
- **Path**: `/src/components/admin/dashboard/`
- **Key Components**:
  - `MetricCard.tsx` - KPI display component
  - `ChartContainer.tsx` - Chart wrapper with error boundaries
  - `DataTable.tsx` - Sortable, filterable tables
  - `ExportButton.tsx` - Data export functionality
  - `AlertNotification.tsx` - Real-time alerts display

### TypeScript Interfaces
- **Path**: `/src/types/admin/dashboard.ts`
- **Key Interfaces**:
  ```typescript
  interface DashboardMetrics {
    users: UserMetrics;
    financial: FinancialMetrics;
    events: EventMetrics;
    system: SystemMetrics;
    compliance: ComplianceMetrics;
  }
  
  interface AdminDashboardState {
    data: DashboardMetrics;
    filters: DashboardFilters;
    loading: boolean;
    error: string | null;
  }
  ```

## Backend API Implementation

### Node.js API Structure
```
/src/api/admin/
├── dashboard/
│   ├── metrics.ts              # GET /api/admin/dashboard/metrics
│   ├── users.ts                # GET /api/admin/dashboard/users
│   ├── financial.ts            # GET /api/admin/dashboard/financial
│   ├── events.ts               # GET /api/admin/dashboard/events
│   ├── system.ts               # GET /api/admin/dashboard/system
│   └── compliance.ts           # GET /api/admin/dashboard/compliance
├── analytics/
│   ├── real-time.ts            # WebSocket endpoint for live data
│   ├── reports.ts              # POST /api/admin/analytics/reports
│   └── export.ts               # POST /api/admin/analytics/export
└── middleware/
    ├── adminAuth.ts            # Admin authentication middleware
    ├── rateLimit.ts            # API rate limiting
    └── auditLog.ts             # Admin action logging
```

### API Endpoints

#### Core Dashboard Endpoints
```
GET /api/admin/dashboard/overview
GET /api/admin/dashboard/metrics?period={period}&filters={filters}
GET /api/admin/dashboard/users/analytics
GET /api/admin/dashboard/financial/summary
GET /api/admin/dashboard/events/performance
GET /api/admin/dashboard/system/health
GET /api/admin/dashboard/compliance/status
```

#### Real-time Data Endpoints
```
WebSocket: /ws/admin/dashboard/live
GET /api/admin/dashboard/real-time/metrics
POST /api/admin/dashboard/alerts/subscribe
```

#### Export and Reporting Endpoints
```
POST /api/admin/analytics/export
GET /api/admin/analytics/reports/{reportId}
POST /api/admin/analytics/schedule-report
DELETE /api/admin/analytics/scheduled-report/{id}
```

## Database Schema

### PostgreSQL Tables

#### Admin Dashboard Configuration
```sql
CREATE TABLE admin_dashboard_config (
    id SERIAL PRIMARY KEY,
    admin_user_id INTEGER REFERENCES admin_users(id),
    widget_layout JSONB NOT NULL,
    visible_widgets JSONB NOT NULL,
    refresh_interval INTEGER DEFAULT 300,
    theme VARCHAR(20) DEFAULT 'light',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

#### Analytics Cache
```sql
CREATE TABLE analytics_cache (
    id SERIAL PRIMARY KEY,
    cache_key VARCHAR(255) UNIQUE NOT NULL,
    data JSONB NOT NULL,
    expires_at TIMESTAMP NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_cache_key (cache_key),
    INDEX idx_expires_at (expires_at)
);
```

#### Admin Activity Log
```sql
CREATE TABLE admin_activity_log (
    id SERIAL PRIMARY KEY,
    admin_user_id INTEGER REFERENCES admin_users(id),
    action_type VARCHAR(100) NOT NULL,
    resource_type VARCHAR(100) NOT NULL,
    resource_id VARCHAR(255),
    details JSONB,
    ip_address INET,
    user_agent TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_admin_user_id (admin_user_id),
    INDEX idx_action_type (action_type),
    INDEX idx_created_at (created_at)
);
```

#### System Metrics Archive
```sql
CREATE TABLE system_metrics_archive (
    id SERIAL PRIMARY KEY,
    metric_type VARCHAR(100) NOT NULL,
    metric_value DECIMAL(15,4) NOT NULL,
    unit VARCHAR(50),
    timestamp TIMESTAMP NOT NULL,
    metadata JSONB,
    INDEX idx_metric_type_timestamp (metric_type, timestamp),
    INDEX idx_timestamp (timestamp)
);
```

### Database Views

#### Real-time Dashboard View
```sql
CREATE VIEW vw_dashboard_realtime AS
SELECT 
    (SELECT COUNT(*) FROM users WHERE status = 'active') as active_users,
    (SELECT COUNT(*) FROM events WHERE status = 'active') as active_events,
    (SELECT COALESCE(SUM(amount), 0) FROM transactions WHERE DATE(created_at) = CURRENT_DATE) as daily_revenue,
    (SELECT COUNT(*) FROM admin_approval_queue WHERE status = 'pending') as pending_approvals,
    CURRENT_TIMESTAMP as last_updated;
```

#### Financial Summary View
```sql
CREATE VIEW vw_financial_summary AS
SELECT 
    DATE(created_at) as date,
    SUM(CASE WHEN type = 'payment' THEN amount ELSE 0 END) as revenue,
    SUM(CASE WHEN type = 'commission' THEN amount ELSE 0 END) as commission,
    SUM(CASE WHEN type = 'refund' THEN -amount ELSE 0 END) as refunds,
    COUNT(*) as transaction_count
FROM transactions 
WHERE created_at >= CURRENT_DATE - INTERVAL '90 days'
GROUP BY DATE(created_at)
ORDER BY date DESC;
```

## Services and Business Logic

### Analytics Service
- **Path**: `/src/services/admin/analyticsService.ts`
- **Responsibilities**:
  - Data aggregation and calculation
  - Real-time metrics generation
  - Cache management
  - External API integration (MOC, ZATCA, SAMA)

### Dashboard Service
- **Path**: `/src/services/admin/dashboardService.ts`
- **Functions**:
  ```typescript
  class DashboardService {
    async getOverviewMetrics(filters: DashboardFilters): Promise<OverviewMetrics>
    async getUserAnalytics(period: TimePeriod): Promise<UserAnalytics>
    async getFinancialMetrics(dateRange: DateRange): Promise<FinancialMetrics>
    async getSystemHealth(): Promise<SystemHealth>
    async generateReport(config: ReportConfig): Promise<ReportResult>
  }
  ```

### Compliance Service
- **Path**: `/src/services/admin/complianceService.ts`
- **Integration Points**:
  - SAMA API integration
  - ZATCA real-time reporting
  - MOC data synchronization
  - Audit trail generation

## External Integrations

### SAMA Integration
- **Endpoint**: `https://api.sama.gov.sa/v1/fintech/reporting`
- **Service**: `/src/services/external/samaService.ts`
- **Authentication**: OAuth 2.0 with client credentials
- **Rate Limits**: 1000 requests/hour

### ZATCA Integration
- **Endpoint**: `https://gw-fatoora.zatca.gov.sa/e-invoicing/core/`
- **Service**: `/src/services/external/zatcaService.ts`
- **Authentication**: Certificate-based authentication
- **Real-time**: Tax invoice submission within 24 hours

### MOC API Integration
- **Endpoint**: `https://api.moc.gov.sa/v2/`
- **Service**: `/src/services/external/mocService.ts`
- **Sync Frequency**: Daily at 2 AM
- **Data**: Company verification and license status

## Caching Strategy

### Redis Cache Structure
```
admin:dashboard:overview:{userId} - TTL: 5 minutes
admin:dashboard:financial:summary:{dateRange} - TTL: 1 hour
admin:dashboard:system:metrics - TTL: 30 seconds
admin:dashboard:compliance:status - TTL: 15 minutes
admin:dashboard:user:analytics:{period} - TTL: 30 minutes
```

### Cache Service
- **Path**: `/src/services/cache/dashboardCacheService.ts`
- **Strategy**: Write-through caching with automatic invalidation
- **Backup**: Fallback to database on cache miss

## Monitoring and Logging

### Application Performance Monitoring
- **Service**: AWS CloudWatch
- **Custom Metrics**: Dashboard load time, API response time
- **Alerts**: Performance degradation notifications

### Error Tracking
- **Service**: Sentry integration
- **Path**: `/src/utils/errorTracking.ts`
- **Scope**: Admin dashboard errors and user actions

### Audit Logging
- **Service**: `/src/services/audit/auditLogger.ts`
- **Storage**: PostgreSQL + AWS CloudTrail
- **Retention**: 7 years for compliance

## Security Implementation

### Authentication
- **Method**: JWT + MFA
- **Session Management**: Redis-based sessions
- **Timeout**: 4 hours inactivity

### Authorization
- **Method**: Role-based access control (RBAC)
- **Middleware**: `/src/middleware/admin/authMiddleware.ts`
- **Permissions**: Granular dashboard section access

### Data Protection
- **Encryption**: AES-256 for sensitive data
- **API Security**: Rate limiting, CORS, CSRF protection
- **Compliance**: GDPR-style data protection for Saudi regulations