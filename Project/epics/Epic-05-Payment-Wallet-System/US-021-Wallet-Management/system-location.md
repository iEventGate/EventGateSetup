# US-021: Wallet Management - System Location

## Technical Implementation Details

### Frontend Implementation
- **Framework**: Next.js 14 with React 18 and TypeScript
- **Location**: `/src/pages/wallet` and `/src/components/wallet/`
- **Core Components**: `/src/components/wallet/`
  - `WalletDashboard.tsx` - Main wallet overview dashboard
  - `WalletBalance.tsx` - Balance display and management
  - `TransactionHistory.tsx` - Transaction history and filtering
  - `FundTransfer.tsx` - Fund transfer interface
  - `WalletTopup.tsx` - Wallet funding/top-up interface
  - `WalletWithdraw.tsx` - Withdrawal request interface
  - `SecuritySettings.tsx` - Wallet security configuration
  - `PaymentMethods.tsx` - Linked payment methods management
  - `WalletAnalytics.tsx` - Spending analytics and insights
  - `TransactionDetails.tsx` - Detailed transaction view

### Backend Services
- **Wallet Service**: `/src/services/walletService.js`
- **Transaction Service**: `/src/services/transactionService.js`
- **Payment Processing**: `/src/services/paymentProcessorService.js`
- **Security Service**: `/src/services/walletSecurityService.js`
- **Compliance Service**: `/src/services/complianceService.js`
- **Analytics Service**: `/src/services/walletAnalyticsService.js`
- **Notification Service**: `/src/services/walletNotificationService.js`

