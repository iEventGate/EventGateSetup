# US-028: Platform Configuration - System Location

## Frontend Implementation

### Next.js 14 Application Structure
```
/src/app/admin/
├── configuration/
│   ├── page.tsx                    # Main configuration dashboard
│   ├── layout.tsx                  # Configuration layout
│   ├── features/
│   │   ├── page.tsx                # Feature flag management
│   │   └── [flagId]/
│   │       └── page.tsx            # Individual feature config
│   ├── business-rules/
│   │   ├── page.tsx                # Business rules configuration
│   │   ├── financial/
│   │   │   └── page.tsx            # Financial settings
│   │   └── verification/
│   │       └── page.tsx            # Verification rules
│   ├── integrations/
│   │   ├── page.tsx                # Integration settings
│   │   ├── moc/
│   │   │   └── page.tsx            # MOC API configuration
│   │   ├── zatca/
│   │   │   └── page.tsx            # ZATCA integration
│   │   └── payments/
│   │       └── page.tsx            # Payment gateway config
│   ├── security/
│   │   ├── page.tsx                # Security settings
│   │   ├── passwords/
│   │   │   └── page.tsx            # Password policies
│   │   └── sessions/
│   │       └── page.tsx            # Session management
│   ├── notifications/
│   │   ├── page.tsx                # Notification settings
│   │   ├── templates/
│   │   │   └── page.tsx            # Email/SMS templates
│   │   └── channels/
│   │       └── page.tsx            # Communication channels
│   └── components/
│       ├── ConfigurationCard.tsx   # Config item display
│       ├── FeatureFlagToggle.tsx   # Feature flag control
│       ├── ConfigurationForm.tsx   # Generic config form
│       ├── ApprovalWorkflow.tsx    # Change approval
│       ├── EnvironmentSync.tsx     # Environment management
│       └── ConfigurationHistory.tsx # Change history
```

### React Components Location
- **Path**: `/src/components/admin/configuration/`
- **Key Components**:
  - `ConfigurationManager.tsx` - Main configuration interface
  - `FeatureFlagDashboard.tsx` - Feature flag management
  - `BusinessRuleEditor.tsx` - Business rule configuration
  - `IntegrationPanel.tsx` - External integration settings
  - `SecurityConfigPanel.tsx` - Security settings management

### TypeScript Interfaces
- **Path**: `/src/types/admin/configuration.ts`
- **Key Interfaces**:
  ```typescript
  interface ConfigurationItem {
    id: string;
    category: string;
    name: string;
    value: any;
    dataType: 'string' | 'number' | 'boolean' | 'json';
    description: string;
    isSecret: boolean;
    requiresApproval: boolean;
    environment: string;
    lastModified: Date;
    modifiedBy: string;
  }
  
  interface FeatureFlag {
    id: string;
    name: string;
    description: string;
    isEnabled: boolean;
    rolloutPercentage: number;
    targetSegments: string[];
    environment: string;
    expirationDate?: Date;
    createdBy: string;
  }
  ```

## Backend API Implementation

### Node.js API Structure
```
/src/api/admin/configuration/
├── index.ts                    # GET /api/admin/configuration
├── categories/
│   ├── [category].ts           # GET /api/admin/configuration/categories/[category]
│   └── index.ts               # GET /api/admin/configuration/categories
├── features/
│   ├── flags.ts               # GET/POST/PUT /api/admin/configuration/features/flags
│   ├── [flagId].ts            # GET/PUT/DELETE /api/admin/configuration/features/flags/[id]
│   └── toggle.ts              # POST /api/admin/configuration/features/toggle
├── business-rules/
│   ├── financial.ts           # GET/PUT /api/admin/configuration/business-rules/financial
│   ├── verification.ts        # GET/PUT /api/admin/configuration/business-rules/verification
│   └── commission.ts          # GET/PUT /api/admin/configuration/business-rules/commission
├── integrations/
│   ├── moc.ts                 # GET/PUT /api/admin/configuration/integrations/moc
│   ├── zatca.ts               # GET/PUT /api/admin/configuration/integrations/zatca
│   └── payments.ts            # GET/PUT /api/admin/configuration/integrations/payments
├── security/
│   ├── passwords.ts           # GET/PUT /api/admin/configuration/security/passwords
│   ├── sessions.ts            # GET/PUT /api/admin/configuration/security/sessions
│   └── mfa.ts                 # GET/PUT /api/admin/configuration/security/mfa
├── notifications/
│   ├── templates.ts           # GET/POST/PUT/DELETE /api/admin/configuration/notifications/templates
│   ├── channels.ts            # GET/PUT /api/admin/configuration/notifications/channels
│   └── settings.ts            # GET/PUT /api/admin/configuration/notifications/settings
├── environment/
│   ├── sync.ts                # POST /api/admin/configuration/environment/sync
│   ├── backup.ts              # POST /api/admin/configuration/environment/backup
│   └── restore.ts             # POST /api/admin/configuration/environment/restore
└── approval/
    ├── submit.ts              # POST /api/admin/configuration/approval/submit
    ├── approve.ts             # POST /api/admin/configuration/approval/approve
    └── history.ts             # GET /api/admin/configuration/approval/history
```

