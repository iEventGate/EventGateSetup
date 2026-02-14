# US-024: Refund Credit System - System Location

## Technical Implementation Details

### Frontend Implementation
- **Framework**: Next.js 14 with React 18 and TypeScript
- **Location**: `/src/pages/refunds` and `/src/components/refunds/`
- **Core Components**: `/src/components/refunds/`
  - `RefundRequestForm.tsx` - Refund request submission interface
  - `RefundStatusTracker.tsx` - Real-time refund status tracking
  - `CreditBalanceDashboard.tsx` - User credit balance management
  - `RefundAdminPanel.tsx` - Admin refund management interface
  - `DisputeManagement.tsx` - Payment dispute handling
  - `RefundAnalytics.tsx` - Refund analytics and reporting
  - `AutoRefundConfig.tsx` - Automated refund configuration
  - `FraudDetectionPanel.tsx` - Refund fraud prevention interface
  - `ReconciliationDashboard.tsx` - Financial reconciliation tools
  - `CustomerRefundSupport.tsx` - Customer service refund tools

### Backend Services
- **Refund Service**: `/src/services/refundService.js`
- **Credit Management**: `/src/services/creditManagementService.js`
- **Dispute Service**: `/src/services/disputeService.js`
- **Fraud Detection**: `/src/services/refundFraudService.js`
- **Reconciliation Service**: `/src/services/refundReconciliationService.js`
- **Notification Service**: `/src/services/refundNotificationService.js`
- **Analytics Service**: `/src/services/refundAnalyticsService.js`

