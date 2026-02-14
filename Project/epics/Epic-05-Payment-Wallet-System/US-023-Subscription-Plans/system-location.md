# US-023: Subscription Plans - System Location

## Technical Implementation Details

### Frontend Implementation
- **Framework**: Next.js 14 with React 18 and TypeScript
- **Location**: `/src/pages/subscription` and `/src/components/subscription/`
- **Core Components**: `/src/components/subscription/`
  - `SubscriptionPlans.tsx` - Plan selection and comparison interface
  - `PlanComparison.tsx` - Detailed feature comparison matrix
  - `SubscriptionCheckout.tsx` - Plan selection and payment flow
  - `SubscriptionDashboard.tsx` - Current subscription management
  - `UsageMonitoring.tsx` - Real-time usage tracking dashboard
  - `BillingHistory.tsx` - Invoice and payment history
  - `TeamManagement.tsx` - Team subscription management
  - `PlanUpgrade.tsx` - Plan upgrade/downgrade interface
  - `TrialManagement.tsx` - Trial period management
  - `SubscriptionAnalytics.tsx` - Subscription analytics and insights

### Backend Services
- **Subscription Service**: `/src/services/subscriptionService.js`
- **Billing Service**: `/src/services/billingService.js`
- **Usage Tracking Service**: `/src/services/usageTrackingService.js`
- **Feature Access Service**: `/src/services/featureAccessService.js`
- **Invoice Service**: `/src/services/invoiceService.js`
- **Team Management Service**: `/src/services/teamSubscriptionService.js`
- **Analytics Service**: `/src/services/subscriptionAnalyticsService.js`