### Database Schema
```sql
-- Digital wallets
CREATE TABLE wallets (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id),
    wallet_number VARCHAR(20) UNIQUE NOT NULL,
    currency VARCHAR(3) DEFAULT 'SAR',
    available_balance DECIMAL(15,2) DEFAULT 0.00,
    reserved_balance DECIMAL(15,2) DEFAULT 0.00,
    total_balance DECIMAL(15,2) GENERATED ALWAYS AS (available_balance + reserved_balance) STORED,
    credit_limit DECIMAL(15,2) DEFAULT 0.00,
    daily_limit DECIMAL(15,2) DEFAULT 50000.00,
    monthly_limit DECIMAL(15,2) DEFAULT 500000.00,
    status VARCHAR(20) DEFAULT 'active', -- active, suspended, frozen, closed
    is_verified BOOLEAN DEFAULT false,
    kyc_status VARCHAR(20) DEFAULT 'pending', -- pending, verified, rejected
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW(),
    last_activity TIMESTAMP DEFAULT NOW()
);

-- Wallet transactions
CREATE TABLE wallet_transactions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    wallet_id UUID NOT NULL REFERENCES wallets(id),
    transaction_ref VARCHAR(50) UNIQUE NOT NULL,
    type VARCHAR(30) NOT NULL, -- topup, withdrawal, payment, refund, transfer
    status VARCHAR(20) DEFAULT 'pending', -- pending, processing, completed, failed, cancelled
    amount DECIMAL(15,2) NOT NULL,
    fee DECIMAL(15,2) DEFAULT 0.00,
    net_amount DECIMAL(15,2) NOT NULL,
    currency VARCHAR(3) DEFAULT 'SAR',
    description TEXT,
    metadata JSONB,
    
    -- Source and destination
    source_type VARCHAR(30), -- wallet, bank, card, event, vendor
    source_id VARCHAR(100),
    destination_type VARCHAR(30),
    destination_id VARCHAR(100),
    
    -- Processing details
    processor VARCHAR(50), -- moyasar, stripe, bank_transfer
    external_transaction_id VARCHAR(100),
    processing_fee DECIMAL(15,2) DEFAULT 0.00,
    exchange_rate DECIMAL(10,4) DEFAULT 1.0000,
    
    -- Timing
    requested_at TIMESTAMP DEFAULT NOW(),
    processed_at TIMESTAMP,
    completed_at TIMESTAMP,
    
    -- Security
    ip_address INET,
    user_agent TEXT,
    device_fingerprint VARCHAR(255),
    risk_score INTEGER DEFAULT 0,
    
    -- Audit trail
    created_by UUID REFERENCES users(id),
    approved_by UUID REFERENCES users(id),
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Payment methods linked to wallet
CREATE TABLE wallet_payment_methods (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    wallet_id UUID NOT NULL REFERENCES wallets(id),
    type VARCHAR(20) NOT NULL, -- bank_account, credit_card, debit_card
    provider VARCHAR(50), -- moyasar, stripe, direct_bank
    external_id VARCHAR(100) NOT NULL,
    
    -- Card details (encrypted)
    last_four VARCHAR(4),
    brand VARCHAR(20), -- visa, mastercard, mada
    expiry_month INTEGER,
    expiry_year INTEGER,
    
    -- Bank details
    bank_name VARCHAR(100),
    account_number_masked VARCHAR(50),
    iban VARCHAR(34),
    
    -- Status and verification
    is_verified BOOLEAN DEFAULT false,
    is_default BOOLEAN DEFAULT false,
    status VARCHAR(20) DEFAULT 'active', -- active, expired, blocked
    
    -- Security
    verification_token VARCHAR(255),
    verified_at TIMESTAMP,
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Wallet security settings
CREATE TABLE wallet_security (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    wallet_id UUID NOT NULL REFERENCES wallets(id),
    
    -- Authentication settings
    pin_hash VARCHAR(255) NOT NULL,
    pin_attempts INTEGER DEFAULT 0,
    pin_locked_until TIMESTAMP,
    
    -- Two-factor authentication
    two_fa_enabled BOOLEAN DEFAULT false,
    two_fa_method VARCHAR(20), -- sms, email, app
    two_fa_phone VARCHAR(20),
    two_fa_secret VARCHAR(255),
    
    -- Biometric settings
    biometric_enabled BOOLEAN DEFAULT false,
    fingerprint_hash VARCHAR(255),
    face_id_data JSONB,
    
    -- Security preferences
    transaction_notifications BOOLEAN DEFAULT true,
    login_notifications BOOLEAN DEFAULT true,
    suspicious_activity_alerts BOOLEAN DEFAULT true,
    
    -- Device management
    trusted_devices JSONB DEFAULT '[]',
    max_concurrent_sessions INTEGER DEFAULT 3,
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Wallet limits and thresholds
CREATE TABLE wallet_limits (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    wallet_id UUID NOT NULL REFERENCES wallets(id),
    
    -- Transaction limits
    daily_transaction_limit DECIMAL(15,2) DEFAULT 50000.00,
    monthly_transaction_limit DECIMAL(15,2) DEFAULT 500000.00,
    single_transaction_limit DECIMAL(15,2) DEFAULT 25000.00,
    
    -- Balance limits
    minimum_balance DECIMAL(15,2) DEFAULT 10.00,
    maximum_balance DECIMAL(15,2) DEFAULT 2000000.00,
    
    -- Velocity limits
    daily_transaction_count INTEGER DEFAULT 100,
    hourly_transaction_count INTEGER DEFAULT 20,
    
    -- Current usage (reset daily/monthly)
    daily_spent DECIMAL(15,2) DEFAULT 0.00,
    monthly_spent DECIMAL(15,2) DEFAULT 0.00,
    daily_transactions INTEGER DEFAULT 0,
    
    -- Reset timestamps
    daily_reset_at TIMESTAMP DEFAULT (CURRENT_DATE + INTERVAL '1 day'),
    monthly_reset_at TIMESTAMP DEFAULT (DATE_TRUNC('month', CURRENT_DATE) + INTERVAL '1 month'),
    
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Wallet analytics and insights
CREATE TABLE wallet_analytics (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    wallet_id UUID NOT NULL REFERENCES wallets(id),
    date DATE NOT NULL,
    
    -- Transaction metrics
    total_transactions INTEGER DEFAULT 0,
    total_amount DECIMAL(15,2) DEFAULT 0.00,
    total_fees DECIMAL(15,2) DEFAULT 0.00,
    
    -- Transaction types
    topups_count INTEGER DEFAULT 0,
    topups_amount DECIMAL(15,2) DEFAULT 0.00,
    withdrawals_count INTEGER DEFAULT 0,
    withdrawals_amount DECIMAL(15,2) DEFAULT 0.00,
    payments_count INTEGER DEFAULT 0,
    payments_amount DECIMAL(15,2) DEFAULT 0.00,
    
    -- Balance metrics
    opening_balance DECIMAL(15,2) DEFAULT 0.00,
    closing_balance DECIMAL(15,2) DEFAULT 0.00,
    average_balance DECIMAL(15,2) DEFAULT 0.00,
    peak_balance DECIMAL(15,2) DEFAULT 0.00,
    
    -- Usage patterns
    most_active_hour INTEGER,
    transaction_categories JSONB,
    
    created_at TIMESTAMP DEFAULT NOW(),
    UNIQUE(wallet_id, date)
);
```

