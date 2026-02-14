# US-029: Financial Management - System Location

## Frontend Implementation

### Next.js 14 Application Structure
```
/src/app/admin/
├── financial/
│   ├── page.tsx                    # Main financial dashboard
│   ├── layout.tsx                  # Financial section layout
│   ├── revenue/
│   │   ├── page.tsx                # Revenue analytics
│   │   ├── trends/
│   │   │   └── page.tsx            # Revenue trend analysis
│   │   └── forecasting/
│   │       └── page.tsx            # Revenue forecasting
│   ├── commissions/
│   │   ├── page.tsx                # Commission management
│   │   ├── rates/
│   │   │   └── page.tsx            # Commission rate config
│   │   ├── processing/
│   │   │   └── page.tsx            # Commission processing
│   │   └── disputes/
│   │       └── page.tsx            # Commission disputes
│   ├── payments/
│   │   ├── page.tsx                # Payment oversight
│   │   ├── gateways/
│   │   │   └── page.tsx            # Payment gateway management
│   │   ├── refunds/
│   │   │   └── page.tsx            # Refund processing
│   │   └── reconciliation/
│   │       └── page.tsx            # Payment reconciliation
│   ├── subscriptions/
│   │   ├── page.tsx                # Subscription management
│   │   ├── plans/
│   │   │   └── page.tsx            # Subscription plans
│   │   └── analytics/
│   │       └── page.tsx            # Subscription analytics
│   ├── compliance/
│   │   ├── page.tsx                # Compliance dashboard
│   │   ├── sama/
│   │   │   └── page.tsx            # SAMA reporting
│   │   ├── zatca/
│   │   │   └── page.tsx            # ZATCA tax reporting
│   │   └── audits/
│   │       └── page.tsx            # Audit management
│   ├── wallets/
│   │   ├── page.tsx                # Wallet management
│   │   ├── balances/
│   │   │   └── page.tsx            # Balance management
│   │   └── transactions/
│   │       └── page.tsx            # Wallet transactions
│   └── components/
│       ├── FinancialDashboard.tsx  # Main dashboard component
│       ├── RevenueChart.tsx        # Revenue visualization
│       ├── CommissionManager.tsx   # Commission management
│       ├── PaymentProcessor.tsx    # Payment processing
│       ├── ComplianceReports.tsx   # Compliance reporting
│       └── FinancialKPIs.tsx       # Financial metrics
```

### React Components Location
- **Path**: `/src/components/admin/financial/`
- **Key Components**:
  - `FinancialOverview.tsx` - Main financial metrics display
  - `CommissionCalculator.tsx` - Commission calculation engine
  - `PaymentGatewayStatus.tsx` - Payment gateway monitoring
  - `ComplianceTracker.tsx` - Regulatory compliance tracking
  - `FinancialReporting.tsx` - Report generation interface

### TypeScript Interfaces
- **Path**: `/src/types/admin/financial.ts`
- **Key Interfaces**:
  ```typescript
  interface FinancialMetrics {
    revenue: RevenueMetrics;
    commissions: CommissionMetrics;
    payments: PaymentMetrics;
    subscriptions: SubscriptionMetrics;
    compliance: ComplianceMetrics;
  }
  
  interface Transaction {
    id: string;
    amount: number;
    currency: string;
    type: TransactionType;
    status: TransactionStatus;
    paymentMethod: string;
    commission: number;
    fees: number;
    taxes: number;
    createdAt: Date;
    processedAt?: Date;
  }
  ```

## Backend API Implementation