### Database Schema
```sql
-- Subscription plans
CREATE TABLE subscription_plans (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(50) NOT NULL UNIQUE,
    display_name VARCHAR(100) NOT NULL,
    description TEXT,
    
    -- Pricing
    monthly_price DECIMAL(10,2) NOT NULL,
    annual_price DECIMAL(10,2) NOT NULL,
    currency VARCHAR(3) DEFAULT 'SAR',
    
    -- Features and limits
    features JSONB NOT NULL,
    usage_limits JSONB NOT NULL,
    
    -- Plan characteristics
    tier_level INTEGER NOT NULL, -- 1=Basic, 2=Pro, 3=Enterprise
    is_active BOOLEAN DEFAULT true,
    is_visible BOOLEAN DEFAULT true,
    trial_days INTEGER DEFAULT 14,
    
    -- Metadata
    sort_order INTEGER DEFAULT 0,
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- User subscriptions
CREATE TABLE subscriptions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id),
    plan_id UUID NOT NULL REFERENCES subscription_plans(id),
    
    -- Subscription details
    subscription_ref VARCHAR(50) UNIQUE NOT NULL,
    status VARCHAR(20) DEFAULT 'active', -- active, trial, suspended, cancelled, expired
    billing_cycle VARCHAR(20) NOT NULL, -- monthly, annual
    
    -- Billing information
    current_period_start TIMESTAMP NOT NULL,
    current_period_end TIMESTAMP NOT NULL,
    next_billing_date TIMESTAMP,
    amount DECIMAL(10,2) NOT NULL,
    currency VARCHAR(3) DEFAULT 'SAR',
    
    -- Trial information
    is_trial BOOLEAN DEFAULT false,
    trial_start TIMESTAMP,
    trial_end TIMESTAMP,
    
    -- Subscription lifecycle
    started_at TIMESTAMP DEFAULT NOW(),
    cancelled_at TIMESTAMP,
    cancel_at_period_end BOOLEAN DEFAULT false,
    cancelled_reason VARCHAR(100),
    
    -- Payment information
    payment_method_id UUID REFERENCES payment_methods(id),
    last_payment_date TIMESTAMP,
    next_payment_amount DECIMAL(10,2),
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Subscription usage tracking
CREATE TABLE subscription_usage (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    subscription_id UUID NOT NULL REFERENCES subscriptions(id),
    
    -- Usage period
    period_start TIMESTAMP NOT NULL,
    period_end TIMESTAMP NOT NULL,
    
    -- Usage metrics
    events_created INTEGER DEFAULT 0,
    applications_received INTEGER DEFAULT 0,
    api_calls_made INTEGER DEFAULT 0,
    storage_used BIGINT DEFAULT 0, -- in bytes
    team_members_count INTEGER DEFAULT 0,
    
    -- Custom usage metrics
    custom_metrics JSONB,
    
    -- Limits and overages
    overages JSONB,
    overage_charges DECIMAL(10,2) DEFAULT 0.00,
    
    created_at TIMESTAMP DEFAULT NOW()
);

-- Subscription invoices
CREATE TABLE subscription_invoices (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    subscription_id UUID NOT NULL REFERENCES subscriptions(id),
    user_id UUID NOT NULL REFERENCES users(id),
    
    -- Invoice details
    invoice_number VARCHAR(50) UNIQUE NOT NULL,
    invoice_date DATE NOT NULL,
    due_date DATE NOT NULL,
    
    -- Amount breakdown
    subtotal DECIMAL(10,2) NOT NULL,
    tax_amount DECIMAL(10,2) DEFAULT 0.00,
    discount_amount DECIMAL(10,2) DEFAULT 0.00,
    total_amount DECIMAL(10,2) NOT NULL,
    currency VARCHAR(3) DEFAULT 'SAR',
    
    -- Line items
    line_items JSONB NOT NULL,
    
    -- Payment status
    status VARCHAR(20) DEFAULT 'pending', -- pending, paid, overdue, void
    paid_at TIMESTAMP,
    payment_transaction_id UUID,
    
    -- Invoice metadata
    billing_period_start TIMESTAMP NOT NULL,
    billing_period_end TIMESTAMP NOT NULL,
    notes TEXT,
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Team subscriptions
CREATE TABLE team_subscriptions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    subscription_id UUID NOT NULL REFERENCES subscriptions(id),
    owner_user_id UUID NOT NULL REFERENCES users(id),
    
    -- Team details
    team_name VARCHAR(100) NOT NULL,
    max_members INTEGER NOT NULL,
    current_members INTEGER DEFAULT 1,
    
    -- Billing
    per_seat_price DECIMAL(10,2),
    minimum_seats INTEGER DEFAULT 1,
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Team members
CREATE TABLE team_subscription_members (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    team_subscription_id UUID NOT NULL REFERENCES team_subscriptions(id),
    user_id UUID NOT NULL REFERENCES users(id),
    
    -- Member details
    role VARCHAR(30) DEFAULT 'member', -- admin, member, viewer
    permissions JSONB,
    
    -- Status
    status VARCHAR(20) DEFAULT 'active', -- active, suspended, removed
    invited_by UUID REFERENCES users(id),
    invited_at TIMESTAMP DEFAULT NOW(),
    joined_at TIMESTAMP,
    removed_at TIMESTAMP,
    
    created_at TIMESTAMP DEFAULT NOW(),
    UNIQUE(team_subscription_id, user_id)
);

-- Subscription plan changes
CREATE TABLE subscription_changes (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    subscription_id UUID NOT NULL REFERENCES subscriptions(id),
    
    -- Change details
    change_type VARCHAR(30) NOT NULL, -- upgrade, downgrade, cancel, reactivate
    from_plan_id UUID REFERENCES subscription_plans(id),
    to_plan_id UUID REFERENCES subscription_plans(id),
    
    -- Timing
    requested_at TIMESTAMP DEFAULT NOW(),
    effective_date TIMESTAMP NOT NULL,
    processed_at TIMESTAMP,
    
    -- Financial impact
    proration_amount DECIMAL(10,2) DEFAULT 0.00,
    credit_amount DECIMAL(10,2) DEFAULT 0.00,
    charge_amount DECIMAL(10,2) DEFAULT 0.00,
    
    -- Status
    status VARCHAR(20) DEFAULT 'pending', -- pending, processed, cancelled
    reason VARCHAR(500),
    
    created_by UUID REFERENCES users(id),
    created_at TIMESTAMP DEFAULT NOW()
);

-- Feature access control
CREATE TABLE feature_access (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    subscription_id UUID NOT NULL REFERENCES subscriptions(id),
    feature_key VARCHAR(100) NOT NULL,
    
    -- Access control
    is_enabled BOOLEAN DEFAULT true,
    usage_limit INTEGER,
    current_usage INTEGER DEFAULT 0,
    
    -- Period tracking
    period_start TIMESTAMP NOT NULL,
    period_end TIMESTAMP NOT NULL,
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW(),
    UNIQUE(subscription_id, feature_key, period_start)
);
```