### Database Schema
```sql
-- Refund transactions
CREATE TABLE refunds (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    refund_reference VARCHAR(50) UNIQUE NOT NULL,
    
    -- Original transaction reference
    original_transaction_id UUID NOT NULL,
    original_payment_id VARCHAR(100) NOT NULL,
    
    -- User and amount details
    user_id UUID NOT NULL REFERENCES users(id),
    refund_amount DECIMAL(15,2) NOT NULL,
    original_amount DECIMAL(15,2) NOT NULL,
    currency VARCHAR(3) DEFAULT 'SAR',
    
    -- Refund details
    refund_type VARCHAR(30) NOT NULL, -- automatic, manual, dispute, chargeback
    refund_reason VARCHAR(100) NOT NULL,
    refund_method VARCHAR(30) NOT NULL, -- original_method, bank_account, platform_credit
    
    -- Status and processing
    status VARCHAR(20) DEFAULT 'pending', -- pending, processing, completed, failed, cancelled
    processing_stage VARCHAR(30), -- initiated, gateway_submitted, completed
    
    -- Payment gateway details
    gateway_id UUID REFERENCES payment_gateways(id),
    gateway_refund_id VARCHAR(100),
    gateway_response JSONB,
    
    -- Fees and calculations
    processing_fee DECIMAL(10,4) DEFAULT 0.0000,
    net_refund_amount DECIMAL(15,2) NOT NULL,
    
    -- Approval workflow
    requires_approval BOOLEAN DEFAULT false,
    approved_by UUID REFERENCES users(id),
    approved_at TIMESTAMP,
    approval_notes TEXT,
    
    -- Documentation
    reason_details TEXT,
    supporting_documents JSONB,
    admin_notes TEXT,
    
    -- Timing
    requested_at TIMESTAMP DEFAULT NOW(),
    processed_at TIMESTAMP,
    completed_at TIMESTAMP,
    estimated_completion TIMESTAMP,
    
    -- Audit and tracking
    initiated_by UUID REFERENCES users(id),
    ip_address INET,
    user_agent TEXT,
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- User credit balances
CREATE TABLE user_credits (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id),
    
    -- Credit details
    credit_amount DECIMAL(15,2) NOT NULL,
    currency VARCHAR(3) DEFAULT 'SAR',
    credit_source VARCHAR(30) NOT NULL, -- refund, promotion, adjustment
    source_reference VARCHAR(100),
    
    -- Status and expiry
    status VARCHAR(20) DEFAULT 'active', -- active, used, expired, transferred
    expires_at TIMESTAMP,
    
    -- Usage tracking
    used_amount DECIMAL(15,2) DEFAULT 0.00,
    remaining_amount DECIMAL(15,2) GENERATED ALWAYS AS (credit_amount - used_amount) STORED,
    
    -- Transaction references
    original_transaction_id UUID,
    refund_id UUID REFERENCES refunds(id),
    
    -- Metadata
    description TEXT,
    metadata JSONB,
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Credit usage tracking
CREATE TABLE credit_usage (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    credit_id UUID NOT NULL REFERENCES user_credits(id),
    user_id UUID NOT NULL REFERENCES users(id),
    
    -- Usage details
    usage_amount DECIMAL(15,2) NOT NULL,
    currency VARCHAR(3) DEFAULT 'SAR',
    
    -- Applied transaction
    transaction_id UUID,
    payment_id VARCHAR(100),
    
    -- Usage context
    usage_type VARCHAR(30) NOT NULL, -- payment_applied, withdrawal, transfer
    usage_description TEXT,
    
    -- Timing
    used_at TIMESTAMP DEFAULT NOW(),
    
    created_at TIMESTAMP DEFAULT NOW()
);

-- Payment disputes and chargebacks
CREATE TABLE payment_disputes (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    dispute_reference VARCHAR(50) UNIQUE NOT NULL,
    
    -- Original transaction
    transaction_id UUID NOT NULL,
    payment_id VARCHAR(100) NOT NULL,
    user_id UUID NOT NULL REFERENCES users(id),
    
    -- Dispute details
    dispute_type VARCHAR(30) NOT NULL, -- chargeback, inquiry, retrieval_request
    dispute_amount DECIMAL(15,2) NOT NULL,
    currency VARCHAR(3) DEFAULT 'SAR',
    dispute_reason VARCHAR(100) NOT NULL,
    
    -- Status and timeline
    status VARCHAR(30) DEFAULT 'received', -- received, under_review, responded, won, lost
    received_at TIMESTAMP NOT NULL,
    response_deadline TIMESTAMP,
    resolved_at TIMESTAMP,
    
    -- Gateway information
    gateway_id UUID REFERENCES payment_gateways(id),
    gateway_dispute_id VARCHAR(100),
    gateway_case_id VARCHAR(100),
    
    -- Evidence and response
    evidence_documents JSONB,
    response_submitted_at TIMESTAMP,
    response_details JSONB,
    
    -- Financial impact
    liability_shift BOOLEAN DEFAULT false,
    chargeback_fee DECIMAL(10,2) DEFAULT 0.00,
    recovery_amount DECIMAL(15,2) DEFAULT 0.00,
    
    -- Resolution
    resolution VARCHAR(30), -- won, lost, accepted
    resolution_reason TEXT,
    final_amount DECIMAL(15,2),
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Refund fraud detection
CREATE TABLE refund_fraud_checks (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    refund_id UUID NOT NULL REFERENCES refunds(id),
    user_id UUID NOT NULL REFERENCES users(id),
    
    -- Risk assessment
    fraud_score INTEGER DEFAULT 0, -- 0-100
    risk_level VARCHAR(10) DEFAULT 'low', -- low, medium, high
    
    -- Check results
    velocity_check JSONB,
    pattern_analysis JSONB,
    behavioral_analysis JSONB,
    geographic_check JSONB,
    device_fingerprint_check JSONB,
    
    -- ML model results
    ml_model_score DECIMAL(5,3),
    ml_model_version VARCHAR(10),
    
    -- Decision
    recommendation VARCHAR(20), -- approve, review, deny
    manual_review_required BOOLEAN DEFAULT false,
    
    -- Review details
    reviewed_by UUID REFERENCES users(id),
    reviewed_at TIMESTAMP,
    review_decision VARCHAR(20),
    review_notes TEXT,
    
    created_at TIMESTAMP DEFAULT NOW()
);

-- Refund reconciliation
CREATE TABLE refund_reconciliation (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    reconciliation_date DATE NOT NULL,
    gateway_id UUID NOT NULL REFERENCES payment_gateways(id),
    
    -- Reconciliation summary
    total_refunds_count INTEGER NOT NULL,
    total_refunds_amount DECIMAL(15,2) NOT NULL,
    gateway_reported_count INTEGER,
    gateway_reported_amount DECIMAL(15,2),
    
    -- Variances
    count_variance INTEGER DEFAULT 0,
    amount_variance DECIMAL(15,2) DEFAULT 0.00,
    
    -- Status
    status VARCHAR(20) DEFAULT 'pending', -- pending, matched, variance, resolved
    variance_explanation TEXT,
    
    -- Processing
    processed_by UUID REFERENCES users(id),
    processed_at TIMESTAMP,
    
    created_at TIMESTAMP DEFAULT NOW()
);

-- Refund analytics
CREATE TABLE refund_analytics (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    date DATE NOT NULL,
    
    -- Volume metrics
    total_refunds INTEGER DEFAULT 0,
    total_refund_amount DECIMAL(15,2) DEFAULT 0.00,
    automatic_refunds INTEGER DEFAULT 0,
    manual_refunds INTEGER DEFAULT 0,
    
    -- Performance metrics
    average_processing_time INTEGER, -- in hours
    success_rate DECIMAL(5,2),
    same_day_processing_rate DECIMAL(5,2),
    
    -- Reason breakdown
    event_cancellation_refunds INTEGER DEFAULT 0,
    customer_request_refunds INTEGER DEFAULT 0,
    fraud_related_refunds INTEGER DEFAULT 0,
    system_error_refunds INTEGER DEFAULT 0,
    
    -- Financial metrics
    processing_fees_collected DECIMAL(15,2) DEFAULT 0.00,
    credits_issued DECIMAL(15,2) DEFAULT 0.00,
    credits_redeemed DECIMAL(15,2) DEFAULT 0.00,
    
    created_at TIMESTAMP DEFAULT NOW(),
    UNIQUE(date)
);
```

