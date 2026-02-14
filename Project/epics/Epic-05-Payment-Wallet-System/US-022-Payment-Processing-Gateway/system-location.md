# US-022: Payment Processing Gateway - System Location

## Technical Implementation Details

### Frontend Implementation
- **Framework**: Next.js 14 with React 18 and TypeScript
- **Location**: `/src/pages/payments` and `/src/components/payments/`
- **Core Components**: `/src/components/payments/`
  - `PaymentForm.tsx` - Universal payment form component
  - `GatewaySelector.tsx` - Payment gateway selection logic
  - `CardInput.tsx` - Secure card input with validation
  - `ThreeDSecure.tsx` - 3D Secure authentication handler
  - `PaymentStatus.tsx` - Real-time payment status display
  - `PaymentMethods.tsx` - Saved payment methods management
  - `FraudDetection.tsx` - Fraud detection indicators
  - `PaymentAnalytics.tsx` - Payment analytics dashboard
  - `ReconciliationDashboard.tsx` - Payment reconciliation interface
  - `GatewayAdmin.tsx` - Gateway administration interface

### Backend Services
- **Payment Orchestrator**: `/src/services/paymentOrchestrator.js`
- **Gateway Manager**: `/src/services/gatewayManager.js`
- **Fraud Engine**: `/src/services/fraudDetectionService.js`
- **Webhook Handler**: `/src/services/webhookService.js`
- **Reconciliation Service**: `/src/services/reconciliationService.js`
- **Tokenization Service**: `/src/services/tokenizationService.js`
- **Risk Assessment**: `/src/services/riskAssessmentService.js`