### Wallet Service Implementation
```javascript
// Core wallet service
class WalletService {
  constructor() {
    this.paymentProcessor = new PaymentProcessorService();
    this.securityService = new WalletSecurityService();
    this.complianceService = new ComplianceService();
  }
  
  async createWallet(userId, initialData) {
    // Generate unique wallet number
    const walletNumber = await this.generateWalletNumber();
    
    // Create wallet with default settings
    const wallet = await db.wallets.create({
      user_id: userId,
      wallet_number: walletNumber,
      ...initialData
    });
    
    // Initialize security settings
    await this.securityService.initializeWalletSecurity(wallet.id);
    
    // Initialize limits
    await this.initializeWalletLimits(wallet.id);
    
    // Send welcome notification
    await this.notificationService.sendWalletCreatedNotification(userId, wallet);
    
    return wallet;
  }
  
  async processTransaction(walletId, transactionData) {
    const wallet = await this.getWallet(walletId);
    
    // Validate transaction
    await this.validateTransaction(wallet, transactionData);
    
    // Check limits and compliance
    await this.checkTransactionLimits(wallet, transactionData);
    await this.complianceService.checkAMLCompliance(transactionData);
    
    // Process transaction
    const transaction = await this.executeTransaction(wallet, transactionData);
    
    // Update wallet balance
    await this.updateWalletBalance(walletId, transaction);
    
    // Send notifications
    await this.sendTransactionNotifications(transaction);
    
    return transaction;
  }
  
  async transferFunds(fromWalletId, toWalletId, amount, description) {
    return await db.transaction(async (trx) => {
      // Lock both wallets
      const fromWallet = await db.wallets
        .select()
        .where('id', fromWalletId)
        .forUpdate()
        .transacting(trx)
        .first();
        
      const toWallet = await db.wallets
        .select()
        .where('id', toWalletId)
        .forUpdate()
        .transacting(trx)
        .first();
      
      // Validate transfer
      if (fromWallet.available_balance < amount) {
        throw new Error('Insufficient funds');
      }
      
      // Create debit transaction
      const debitTx = await this.createTransaction({
        wallet_id: fromWalletId,
        type: 'transfer_out',
        amount: -amount,
        description: description,
        destination_type: 'wallet',
        destination_id: toWalletId
      }, trx);
      
      // Create credit transaction
      const creditTx = await this.createTransaction({
        wallet_id: toWalletId,
        type: 'transfer_in',
        amount: amount,
        description: description,
        source_type: 'wallet',
        source_id: fromWalletId
      }, trx);
      
      // Update balances
      await this.updateBalance(fromWalletId, -amount, trx);
      await this.updateBalance(toWalletId, amount, trx);
      
      return { debitTx, creditTx };
    });
  }
}
```