### API Endpoints

#### Configuration Management
```
GET /api/admin/configuration
GET /api/admin/configuration/categories
GET /api/admin/configuration/categories/{category}
PUT /api/admin/configuration/update
POST /api/admin/configuration/validate
```

#### Feature Flag Management
```
GET /api/admin/configuration/features/flags
POST /api/admin/configuration/features/flags
PUT /api/admin/configuration/features/flags/{id}
DELETE /api/admin/configuration/features/flags/{id}
POST /api/admin/configuration/features/toggle/{id}
```

#### Business Rules Configuration
```
GET /api/admin/configuration/business-rules
PUT /api/admin/configuration/business-rules/financial
PUT /api/admin/configuration/business-rules/verification
GET /api/admin/configuration/business-rules/history
```

#### Integration Configuration
```
GET /api/admin/configuration/integrations
PUT /api/admin/configuration/integrations/moc
PUT /api/admin/configuration/integrations/zatca
POST /api/admin/configuration/integrations/test-connection
```

## Database Schema

### PostgreSQL Tables

#### Platform Configuration
```sql
CREATE TABLE platform_configuration (
    id SERIAL PRIMARY KEY,
    category VARCHAR(100) NOT NULL,
    config_key VARCHAR(255) NOT NULL UNIQUE,
    config_value TEXT,
    data_type VARCHAR(20) CHECK (data_type IN ('string', 'number', 'boolean', 'json', 'encrypted')),
    description TEXT,
    is_secret BOOLEAN DEFAULT false,
    requires_approval BOOLEAN DEFAULT false,
    environment VARCHAR(20) DEFAULT 'production',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    created_by INTEGER REFERENCES admin_users(id),
    updated_by INTEGER REFERENCES admin_users(id),
    INDEX idx_category (category),
    INDEX idx_config_key (config_key),
    INDEX idx_environment (environment)
);
```

#### Feature Flags
```sql
CREATE TABLE feature_flags (
    id SERIAL PRIMARY KEY,
    flag_key VARCHAR(255) NOT NULL UNIQUE,
    name VARCHAR(255) NOT NULL,
    description TEXT,
    is_enabled BOOLEAN DEFAULT false,
    rollout_percentage INTEGER DEFAULT 0 CHECK (rollout_percentage >= 0 AND rollout_percentage <= 100),
    target_segments JSONB,
    environment VARCHAR(20) DEFAULT 'production',
    expiration_date TIMESTAMP,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    created_by INTEGER REFERENCES admin_users(id),
    updated_by INTEGER REFERENCES admin_users(id),
    INDEX idx_flag_key (flag_key),
    INDEX idx_environment (environment),
    INDEX idx_is_enabled (is_enabled)
);
```

#### Configuration Change Log
```sql
CREATE TABLE configuration_change_log (
    id SERIAL PRIMARY KEY,
    change_type VARCHAR(20) CHECK (change_type IN ('create', 'update', 'delete')),
    table_name VARCHAR(100) NOT NULL,
    record_id INTEGER NOT NULL,
    old_values JSONB,
    new_values JSONB,
    change_reason TEXT,
    admin_user_id INTEGER NOT NULL REFERENCES admin_users(id),
    ip_address INET,
    user_agent TEXT,
    environment VARCHAR(20),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_table_record (table_name, record_id),
    INDEX idx_admin_user_id (admin_user_id),
    INDEX idx_created_at (created_at)
);
```

#### Configuration Approval Workflow
```sql
CREATE TABLE configuration_approvals (
    id SERIAL PRIMARY KEY,
    change_request_id VARCHAR(255) NOT NULL UNIQUE,
    configuration_category VARCHAR(100) NOT NULL,
    proposed_changes JSONB NOT NULL,
    business_justification TEXT,
    impact_assessment VARCHAR(20) CHECK (impact_assessment IN ('low', 'medium', 'high')),
    status VARCHAR(20) DEFAULT 'pending' CHECK (status IN ('pending', 'approved', 'rejected', 'implemented')),
    requested_by INTEGER NOT NULL REFERENCES admin_users(id),
    approved_by INTEGER REFERENCES admin_users(id),
    implementation_date TIMESTAMP,
    rollback_plan TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_status (status),
    INDEX idx_requested_by (requested_by),
    INDEX idx_implementation_date (implementation_date)
);
```

#### Environment Configuration
```sql
CREATE TABLE environment_configurations (
    id SERIAL PRIMARY KEY,
    environment_name VARCHAR(50) NOT NULL,
    configuration_snapshot JSONB NOT NULL,
    backup_location TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    created_by INTEGER REFERENCES admin_users(id),
    is_active BOOLEAN DEFAULT true,
    INDEX idx_environment_name (environment_name),
    INDEX idx_created_at (created_at),
    INDEX idx_is_active (is_active)
);
```