### Database Schema
```sql
-- Payment gateways configuration
CREATE TABLE payment_gateways (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(50) NOT NULL UNIQUE,
    provider VARCHAR(30) NOT NULL, -- moyasar, stripe, sadad
    display_name VARCHAR(100) NOT NULL,
    is_active BOOLEAN DEFAULT true,
    is_test_mode BOOLEAN DEFAULT false,
    
    -- Configuration
    api_endpoint VARCHAR(255) NOT NULL,
    api_key_encrypted TEXT NOT NULL,
    secret_key_encrypted TEXT NOT NULL,
    webhook_secret_encrypted TEXT,
    
    -- Capabilities
    supported_currencies JSONB DEFAULT '["SAR"]',
    supported_payment_methods JSONB NOT NULL,
    supports_3ds BOOLEAN DEFAULT true,
    supports_refunds BOOLEAN DEFAULT true,
    supports_subscriptions BOOLEAN DEFAULT false,
    
    -- Routing configuration
    priority INTEGER DEFAULT 1,
    max_amount DECIMAL(15,2),
    min_amount DECIMAL(15,2) DEFAULT 1.00,
    
    -- Performance metrics
    current_success_rate DECIMAL(5,2),
    average_response_time INTEGER, -- milliseconds
    last_health_check TIMESTAMP,
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Payment transactions
CREATE TABLE payment_transactions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    transaction_ref VARCHAR(50) UNIQUE NOT NULL,
    
    -- Basic transaction info
    user_id UUID NOT NULL REFERENCES users(id),
    amount DECIMAL(15,2) NOT NULL,
    currency VARCHAR(3) DEFAULT 'SAR',
    description TEXT,
    
    -- Payment method
    payment_method_type VARCHAR(30) NOT NULL, -- card, bank_transfer, wallet
    payment_method_id UUID REFERENCES payment_methods(id),
    
    -- Gateway routing
    gateway_id UUID NOT NULL REFERENCES payment_gateways(id),
    backup_gateway_id UUID REFERENCES payment_gateways(id),
    
    -- External references
    gateway_transaction_id VARCHAR(100),
    gateway_payment_intent_id VARCHAR(100),
    merchant_reference VARCHAR(100),
    
    -- Status and processing
    status VARCHAR(20) DEFAULT 'pending', -- pending, processing, succeeded, failed, cancelled
    failure_reason VARCHAR(100),
    gateway_response JSONB,
    
    -- 3D Secure
    requires_3ds BOOLEAN DEFAULT false,
    three_ds_status VARCHAR(20), -- authenticated, failed, not_required
    three_ds_version VARCHAR(5),
    
    -- Fraud detection
    fraud_score INTEGER DEFAULT 0, -- 0-100
    risk_level VARCHAR(10) DEFAULT 'low', -- low, medium, high
    fraud_checks JSONB,
    
    -- Financial details
    gateway_fee DECIMAL(10,4) DEFAULT 0.0000,
    platform_fee DECIMAL(10,4) DEFAULT 0.0000,
    net_amount DECIMAL(15,2),
    
    -- Timing
    initiated_at TIMESTAMP DEFAULT NOW(),
    processed_at TIMESTAMP,
    settled_at TIMESTAMP,
    
    -- Security and audit
    ip_address INET,
    user_agent TEXT,
    device_fingerprint VARCHAR(255),
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Payment methods (tokenized)
CREATE TABLE payment_methods (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id),
    
    -- Method details
    type VARCHAR(20) NOT NULL, -- card, bank_account
    gateway_id UUID NOT NULL REFERENCES payment_gateways(id),
    gateway_token VARCHAR(255) NOT NULL,
    
    -- Card details (non-sensitive)
    card_brand VARCHAR(20), -- visa, mastercard, mada, amex
    card_last_four VARCHAR(4),
    card_exp_month INTEGER,
    card_exp_year INTEGER,
    card_fingerprint VARCHAR(100),
    
    -- Bank account details
    bank_name VARCHAR(100),
    account_type VARCHAR(20), -- checking, savings
    account_last_four VARCHAR(4),
    
    -- Status and preferences
    is_verified BOOLEAN DEFAULT false,
    is_default BOOLEAN DEFAULT false,
    is_active BOOLEAN DEFAULT true,
    
    -- Security
    verification_checks JSONB,
    last_used TIMESTAMP,
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Gateway routing rules
CREATE TABLE gateway_routing_rules (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(100) NOT NULL,
    priority INTEGER NOT NULL,
    is_active BOOLEAN DEFAULT true,
    
    -- Conditions
    conditions JSONB NOT NULL, -- amount_range, card_type, country, etc.
    
    -- Actions
    primary_gateway_id UUID NOT NULL REFERENCES payment_gateways(id),
    fallback_gateway_id UUID REFERENCES payment_gateways(id),
    
    -- Statistics
    usage_count INTEGER DEFAULT 0,
    success_count INTEGER DEFAULT 0,
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Webhook events
CREATE TABLE webhook_events (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    gateway_id UUID NOT NULL REFERENCES payment_gateways(id),
    
    -- Event details
    event_type VARCHAR(50) NOT NULL,
    event_id VARCHAR(100) NOT NULL,
    webhook_payload JSONB NOT NULL,
    
    -- Processing
    status VARCHAR(20) DEFAULT 'pending', -- pending, processed, failed
    processed_at TIMESTAMP,
    error_message TEXT,
    retry_count INTEGER DEFAULT 0,
    
    -- Security
    signature_verified BOOLEAN DEFAULT false,
    source_ip INET,
    
    created_at TIMESTAMP DEFAULT NOW()
);

-- Payment analytics
CREATE TABLE payment_analytics (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    date DATE NOT NULL,
    gateway_id UUID NOT NULL REFERENCES payment_gateways(id),
    
    -- Volume metrics
    transaction_count INTEGER DEFAULT 0,
    total_amount DECIMAL(15,2) DEFAULT 0.00,
    successful_count INTEGER DEFAULT 0,
    failed_count INTEGER DEFAULT 0,
    
    -- Performance metrics
    success_rate DECIMAL(5,2),
    average_response_time INTEGER,
    average_amount DECIMAL(15,2),
    
    -- Financial metrics
    total_fees DECIMAL(15,2) DEFAULT 0.00,
    revenue DECIMAL(15,2) DEFAULT 0.00,
    
    created_at TIMESTAMP DEFAULT NOW(),
    UNIQUE(date, gateway_id)
);

-- Fraud detection rules
CREATE TABLE fraud_detection_rules (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(100) NOT NULL,
    rule_type VARCHAR(30) NOT NULL, -- velocity, amount, geographic, device
    is_active BOOLEAN DEFAULT true,
    
    -- Rule configuration
    conditions JSONB NOT NULL,
    action VARCHAR(20) NOT NULL, -- block, review, score
    score_impact INTEGER DEFAULT 0, -- impact on fraud score
    
    -- Performance tracking
    triggered_count INTEGER DEFAULT 0,
    false_positive_count INTEGER DEFAULT 0,
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);
```