### Node.js API Structure
```
/src/api/admin/financial/
├── dashboard/
│   ├── overview.ts             # GET /api/admin/financial/dashboard/overview
│   ├── metrics.ts              # GET /api/admin/financial/dashboard/metrics
│   └── kpis.ts                 # GET /api/admin/financial/dashboard/kpis
├── revenue/
│   ├── analytics.ts            # GET /api/admin/financial/revenue/analytics
│   ├── trends.ts               # GET /api/admin/financial/revenue/trends
│   └── forecasting.ts          # GET /api/admin/financial/revenue/forecasting
├── commissions/
│   ├── index.ts                # GET/POST /api/admin/financial/commissions
│   ├── rates.ts                # GET/PUT /api/admin/financial/commissions/rates
│   ├── processing.ts           # POST /api/admin/financial/commissions/process
│   ├── disputes.ts             # GET/PUT /api/admin/financial/commissions/disputes
│   └── payments.ts             # POST /api/admin/financial/commissions/payments
├── payments/
│   ├── overview.ts             # GET /api/admin/financial/payments/overview
│   ├── gateways.ts             # GET /api/admin/financial/payments/gateways
│   ├── processing.ts           # POST /api/admin/financial/payments/process
│   ├── refunds.ts              # GET/POST /api/admin/financial/payments/refunds
│   └── reconciliation.ts       # POST /api/admin/financial/payments/reconcile
├── subscriptions/
│   ├── management.ts           # GET/PUT /api/admin/financial/subscriptions
│   ├── billing.ts              # POST /api/admin/financial/subscriptions/billing
│   ├── plans.ts                # GET/POST/PUT /api/admin/financial/subscriptions/plans
│   └── analytics.ts            # GET /api/admin/financial/subscriptions/analytics
├── compliance/
│   ├── sama.ts                 # GET/POST /api/admin/financial/compliance/sama
│   ├── zatca.ts                # GET/POST /api/admin/financial/compliance/zatca
│   ├── reports.ts              # GET/POST /api/admin/financial/compliance/reports
│   └── audits.ts               # GET /api/admin/financial/compliance/audits
├── wallets/
│   ├── management.ts           # GET /api/admin/financial/wallets
│   ├── balances.ts             # GET/PUT /api/admin/financial/wallets/balances
│   ├── transactions.ts         # GET /api/admin/financial/wallets/transactions
│   └── operations.ts           # POST /api/admin/financial/wallets/operations
└── reporting/
    ├── generate.ts             # POST /api/admin/financial/reporting/generate
    ├── schedule.ts             # POST /api/admin/financial/reporting/schedule
    └── export.ts               # GET /api/admin/financial/reporting/export/{id}
```

### API Endpoints

#### Financial Dashboard
```
GET /api/admin/financial/dashboard/overview
GET /api/admin/financial/dashboard/metrics?period={period}
GET /api/admin/financial/dashboard/kpis
```

#### Commission Management
```
GET /api/admin/financial/commissions
POST /api/admin/financial/commissions/calculate
PUT /api/admin/financial/commissions/rates
POST /api/admin/financial/commissions/process-batch
GET /api/admin/financial/commissions/disputes
```

#### Payment Processing
```
GET /api/admin/financial/payments/overview
GET /api/admin/financial/payments/gateways/status
POST /api/admin/financial/payments/refunds
POST /api/admin/financial/payments/reconcile
```

#### Compliance Reporting
```
GET /api/admin/financial/compliance/sama/status
POST /api/admin/financial/compliance/sama/generate-report
GET /api/admin/financial/compliance/zatca/status
POST /api/admin/financial/compliance/zatca/submit
```

## Database Schema

### PostgreSQL Tables

#### Financial Transactions
```sql
CREATE TABLE financial_transactions (
    id SERIAL PRIMARY KEY,
    transaction_id VARCHAR(255) UNIQUE NOT NULL,
    user_id INTEGER NOT NULL REFERENCES users(id),
    event_id INTEGER REFERENCES events(id),
    amount DECIMAL(15,2) NOT NULL,
    currency CHAR(3) DEFAULT 'SAR',
    transaction_type VARCHAR(50) NOT NULL,
    payment_method VARCHAR(50),
    gateway_reference VARCHAR(255),
    commission_amount DECIMAL(15,2) DEFAULT 0,
    commission_rate DECIMAL(5,4),
    platform_fee DECIMAL(15,2) DEFAULT 0,
    vat_amount DECIMAL(15,2) DEFAULT 0,
    status VARCHAR(20) DEFAULT 'pending',
    processed_at TIMESTAMP,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_user_id (user_id),
    INDEX idx_status (status),
    INDEX idx_transaction_type (transaction_type),
    INDEX idx_processed_at (processed_at)
);
```