### Subscription Service Implementation
```javascript
// Core subscription management service
class SubscriptionService {
  constructor() {
    this.billingService = new BillingService();
    this.usageService = new UsageTrackingService();
    this.featureService = new FeatureAccessService();
  }
  
  async createSubscription(userId, planId, billingCycle, paymentMethodId) {
    const plan = await this.getPlan(planId);
    const user = await this.getUser(userId);
    
    // Calculate pricing
    const amount = billingCycle === 'annual' ? plan.annual_price : plan.monthly_price;
    const trialEnd = new Date(Date.now() + plan.trial_days * 24 * 60 * 60 * 1000);
    
    // Create subscription
    const subscription = await db.subscriptions.create({
      user_id: userId,
      plan_id: planId,
      subscription_ref: this.generateSubscriptionRef(),
      status: 'trial',
      billing_cycle: billingCycle,
      amount: amount,
      current_period_start: new Date(),
      current_period_end: trialEnd,
      next_billing_date: trialEnd,
      is_trial: true,
      trial_start: new Date(),
      trial_end: trialEnd,
      payment_method_id: paymentMethodId
    });
    
    // Initialize feature access
    await this.featureService.initializeFeatureAccess(subscription.id, plan);
    
    // Initialize usage tracking
    await this.usageService.initializeUsageTracking(subscription.id);
    
    // Send welcome notifications
    await this.sendSubscriptionNotifications(subscription, 'created');
    
    return subscription;
  }
  
  async processSubscriptionRenewal(subscriptionId) {
    const subscription = await this.getSubscription(subscriptionId);
    const plan = await this.getPlan(subscription.plan_id);
    
    try {
      // Calculate renewal amount
      const renewalAmount = await this.calculateRenewalAmount(subscription);
      
      // Process payment
      const payment = await this.billingService.processRecurringPayment({
        subscription_id: subscriptionId,
        amount: renewalAmount,
        payment_method_id: subscription.payment_method_id,
        description: `Subscription renewal for ${plan.display_name}`
      });
      
      if (payment.status === 'succeeded') {
        // Update subscription period
        const newPeriodEnd = this.calculateNextPeriod(
          subscription.current_period_end,
          subscription.billing_cycle
        );
        
        await db.subscriptions
          .where('id', subscriptionId)
          .update({
            status: 'active',
            current_period_start: subscription.current_period_end,
            current_period_end: newPeriodEnd,
            next_billing_date: newPeriodEnd,
            last_payment_date: new Date(),
            is_trial: false
          });
        
        // Generate invoice
        await this.generateInvoice(subscriptionId, payment);
        
        // Reset usage counters
        await this.usageService.resetUsageCounters(subscriptionId);
        
        // Send renewal confirmation
        await this.sendSubscriptionNotifications(subscription, 'renewed');
        
        return { success: true, payment };
      } else {
        throw new Error('Payment failed');
      }
    } catch (error) {
      await this.handleRenewalFailure(subscriptionId, error);
      throw error;
    }
  }
  
  async changePlan(subscriptionId, newPlanId, effectiveDate = null) {
    const subscription = await this.getSubscription(subscriptionId);
    const currentPlan = await this.getPlan(subscription.plan_id);
    const newPlan = await this.getPlan(newPlanId);
    
    // Calculate proration
    const proration = await this.calculateProration(
      subscription,
      currentPlan,
      newPlan,
      effectiveDate
    );
    
    // Create plan change record
    const changeRecord = await db.subscription_changes.create({
      subscription_id: subscriptionId,
      change_type: newPlan.tier_level > currentPlan.tier_level ? 'upgrade' : 'downgrade',
      from_plan_id: subscription.plan_id,
      to_plan_id: newPlanId,
      effective_date: effectiveDate || new Date(),
      proration_amount: proration.amount,
      credit_amount: proration.credit,
      charge_amount: proration.charge
    });
    
    // Process immediate upgrade or schedule downgrade
    if (newPlan.tier_level > currentPlan.tier_level) {
      await this.processImmediateUpgrade(subscription, newPlan, proration);
    } else {
      await this.scheduleDowngrade(subscription, newPlan, effectiveDate);
    }
    
    return changeRecord;
  }
}
```

### Usage Tracking Service
```javascript
// Real-time usage tracking service
class UsageTrackingService {
  constructor() {
    this.redis = new Redis(process.env.REDIS_URL);
  }
  
  async trackUsage(subscriptionId, featureKey, amount = 1) {
    const cacheKey = `usage:${subscriptionId}:${featureKey}`;
    
    // Increment usage in Redis (real-time)
    const currentUsage = await this.redis.hincrby(
      cacheKey,
      'current_usage',
      amount
    );
    
    // Set expiry for cache (end of billing period)
    const subscription = await this.getSubscription(subscriptionId);
    const expiryTime = Math.floor(
      (subscription.current_period_end - new Date()) / 1000
    );
    await this.redis.expire(cacheKey, expiryTime);
    
    // Check if approaching limits
    const featureAccess = await this.getFeatureAccess(subscriptionId, featureKey);
    if (featureAccess && featureAccess.usage_limit) {
      const usagePercentage = (currentUsage / featureAccess.usage_limit) * 100;
      
      if (usagePercentage >= 80 && usagePercentage < 100) {
        await this.sendUsageWarning(subscriptionId, featureKey, usagePercentage);
      } else if (usagePercentage >= 100) {
        await this.handleUsageExceeded(subscriptionId, featureKey);
      }
    }
    
    // Periodically sync to database
    if (currentUsage % 10 === 0) {
      await this.syncUsageToDatabase(subscriptionId, featureKey, currentUsage);
    }
    
    return currentUsage;
  }
  
  async checkFeatureAccess(subscriptionId, featureKey) {
    const cacheKey = `usage:${subscriptionId}:${featureKey}`;
    
    // Get current usage from Redis
    const currentUsage = await this.redis.hget(cacheKey, 'current_usage') || 0;
    
    // Get feature limits
    const featureAccess = await this.getFeatureAccess(subscriptionId, featureKey);
    
    if (!featureAccess) {
      return { allowed: false, reason: 'feature_not_available' };
    }
    
    if (!featureAccess.is_enabled) {
      return { allowed: false, reason: 'feature_disabled' };
    }
    
    if (featureAccess.usage_limit && currentUsage >= featureAccess.usage_limit) {
      return { 
        allowed: false, 
        reason: 'usage_limit_exceeded',
        current_usage: parseInt(currentUsage),
        limit: featureAccess.usage_limit
      };
    }
    
    return { 
      allowed: true,
      current_usage: parseInt(currentUsage),
      limit: featureAccess.usage_limit,
      remaining: featureAccess.usage_limit ? featureAccess.usage_limit - currentUsage : null
    };
  }
}
```