### Payment Processing Integration
```javascript
// Payment processor integration
class PaymentProcessorService {
  constructor() {
    this.providers = {
      moyasar: new MoyasarProvider(),
      stripe: new StripeProvider(),
      bank: new BankTransferProvider()
    };
  }
  
  async processTopup(walletId, amount, paymentMethodId) {
    const paymentMethod = await this.getPaymentMethod(paymentMethodId);
    const provider = this.providers[paymentMethod.provider];
    
    try {
      // Process payment with provider
      const paymentResult = await provider.chargePaymentMethod({
        payment_method_id: paymentMethod.external_id,
        amount: amount,
        currency: 'SAR',
        description: `Wallet topup for wallet ${walletId}`,
        metadata: {
          wallet_id: walletId,
          transaction_type: 'topup'
        }
      });
      
      if (paymentResult.status === 'succeeded') {
        // Credit wallet
        await this.creditWallet(walletId, amount, {
          external_transaction_id: paymentResult.id,
          processor: paymentMethod.provider
        });
        
        return {
          success: true,
          transaction_id: paymentResult.id,
          amount: amount
        };
      } else {
        throw new Error(`Payment failed: ${paymentResult.failure_reason}`);
      }
    } catch (error) {
      await this.handlePaymentError(walletId, amount, error);
      throw error;
    }
  }
  
  async processWithdrawal(walletId, amount, bankAccountId) {
    const wallet = await this.getWallet(walletId);
    const bankAccount = await this.getBankAccount(bankAccountId);
    
    // Validate withdrawal
    if (wallet.available_balance < amount) {
      throw new Error('Insufficient funds');
    }
    
    // Reserve funds
    await this.reserveFunds(walletId, amount);
    
    try {
      // Initiate bank transfer
      const transferResult = await this.providers.bank.initiateBankTransfer({
        account_number: bankAccount.account_number,
        iban: bankAccount.iban,
        amount: amount,
        currency: 'SAR',
        reference: `Withdrawal from wallet ${walletId}`
      });
      
      // Create pending withdrawal transaction
      const transaction = await this.createTransaction({
        wallet_id: walletId,
        type: 'withdrawal',
        amount: -amount,
        status: 'processing',
        external_transaction_id: transferResult.transfer_id,
        destination_type: 'bank_account',
        destination_id: bankAccountId
      });
      
      return transaction;
    } catch (error) {
      // Release reserved funds on error
      await this.releaseReservedFunds(walletId, amount);
      throw error;
    }
  }
}
```

### Security Service Implementation
```javascript
// Wallet security service
class WalletSecurityService {
  constructor() {
    this.encryptionKey = process.env.WALLET_ENCRYPTION_KEY;
    this.maxPinAttempts = 3;
  }
  
  async validatePin(walletId, pin) {
    const security = await db.wallet_security
      .where('wallet_id', walletId)
      .first();
    
    if (security.pin_locked_until && security.pin_locked_until > new Date()) {
      throw new Error('PIN is temporarily locked');
    }
    
    const isValid = await bcrypt.compare(pin, security.pin_hash);
    
    if (!isValid) {
      await this.incrementPinAttempts(walletId);
      throw new Error('Invalid PIN');
    }
    
    // Reset attempts on successful validation
    await db.wallet_security
      .where('wallet_id', walletId)
      .update({ pin_attempts: 0, pin_locked_until: null });
    
    return true;
  }
  
  async enableTwoFactorAuth(walletId, method, contact) {
    const secret = speakeasy.generateSecret({
      name: `Fa3al Wallet ${walletId}`,
      issuer: 'Fa3al'
    });
    
    await db.wallet_security
      .where('wallet_id', walletId)
      .update({
        two_fa_enabled: true,
        two_fa_method: method,
        two_fa_phone: method === 'sms' ? contact : null,
        two_fa_secret: this.encrypt(secret.base32)
      });
    
    return {
      secret: secret.base32,
      qr_code: secret.otpauth_url
    };
  }
  
  async detectSuspiciousActivity(walletId, transactionData) {
    const riskFactors = [];
    
    // Check transaction velocity
    const recentTransactions = await this.getRecentTransactions(walletId, '1 hour');
    if (recentTransactions.length > 10) {
      riskFactors.push('high_velocity');
    }
    
    // Check unusual amount
    const avgAmount = await this.getAverageTransactionAmount(walletId);
    if (transactionData.amount > avgAmount * 5) {
      riskFactors.push('unusual_amount');
    }
    
    // Check geographic anomaly
    const userLocation = await this.getUserLocation(walletId);
    if (this.isGeographicAnomaly(userLocation, transactionData.ip_address)) {
      riskFactors.push('geographic_anomaly');
    }
    
    // Check device fingerprint
    if (await this.isUnknownDevice(walletId, transactionData.device_fingerprint)) {
      riskFactors.push('unknown_device');
    }
    
    const riskScore = this.calculateRiskScore(riskFactors);
    
    if (riskScore > 7) {
      await this.flagSuspiciousActivity(walletId, riskFactors);
    }
    
    return riskScore;
  }
}
```