#### Commission Management
```sql
CREATE TABLE commission_rates (
    id SERIAL PRIMARY KEY,
    user_tier VARCHAR(20) NOT NULL,
    event_category VARCHAR(100),
    commission_percentage DECIMAL(5,4) NOT NULL,
    minimum_amount DECIMAL(15,2) DEFAULT 0,
    maximum_amount DECIMAL(15,2),
    effective_date DATE NOT NULL,
    expiration_date DATE,
    is_active BOOLEAN DEFAULT true,
    created_by INTEGER REFERENCES admin_users(id),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_user_tier (user_tier),
    INDEX idx_event_category (event_category),
    INDEX idx_effective_date (effective_date)
);

CREATE TABLE commission_payments (
    id SERIAL PRIMARY KEY,
    user_id INTEGER NOT NULL REFERENCES users(id),
    payment_period_start DATE NOT NULL,
    payment_period_end DATE NOT NULL,
    total_commission DECIMAL(15,2) NOT NULL,
    total_transactions INTEGER DEFAULT 0,
    payment_status VARCHAR(20) DEFAULT 'pending',
    payment_method VARCHAR(50),
    payment_reference VARCHAR(255),
    processed_at TIMESTAMP,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_user_id (user_id),
    INDEX idx_payment_period (payment_period_start, payment_period_end),
    INDEX idx_payment_status (payment_status)
);
```

#### Subscription Management
```sql
CREATE TABLE subscription_plans (
    id SERIAL PRIMARY KEY,
    plan_name VARCHAR(100) NOT NULL UNIQUE,
    plan_type VARCHAR(20) NOT NULL CHECK (plan_type IN ('monthly', 'annual', 'custom')),
    price DECIMAL(15,2) NOT NULL,
    currency CHAR(3) DEFAULT 'SAR',
    features JSONB,
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE user_subscriptions (
    id SERIAL PRIMARY KEY,
    user_id INTEGER NOT NULL REFERENCES users(id),
    plan_id INTEGER NOT NULL REFERENCES subscription_plans(id),
    start_date DATE NOT NULL,
    end_date DATE NOT NULL,
    status VARCHAR(20) DEFAULT 'active' CHECK (status IN ('active', 'cancelled', 'expired', 'suspended')),
    auto_renew BOOLEAN DEFAULT true,
    payment_method VARCHAR(50),
    last_payment_date DATE,
    next_payment_date DATE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_user_id (user_id),
    INDEX idx_status (status),
    INDEX idx_end_date (end_date)
);
```

#### Wallet System
```sql
CREATE TABLE user_wallets (
    id SERIAL PRIMARY KEY,
    user_id INTEGER NOT NULL REFERENCES users(id) UNIQUE,
    balance DECIMAL(15,2) DEFAULT 0.00,
    currency CHAR(3) DEFAULT 'SAR',
    status VARCHAR(20) DEFAULT 'active' CHECK (status IN ('active', 'frozen', 'suspended')),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_user_id (user_id),
    INDEX idx_status (status)
);

CREATE TABLE wallet_transactions (
    id SERIAL PRIMARY KEY,
    wallet_id INTEGER NOT NULL REFERENCES user_wallets(id),
    transaction_type VARCHAR(20) NOT NULL CHECK (transaction_type IN ('credit', 'debit')),
    amount DECIMAL(15,2) NOT NULL,
    balance_after DECIMAL(15,2) NOT NULL,
    description TEXT,
    reference_type VARCHAR(50),
    reference_id INTEGER,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_wallet_id (wallet_id),
    INDEX idx_transaction_type (transaction_type),
    INDEX idx_created_at (created_at)
);
```

#### Compliance and Reporting
```sql
CREATE TABLE regulatory_reports (
    id SERIAL PRIMARY KEY,
    report_type VARCHAR(50) NOT NULL,
    reporting_period_start DATE NOT NULL,
    reporting_period_end DATE NOT NULL,
    report_data JSONB,
    submission_status VARCHAR(20) DEFAULT 'draft',
    submitted_at TIMESTAMP,
    submitted_by INTEGER REFERENCES admin_users(id),
    regulatory_reference VARCHAR(255),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_report_type (report_type),
    INDEX idx_reporting_period (reporting_period_start, reporting_period_end),
    INDEX idx_submission_status (submission_status)
);
```

### Database Views

#### Financial Dashboard View
```sql
CREATE VIEW vw_financial_dashboard AS
SELECT 
    DATE(created_at) as transaction_date,
    SUM(CASE WHEN status = 'completed' THEN amount ELSE 0 END) as daily_revenue,
    SUM(CASE WHEN status = 'completed' THEN commission_amount ELSE 0 END) as daily_commission,
    COUNT(CASE WHEN status = 'completed' THEN 1 END) as successful_transactions,
    COUNT(CASE WHEN status = 'failed' THEN 1 END) as failed_transactions,
    AVG(CASE WHEN status = 'completed' THEN amount END) as avg_transaction_amount
FROM financial_transactions 
WHERE created_at >= CURRENT_DATE - INTERVAL '30 days'
GROUP BY DATE(created_at)
ORDER BY transaction_date DESC;
```