### Payment Orchestrator Service
```javascript
// Central payment orchestration service
class PaymentOrchestrator {
  constructor() {
    this.gatewayManager = new GatewayManager();
    this.fraudEngine = new FraudDetectionService();
    this.tokenizer = new TokenizationService();
    this.riskAssessment = new RiskAssessmentService();
  }
  
  async processPayment(paymentRequest) {
    const transaction = await this.createTransaction(paymentRequest);
    
    try {
      // Risk assessment and fraud detection
      const riskScore = await this.riskAssessment.assessRisk(paymentRequest);
      await this.fraudEngine.checkFraud(paymentRequest, riskScore);
      
      // Select optimal gateway
      const gateway = await this.gatewayManager.selectGateway(paymentRequest);
      
      // Tokenize payment method if needed
      const paymentMethod = await this.tokenizer.tokenizePaymentMethod(
        paymentRequest.paymentMethod, 
        gateway
      );
      
      // Process payment through selected gateway
      const result = await this.executePayment(
        transaction, 
        gateway, 
        paymentMethod
      );
      
      // Handle 3D Secure if required
      if (result.requires_3ds) {
        return await this.handle3DSecure(transaction, result);
      }
      
      // Update transaction status
      await this.updateTransactionStatus(transaction.id, result);
      
      // Send notifications
      await this.sendPaymentNotifications(transaction, result);
      
      return result;
      
    } catch (error) {
      await this.handlePaymentError(transaction, error);
      throw error;
    }
  }
  
  async executePayment(transaction, gateway, paymentMethod) {
    const gatewayClient = this.gatewayManager.getGatewayClient(gateway.id);
    
    const paymentData = {
      amount: transaction.amount,
      currency: transaction.currency,
      payment_method: paymentMethod.gateway_token,
      description: transaction.description,
      metadata: {
        transaction_id: transaction.id,
        user_id: transaction.user_id
      }
    };
    
    const result = await gatewayClient.createPayment(paymentData);
    
    return {
      gateway_transaction_id: result.id,
      status: this.mapGatewayStatus(result.status),
      requires_3ds: result.requires_action,
      gateway_response: result,
      processing_fee: result.fee || 0
    };
  }
}
```