### API Endpoints
```
# Wallet Management
GET    /api/v1/wallet
POST   /api/v1/wallet/create
PUT    /api/v1/wallet/settings
GET    /api/v1/wallet/balance
GET    /api/v1/wallet/limits

# Transactions
GET    /api/v1/wallet/transactions
POST   /api/v1/wallet/topup
POST   /api/v1/wallet/withdraw
POST   /api/v1/wallet/transfer
GET    /api/v1/wallet/transactions/:transactionId

# Payment Methods
GET    /api/v1/wallet/payment-methods
POST   /api/v1/wallet/payment-methods
PUT    /api/v1/wallet/payment-methods/:methodId
DELETE /api/v1/wallet/payment-methods/:methodId

# Security
POST   /api/v1/wallet/security/set-pin
POST   /api/v1/wallet/security/verify-pin
POST   /api/v1/wallet/security/enable-2fa
POST   /api/v1/wallet/security/verify-2fa
GET    /api/v1/wallet/security/trusted-devices

# Analytics
GET    /api/v1/wallet/analytics
GET    /api/v1/wallet/spending-insights
GET    /api/v1/wallet/transaction-patterns
```

### Real-time Updates
```javascript
// WebSocket for real-time wallet updates
class WalletRealtimeService {
  constructor(io) {
    this.io = io;
  }
  
  async broadcastBalanceUpdate(walletId, newBalance) {
    this.io.to(`wallet_${walletId}`).emit('balance_updated', {
      wallet_id: walletId,
      available_balance: newBalance.available_balance,
      reserved_balance: newBalance.reserved_balance,
      total_balance: newBalance.total_balance,
      updated_at: new Date()
    });
  }
  
  async broadcastTransactionUpdate(walletId, transaction) {
    this.io.to(`wallet_${walletId}`).emit('transaction_updated', {
      wallet_id: walletId,
      transaction: transaction,
      timestamp: new Date()
    });
  }
  
  async broadcastSecurityAlert(walletId, alertType, details) {
    this.io.to(`wallet_${walletId}`).emit('security_alert', {
      wallet_id: walletId,
      alert_type: alertType,
      details: details,
      timestamp: new Date()
    });
  }
}
```

### Performance and Monitoring
- **Database Optimization**: Indexed queries for transaction history and balance updates
- **Caching Strategy**: Redis caching for wallet balances and user preferences
- **Transaction Monitoring**: Real-time monitoring of transaction processing times
- **Security Monitoring**: 24/7 monitoring for suspicious activities
- **Compliance Reporting**: Automated compliance reporting and audit trails
- **Performance Metrics**: Key performance indicators for wallet operations