### Refund Service Implementation
```javascript
// Core refund processing service
class RefundService {
  constructor() {
    this.gatewayManager = new GatewayManager();
    this.fraudService = new RefundFraudService();
    this.creditService = new CreditManagementService();
    this.notificationService = new RefundNotificationService();
  }
  
  async processRefund(refundRequest) {
    // Validate refund request
    await this.validateRefundRequest(refundRequest);
    
    // Create refund record
    const refund = await this.createRefundRecord(refundRequest);
    
    try {
      // Fraud detection
      const fraudCheck = await this.fraudService.checkRefundFraud(refund);
      
      if (fraudCheck.risk_level === 'high') {
        await this.flagForManualReview(refund, fraudCheck);
        return { status: 'under_review', refund };
      }
      
      // Check if approval required
      if (await this.requiresApproval(refund)) {
        await this.routeForApproval(refund);
        return { status: 'pending_approval', refund };
      }
      
      // Process refund
      const result = await this.executeRefund(refund);
      
      // Update status
      await this.updateRefundStatus(refund.id, result);
      
      // Send notifications
      await this.notificationService.sendRefundNotification(refund, 'processed');
      
      return { status: 'processed', refund: result };
      
    } catch (error) {
      await this.handleRefundError(refund, error);
      throw error;
    }
  }
  
  async executeRefund(refund) {
    const refundMethod = refund.refund_method;
    
    switch (refundMethod) {
      case 'original_method':
        return await this.processGatewayRefund(refund);
      case 'bank_account':
        return await this.processBankRefund(refund);
      case 'platform_credit':
        return await this.processCreditRefund(refund);
      default:
        throw new Error(`Unsupported refund method: ${refundMethod}`);
    }
  }
  
  async processGatewayRefund(refund) {
    const gateway = await this.gatewayManager.getGateway(refund.gateway_id);
    const gatewayClient = this.gatewayManager.getGatewayClient(gateway.id);
    
    const refundResult = await gatewayClient.processRefund({
      original_payment_id: refund.original_payment_id,
      amount: refund.net_refund_amount,
      currency: refund.currency,
      reason: refund.refund_reason,
      metadata: {
        refund_id: refund.id,
        refund_reference: refund.refund_reference
      }
    });
    
    await db.refunds
      .where('id', refund.id)
      .update({
        gateway_refund_id: refundResult.refund_id,
        gateway_response: refundResult,
        status: 'processing',
        processed_at: new Date()
      });
    
    return {
      ...refund,
      gateway_refund_id: refundResult.refund_id,
      status: 'processing'
    };
  }
  
  async processCreditRefund(refund) {
    // Issue platform credit
    const credit = await this.creditService.issueCredit({
      user_id: refund.user_id,
      amount: refund.net_refund_amount,
      currency: refund.currency,
      source: 'refund',
      source_reference: refund.refund_reference,
      description: `Refund credit for ${refund.refund_reason}`,
      refund_id: refund.id
    });
    
    await db.refunds
      .where('id', refund.id)
      .update({
        status: 'completed',
        processed_at: new Date(),
        completed_at: new Date()
      });
    
    return {
      ...refund,
      status: 'completed',
      credit_issued: credit
    };
  }
}
```