### Gateway Manager Implementation
```javascript
// Gateway management and routing service
class GatewayManager {
  constructor() {
    this.gateways = new Map();
    this.routingEngine = new RoutingEngine();
    this.healthMonitor = new HealthMonitor();
  }
  
  async selectGateway(paymentRequest) {
    // Get available gateways
    const availableGateways = await this.getAvailableGateways();
    
    // Apply routing rules
    const routedGateways = await this.routingEngine.applyRules(
      paymentRequest, 
      availableGateways
    );
    
    // Select best gateway based on criteria
    const selectedGateway = await this.selectOptimalGateway(
      routedGateways, 
      paymentRequest
    );
    
    if (!selectedGateway) {
      throw new Error('No available payment gateway');
    }
    
    return selectedGateway;
  }
  
  async selectOptimalGateway(gateways, paymentRequest) {
    // Score gateways based on multiple factors
    const scoredGateways = gateways.map(gateway => ({
      gateway,
      score: this.calculateGatewayScore(gateway, paymentRequest)
    }));
    
    // Sort by score and return best option
    scoredGateways.sort((a, b) => b.score - a.score);
    
    return scoredGateways[0]?.gateway;
  }
  
  calculateGatewayScore(gateway, paymentRequest) {
    let score = 0;
    
    // Success rate (40% weight)
    score += (gateway.current_success_rate || 95) * 0.4;
    
    // Response time (30% weight) - lower is better
    const responseTimeScore = Math.max(0, 100 - (gateway.average_response_time || 1000) / 10);
    score += responseTimeScore * 0.3;
    
    // Cost efficiency (20% weight)
    const feeScore = this.calculateFeeScore(gateway, paymentRequest.amount);
    score += feeScore * 0.2;
    
    // Feature compatibility (10% weight)
    const featureScore = this.calculateFeatureScore(gateway, paymentRequest);
    score += featureScore * 0.1;
    
    return score;
  }
  
  getGatewayClient(gatewayId) {
    if (this.gateways.has(gatewayId)) {
      return this.gateways.get(gatewayId);
    }
    
    const gateway = this.loadGateway(gatewayId);
    const client = this.createGatewayClient(gateway);
    
    this.gateways.set(gatewayId, client);
    return client;
  }
  
  createGatewayClient(gateway) {
    switch (gateway.provider) {
      case 'moyasar':
        return new MoyasarClient(gateway);
      case 'stripe':
        return new StripeClient(gateway);
      case 'sadad':
        return new SadadClient(gateway);
      default:
        throw new Error(`Unsupported gateway provider: ${gateway.provider}`);
    }
  }
}
```

### Fraud Detection Service
```javascript
// Advanced fraud detection service
class FraudDetectionService {
  constructor() {
    this.rules = new Map();
    this.mlModel = new FraudMLModel();
    this.loadFraudRules();
  }
  
  async checkFraud(paymentRequest, riskScore) {
    const fraudChecks = [];
    
    // Run rule-based checks
    for (const rule of this.rules.values()) {
      if (rule.is_active) {
        const result = await this.evaluateRule(rule, paymentRequest);
        fraudChecks.push(result);
        
        if (result.triggered && rule.action === 'block') {
          throw new FraudError('Transaction blocked by fraud rules', result);
        }
      }
    }
    
    // Run ML-based detection
    const mlScore = await this.mlModel.predictFraud(paymentRequest);
    fraudChecks.push({
      rule_name: 'ml_model',
      score: mlScore,
      triggered: mlScore > 70
    });
    
    // Calculate final fraud score
    const finalScore = this.calculateFraudScore(fraudChecks, riskScore);
    
    return {
      fraud_score: finalScore,
      risk_level: this.getRiskLevel(finalScore),
      checks: fraudChecks
    };
  }
  
  async evaluateRule(rule, paymentRequest) {
    const conditions = rule.conditions;
    
    switch (rule.rule_type) {
      case 'velocity':
        return await this.checkVelocity(conditions, paymentRequest);
      case 'amount':
        return this.checkAmount(conditions, paymentRequest);
      case 'geographic':
        return await this.checkGeographic(conditions, paymentRequest);
      case 'device':
        return await this.checkDevice(conditions, paymentRequest);
      default:
        return { triggered: false, score: 0 };
    }
  }
  
  async checkVelocity(conditions, paymentRequest) {
    const timeWindow = conditions.time_window || 3600; // 1 hour
    const maxTransactions = conditions.max_transactions || 10;
    const maxAmount = conditions.max_amount || 10000;
    
    const recentTransactions = await this.getRecentTransactions(
      paymentRequest.user_id,
      timeWindow
    );
    
    const transactionCount = recentTransactions.length;
    const totalAmount = recentTransactions.reduce((sum, tx) => sum + tx.amount, 0);
    
    const triggered = transactionCount >= maxTransactions || totalAmount >= maxAmount;
    
    return {
      rule_name: 'velocity_check',
      triggered,
      score: triggered ? 30 : 0,
      details: {
        transaction_count: transactionCount,
        total_amount: totalAmount,
        time_window: timeWindow
      }
    };
  }
}
```