## Services and Business Logic

### Financial Service
- **Path**: `/src/services/admin/financialService.ts`
- **Responsibilities**:
  - Financial metrics calculation and aggregation
  - Commission processing and payment
  - Revenue analytics and forecasting
  - Compliance reporting and submission

### Payment Processing Service
- **Path**: `/src/services/admin/paymentProcessingService.ts`
- **Functions**:
  ```typescript
  class PaymentProcessingService {
    async processPayment(paymentData: PaymentData): Promise<PaymentResult>
    async processRefund(refundRequest: RefundRequest): Promise<RefundResult>
    async reconcilePayments(date: Date): Promise<ReconciliationResult>
    async monitorGatewayHealth(): Promise<GatewayHealthStatus>
    async generatePaymentReport(criteria: ReportCriteria): Promise<PaymentReport>
  }
  ```

### Commission Service
- **Path**: `/src/services/admin/commissionService.ts`
- **Functions**:
  ```typescript
  class CommissionService {
    async calculateCommission(transaction: Transaction): Promise<CommissionCalculation>
    async processCommissionPayments(period: PaymentPeriod): Promise<ProcessingResult>
    async updateCommissionRates(rates: CommissionRate[]): Promise<UpdateResult>
    async handleCommissionDispute(disputeId: string): Promise<DisputeResolution>
  }
  ```

## External Integrations

### SAMA Integration
- **Endpoint**: `https://api.sama.gov.sa/v1/reporting/`
- **Service**: `/src/services/external/samaReportingService.ts`
- **Functions**: Regulatory reporting, compliance monitoring
- **Authentication**: OAuth 2.0 with government certificates

### ZATCA Tax Integration
- **Endpoint**: `https://gw-fatoora.zatca.gov.sa/e-invoicing/`
- **Service**: `/src/services/external/zatcaTaxService.ts`
- **Functions**: Tax calculation, invoice submission, compliance reporting
- **Authentication**: Certificate-based authentication

### Moyasar Payment Gateway
- **Endpoint**: `https://api.moyasar.com/v1/`
- **Service**: `/src/services/external/moyasarPaymentService.ts`
- **Functions**: Payment processing, refund handling, transaction monitoring
- **Authentication**: API key authentication

## Financial Data Storage

### AWS S3 Financial Documents
```
s3://fa3al-financial-prod/
├── reports/
│   ├── sama/
│   │   ├── monthly/
│   │   └── quarterly/
│   ├── zatca/
│   │   ├── invoices/
│   │   └── returns/
│   └── internal/
│       ├── commission/
│       └── revenue/
├── receipts/
│   ├── payments/
│   └── refunds/
└── audit/
    ├── transaction-logs/
    └── reconciliation-reports/
```

### Redis Financial Cache
```
financial:metrics:daily:{date} - TTL: 24 hours
financial:commission:rates - TTL: 1 hour
financial:gateway:status - TTL: 30 seconds
financial:compliance:status - TTL: 15 minutes
financial:wallet:balance:{userId} - TTL: 5 minutes
```

## Security and Compliance

### Financial Data Encryption
- **At Rest**: AES-256 encryption for all financial data
- **In Transit**: TLS 1.3 for all financial API communications
- **Key Management**: AWS KMS for encryption key management

### Audit Trail
- **Service**: `/src/services/audit/financialAuditService.ts`
- **Scope**: All financial operations, transactions, and configuration changes
- **Retention**: 10 years for regulatory compliance

### Access Control
- **Authorization**: Role-based permissions for financial operations
- **Segregation**: Separation of duties for financial controls
- **Monitoring**: Real-time monitoring of financial system access

## Performance and Monitoring

### Financial System Monitoring
- **Service**: AWS CloudWatch + Custom metrics
- **Metrics**: Transaction throughput, payment success rates, commission processing time
- **Alerts**: Real-time alerts for financial system anomalies

### Performance Optimization
- **Database**: Read replicas for financial reporting queries
- **Caching**: Redis for frequently accessed financial data
- **CDN**: CloudFront for financial report distribution