### Credit Management Service
```javascript
// Credit balance management service
class CreditManagementService {
  constructor() {
    this.notificationService = new RefundNotificationService();
  }
  
  async issueCredit(creditData) {
    // Calculate expiry date (12 months from now)
    const expiryDate = new Date();
    expiryDate.setFullYear(expiryDate.getFullYear() + 1);
    
    const credit = await db.user_credits.create({
      user_id: creditData.user_id,
      credit_amount: creditData.amount,
      currency: creditData.currency,
      credit_source: creditData.source,
      source_reference: creditData.source_reference,
      description: creditData.description,
      refund_id: creditData.refund_id,
      expires_at: expiryDate
    });
    
    // Send credit notification
    await this.notificationService.sendCreditNotification(credit);
    
    return credit;
  }
  
  async applyCredit(userId, paymentAmount, transactionId) {
    // Get available credits for user
    const availableCredits = await db.user_credits
      .where('user_id', userId)
      .where('status', 'active')
      .where('remaining_amount', '>', 0)
      .where('expires_at', '>', new Date())
      .orderBy('expires_at', 'asc'); // Use credits with earliest expiry first
    
    let remainingPayment = paymentAmount;
    const appliedCredits = [];
    
    for (const credit of availableCredits) {
      if (remainingPayment <= 0) break;
      
      const applicableAmount = Math.min(
        credit.remaining_amount,
        remainingPayment
      );
      
      if (applicableAmount > 0) {
        // Record credit usage
        await db.credit_usage.create({
          credit_id: credit.id,
          user_id: userId,
          usage_amount: applicableAmount,
          transaction_id: transactionId,
          usage_type: 'payment_applied',
          usage_description: `Applied to transaction ${transactionId}`
        });
        
        // Update credit balance
        await db.user_credits
          .where('id', credit.id)
          .increment('used_amount', applicableAmount);
        
        // Mark as used if fully consumed
        if (credit.remaining_amount === applicableAmount) {
          await db.user_credits
            .where('id', credit.id)
            .update('status', 'used');
        }
        
        appliedCredits.push({
          credit_id: credit.id,
          amount_applied: applicableAmount
        });
        
        remainingPayment -= applicableAmount;
      }
    }
    
    return {
      total_credit_applied: paymentAmount - remainingPayment,
      remaining_payment_amount: remainingPayment,
      applied_credits: appliedCredits
    };
  }
  
  async getUserCreditBalance(userId) {
    const result = await db.user_credits
      .select(
        db.raw('SUM(remaining_amount) as total_balance'),
        db.raw('COUNT(*) as active_credits'),
        db.raw('MIN(expires_at) as next_expiry')
      )
      .where('user_id', userId)
      .where('status', 'active')
      .where('remaining_amount', '>', 0)
      .where('expires_at', '>', new Date())
      .first();
    
    return {
      total_balance: result.total_balance || 0,
      active_credits: result.active_credits || 0,
      next_expiry: result.next_expiry
    };
  }
}
```

### API Endpoints
```
# Refund Management
POST   /api/v1/refunds/request
GET    /api/v1/refunds/:refundId/status
GET    /api/v1/refunds/user/:userId
POST   /api/v1/refunds/:refundId/approve
POST   /api/v1/refunds/:refundId/reject

# Credit Management
GET    /api/v1/credits/balance
GET    /api/v1/credits/history
POST   /api/v1/credits/withdraw
POST   /api/v1/credits/transfer

# Admin Refund Management
GET    /api/v1/admin/refunds
POST   /api/v1/admin/refunds/bulk-approve
GET    /api/v1/admin/refunds/analytics
POST   /api/v1/admin/refunds/reconcile

# Dispute Management
GET    /api/v1/disputes
POST   /api/v1/disputes/:disputeId/respond
POST   /api/v1/disputes/:disputeId/evidence
GET    /api/v1/disputes/:disputeId/status

# Webhooks
POST   /api/v1/webhooks/refund-status
POST   /api/v1/webhooks/dispute-update
POST   /api/v1/webhooks/chargeback
```

### Performance and Monitoring
- **Real-time Processing**: Immediate refund status updates
- **Queue Management**: Redis-based refund processing queues
- **Fraud Detection**: Real-time ML-based fraud scoring
- **Reconciliation**: Automated daily reconciliation with payment gateways
- **Analytics**: Real-time refund analytics and reporting
- **Monitoring**: Comprehensive monitoring of refund system health and performance