### API Endpoints
```
# Payment Processing
POST   /api/v1/payments/process
POST   /api/v1/payments/confirm-3ds
GET    /api/v1/payments/:paymentId/status
POST   /api/v1/payments/:paymentId/refund

# Payment Methods
GET    /api/v1/payment-methods
POST   /api/v1/payment-methods
PUT    /api/v1/payment-methods/:methodId
DELETE /api/v1/payment-methods/:methodId

# Gateway Management (Admin)
GET    /api/v1/admin/gateways
POST   /api/v1/admin/gateways
PUT    /api/v1/admin/gateways/:gatewayId
POST   /api/v1/admin/gateways/:gatewayId/test

# Webhooks
POST   /api/v1/webhooks/moyasar
POST   /api/v1/webhooks/stripe
POST   /api/v1/webhooks/sadad

# Analytics and Reporting
GET    /api/v1/admin/payments/analytics
GET    /api/v1/admin/payments/reconciliation
POST   /api/v1/admin/payments/reports/generate
```

### Gateway Client Implementations
```typescript
// Moyasar gateway client
class MoyasarClient implements GatewayClient {
  private apiKey: string;
  private baseUrl: string;
  
  constructor(gateway: PaymentGateway) {
    this.apiKey = decrypt(gateway.api_key_encrypted);
    this.baseUrl = gateway.api_endpoint;
  }
  
  async createPayment(paymentData: PaymentRequest): Promise<PaymentResult> {
    const response = await axios.post(`${this.baseUrl}/payments`, {
      amount: Math.round(paymentData.amount * 100), // Convert to halalas
      currency: paymentData.currency,
      description: paymentData.description,
      source: {
        type: 'creditcard',
        ...paymentData.payment_method
      },
      callback_url: `${process.env.API_URL}/webhooks/moyasar`,
      metadata: paymentData.metadata
    }, {
      headers: {
        'Authorization': `Basic ${Buffer.from(this.apiKey + ':').toString('base64')}`,
        'Content-Type': 'application/json'
      }
    });
    
    return this.mapMoyasarResponse(response.data);
  }
  
  async refundPayment(paymentId: string, amount?: number): Promise<RefundResult> {
    const response = await axios.post(`${this.baseUrl}/payments/${paymentId}/refund`, {
      amount: amount ? Math.round(amount * 100) : undefined
    }, {
      headers: {
        'Authorization': `Basic ${Buffer.from(this.apiKey + ':').toString('base64')}`
      }
    });
    
    return this.mapMoyasarRefundResponse(response.data);
  }
}

// Stripe gateway client
class StripeClient implements GatewayClient {
  private stripe: Stripe;
  
  constructor(gateway: PaymentGateway) {
    const apiKey = decrypt(gateway.api_key_encrypted);
    this.stripe = new Stripe(apiKey, {
      apiVersion: '2023-10-16'
    });
  }
  
  async createPayment(paymentData: PaymentRequest): Promise<PaymentResult> {
    const paymentIntent = await this.stripe.paymentIntents.create({
      amount: Math.round(paymentData.amount * 100),
      currency: paymentData.currency.toLowerCase(),
      payment_method: paymentData.payment_method.id,
      confirmation_method: 'manual',
      confirm: true,
      description: paymentData.description,
      metadata: paymentData.metadata,
      return_url: `${process.env.FRONTEND_URL}/payments/return`
    });
    
    return this.mapStripeResponse(paymentIntent);
  }
  
  async refundPayment(paymentId: string, amount?: number): Promise<RefundResult> {
    const refund = await this.stripe.refunds.create({
      payment_intent: paymentId,
      amount: amount ? Math.round(amount * 100) : undefined
    });
    
    return this.mapStripeRefundResponse(refund);
  }
}
```

### Performance and Monitoring
- **Real-time Monitoring**: 24/7 monitoring of all payment gateways
- **Health Checks**: Automated health checks every 30 seconds
- **Performance Metrics**: Track success rates, response times, and error rates
- **Alerting System**: Real-time alerts for gateway failures or performance issues
- **Load Balancing**: Intelligent load balancing across multiple gateway instances
- **Caching Strategy**: Strategic caching for gateway configurations and routing rules