### Feature Access Service
```javascript
// Feature access control service
class FeatureAccessService {
  constructor() {
    this.featureRegistry = new Map();
    this.loadFeatureRegistry();
  }
  
  async checkAccess(userId, featureKey) {
    const subscription = await this.getUserActiveSubscription(userId);
    
    if (!subscription) {
      return this.getFreeTierAccess(featureKey);
    }
    
    const plan = await this.getPlan(subscription.plan_id);
    const feature = plan.features[featureKey];
    
    if (!feature) {
      return { allowed: false, reason: 'feature_not_in_plan' };
    }
    
    if (feature.usage_limit) {
      return await this.usageService.checkFeatureAccess(
        subscription.id,
        featureKey
      );
    }
    
    return { allowed: true, unlimited: true };
  }
  
  async enforceAccess(userId, featureKey, action = 'use') {
    const access = await this.checkAccess(userId, featureKey);
    
    if (!access.allowed) {
      throw new FeatureAccessError(
        `Access denied to feature: ${featureKey}`,
        {
          reason: access.reason,
          feature_key: featureKey,
          user_id: userId,
          upgrade_required: this.getUpgradeOptions(userId, featureKey)
        }
      );
    }
    
    // Track usage if limited feature
    if (!access.unlimited) {
      const subscription = await this.getUserActiveSubscription(userId);
      await this.usageService.trackUsage(subscription.id, featureKey);
    }
    
    return access;
  }
  
  getUpgradeOptions(userId, featureKey) {
    const plans = this.getAvailablePlans();
    
    return plans
      .filter(plan => plan.features[featureKey])
      .sort((a, b) => a.tier_level - b.tier_level)
      .map(plan => ({
        plan_id: plan.id,
        plan_name: plan.display_name,
        monthly_price: plan.monthly_price,
        annual_price: plan.annual_price,
        feature_limit: plan.features[featureKey].usage_limit
      }));
  }
}
```

### API Endpoints
```
# Subscription Management
GET    /api/v1/subscriptions/plans
POST   /api/v1/subscriptions/create
GET    /api/v1/subscriptions/current
POST   /api/v1/subscriptions/change-plan
POST   /api/v1/subscriptions/cancel
POST   /api/v1/subscriptions/reactivate

# Usage and Features
GET    /api/v1/subscriptions/usage
GET    /api/v1/subscriptions/features
POST   /api/v1/subscriptions/check-access

# Billing and Invoices
GET    /api/v1/subscriptions/invoices
GET    /api/v1/subscriptions/invoices/:invoiceId
POST   /api/v1/subscriptions/invoices/:invoiceId/download
POST   /api/v1/subscriptions/update-payment-method

# Team Management
GET    /api/v1/subscriptions/team
POST   /api/v1/subscriptions/team/invite
DELETE /api/v1/subscriptions/team/members/:memberId
PUT    /api/v1/subscriptions/team/members/:memberId/role

# Analytics
GET    /api/v1/subscriptions/analytics
GET    /api/v1/subscriptions/usage-trends
```

### Performance and Monitoring
- **Real-time Usage**: Redis-based real-time usage tracking
- **Database Optimization**: Partitioned tables for usage and billing data
- **Caching Strategy**: Multi-level caching for plan data and feature access
- **Monitoring**: Comprehensive monitoring of subscription health and billing
- **Analytics**: Real-time subscription analytics and revenue tracking
- **Alerting**: Automated alerts for failed payments and usage anomalies