### Database Views

#### Configuration Dashboard View
```sql
CREATE VIEW vw_configuration_dashboard AS
SELECT 
    category,
    COUNT(*) as total_configs,
    COUNT(CASE WHEN requires_approval = true THEN 1 END) as approval_required_count,
    COUNT(CASE WHEN is_secret = true THEN 1 END) as secret_configs_count,
    MAX(updated_at) as last_modified
FROM platform_configuration 
WHERE environment = 'production'
GROUP BY category;
```

## Services and Business Logic

### Configuration Service
- **Path**: `/src/services/admin/configurationService.ts`
- **Responsibilities**:
  - Configuration CRUD operations
  - Change validation and approval workflow
  - Environment synchronization
  - Configuration backup and restore

### Feature Flag Service
- **Path**: `/src/services/admin/featureFlagService.ts`
- **Functions**:
  ```typescript
  class FeatureFlagService {
    async createFeatureFlag(flag: CreateFeatureFlagDto): Promise<FeatureFlag>
    async toggleFeatureFlag(flagId: string, enabled: boolean): Promise<void>
    async updateRolloutPercentage(flagId: string, percentage: number): Promise<void>
    async checkFeatureEnabled(flagKey: string, userId: string): Promise<boolean>
    async getFeatureFlagsForUser(userId: string): Promise<Record<string, boolean>>
  }
  ```

### Configuration Validation Service
- **Path**: `/src/services/admin/configValidationService.ts`
- **Validation Rules**:
  - Data type validation
  - Business rule constraints
  - Integration connectivity tests
  - Security policy compliance

## Configuration Management Infrastructure

### Configuration Storage Strategy
```
Redis Cache (Hot Configuration):
├── config:{environment}:{category}:{key} - TTL: 5 minutes
├── feature-flags:{environment}:{userId} - TTL: 1 hour
├── feature-flag:{flagKey} - TTL: 5 minutes
└── config-version:{environment} - TTL: None

Database (Source of Truth):
├── platform_configuration (persistent)
├── feature_flags (persistent)
├── configuration_change_log (audit trail)
└── configuration_approvals (workflow)
```

### Configuration Deployment Pipeline
- **Path**: `/src/services/deployment/configDeploymentService.ts`
- **Process**:
  1. Configuration validation
  2. Approval workflow (if required)
  3. Staging environment testing
  4. Production deployment
  5. Health checks and rollback capability

## External Integration Configuration

### MOC API Configuration
- **Service**: `/src/services/external/config/mocConfigService.ts`
- **Configuration Items**:
  - API endpoint URLs
  - Authentication credentials
  - Request timeout settings
  - Rate limiting parameters
  - Retry and circuit breaker settings

### ZATCA Integration Configuration
- **Service**: `/src/services/external/config/zatcaConfigService.ts`
- **Configuration Items**:
  - Certificate management
  - API environment settings
  - Batch processing parameters
  - Error handling configuration

### Payment Gateway Configuration
- **Service**: `/src/services/external/config/paymentConfigService.ts`
- **Configuration Items**:
  - Moyasar API credentials
  - Payment method availability
  - Transaction limits
  - Webhook configurations

## Security and Secrets Management

### Secrets Management
- **Service**: AWS Secrets Manager integration
- **Path**: `/src/services/security/secretsManagerService.ts`
- **Encrypted Configuration**: Database-level encryption for sensitive values

### Configuration Access Control
- **Middleware**: `/src/middleware/admin/configAuthMiddleware.ts`
- **Permissions**:
  - `config:read` - View configuration
  - `config:write` - Modify configuration
  - `config:approve` - Approve configuration changes
  - `config:deploy` - Deploy configuration changes

## Real-time Configuration Updates

### Configuration Broadcasting
- **WebSocket**: `/src/services/websocket/configUpdateSocket.ts`
- **Events**:
  - `config:updated`
  - `feature-flag:toggled`
  - `approval:required`
  - `deployment:completed`

### Configuration Synchronization
- **Service**: `/src/services/sync/configSyncService.ts`
- **Strategy**: Event-driven propagation with eventual consistency
- **Failsafe**: Periodic full synchronization every 5 minutes

## Monitoring and Observability

### Configuration Metrics
- **Metrics Service**: `/src/services/monitoring/configMetricsService.ts`
- **Tracked Metrics**:
  - Configuration change frequency
  - Feature flag usage statistics
  - Approval workflow performance
  - Environment synchronization success rate

### Health Checks
- **Health Service**: `/src/services/health/configHealthService.ts`
- **Checks**:
  - Configuration service availability
  - Database connectivity
  - External integration configuration validity
  - Feature flag evaluation performance