# US-021: Wallet Management - UI Fields

## Wallet Dashboard Header
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| wallet_balance | Currency Display | Yes | SAR format | Current available balance |
| pending_balance | Currency Display | Yes | SAR format | Pending transactions total |
| wallet_status | Status Badge | Yes | Active/Suspended/Verification | Wallet status indicator |
| last_updated | DateTime Display | Yes | Real-time | Last balance update |
| refresh_button | Icon Button | Yes | N/A | Manual balance refresh |
| wallet_id | Text Display | Yes | Masked format | Wallet identifier |

## Quick Actions Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| deposit_button | Primary Button | Yes | N/A | Initiate deposit process |
| withdraw_button | Secondary Button | Yes | N/A | Request withdrawal |
| transfer_button | Secondary Button | No | P2P feature | Transfer to another user |
| payment_button | Primary Button | Yes | N/A | Make payment for services |
| view_history_button | Link Button | Yes | N/A | View transaction history |

## Balance Overview Cards
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| available_balance | Currency Card | Yes | SAR format | Immediately available funds |
| pending_deposits | Currency Card | Yes | SAR format | Deposits being processed |
| pending_withdrawals | Currency Card | Yes | SAR format | Withdrawals being processed |
| reserved_funds | Currency Card | Yes | SAR format | Funds held for transactions |
| total_earned | Currency Card | No | SAR format | Total earnings this month |
| total_spent | Currency Card | No | SAR format | Total spending this month |

## Deposit Interface
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| deposit_amount | Currency Input | Yes | Min 50 SAR, Max 100,000 SAR | Amount to deposit |
| payment_method_selector | Radio Buttons | Yes | Available methods | Payment method selection |
| card_number_input | Card Input | No | Valid card format | Credit/debit card number |
| card_expiry | Date Input | No | MM/YY format | Card expiration date |
| card_cvv | Password Input | No | 3-4 digits | Card security code |
| bank_transfer_details | Info Panel | No | N/A | Bank transfer instructions |
| apple_pay_button | Payment Button | No | Apple Pay integration | Apple Pay option |
| stc_pay_button | Payment Button | No | STC Pay integration | STC Pay option |
| transaction_fee | Fee Display | Yes | Auto-calculated | Deposit fee amount |
| total_amount | Currency Display | Yes | Amount + fee | Total to be charged |
| deposit_button | Primary Button | Yes | Form validation | Process deposit |

## Withdrawal Interface
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| withdrawal_amount | Currency Input | Yes | Min 100 SAR, Max balance | Amount to withdraw |
| bank_account_selector | Dropdown | Yes | Verified accounts | Destination bank account |
| add_bank_account_button | Link Button | No | N/A | Add new bank account |
| withdrawal_fee | Fee Display | Yes | Auto-calculated | Withdrawal fee |
| processing_time | Info Display | Yes | N/A | Expected processing time |
| net_amount | Currency Display | Yes | Amount - fee | Amount to be received |
| withdrawal_reason | Dropdown | No | Predefined reasons | Optional withdrawal reason |
| confirm_withdrawal_button | Warning Button | Yes | Confirmation required | Process withdrawal |

## Bank Account Management
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| account_holder_name | Text Input | Yes | Match user name | Bank account holder name |
| bank_name | Dropdown | Yes | Saudi banks list | Bank selection |
| iban_number | IBAN Input | Yes | Valid Saudi IBAN | International bank account number |
| account_number | Text Input | Yes | Bank-specific format | Bank account number |
| account_nickname | Text Input | No | Max 50 chars | Custom account name |
| set_primary_checkbox | Checkbox | No | N/A | Set as primary account |
| verify_account_button | Button | Yes | N/A | Initiate account verification |
| verification_status | Status Badge | Yes | Pending/Verified/Failed | Account verification status |

## Transaction History Interface
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| transaction_list | Table/List | Yes | N/A | Transaction history display |
| search_transactions | Search Input | No | Max 100 chars | Search in transactions |
| filter_by_type | Multi-select Filter | No | Transaction types | Filter by transaction type |
| filter_by_date | Date Range Picker | No | Valid date range | Filter by date range |
| filter_by_amount | Range Filter | No | Min-max amount | Filter by amount range |
| transaction_id | Text Link | Yes | Clickable | Transaction reference |
| transaction_type | Icon + Badge | Yes | Color coded | Type of transaction |
| transaction_amount | Currency Display | Yes | SAR format | Transaction amount |
| transaction_fee | Currency Display | No | SAR format | Associated fees |
| transaction_date | DateTime Display | Yes | Formatted | Transaction timestamp |
| transaction_status | Status Badge | Yes | Color coded | Current status |
| counterparty | Text Display | No | N/A | Other party in transaction |
| transaction_description | Text Display | Yes | N/A | Transaction description |
| view_details_button | Icon Button | Yes | N/A | View transaction details |

## Transaction Details Modal
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| transaction_reference | Text Display | Yes | N/A | Unique transaction ID |
| transaction_timeline | Timeline Component | Yes | N/A | Transaction status progression |
| amount_breakdown | Table | Yes | N/A | Detailed amount breakdown |
| payment_method | Text Display | Yes | N/A | Payment method used |
| processing_bank | Text Display | No | N/A | Processing bank information |
| receipt_download | Button | Yes | N/A | Download transaction receipt |
| support_contact | Link Button | Yes | N/A | Contact support about transaction |

## Wallet Settings
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| transaction_limits | Settings Panel | Yes | N/A | Daily/monthly limits |
| daily_limit | Currency Input | Yes | Min 1000, Max 50000 SAR | Daily transaction limit |
| monthly_limit | Currency Input | Yes | Min 10000, Max 500000 SAR | Monthly transaction limit |
| notification_preferences | Checkbox Group | Yes | N/A | Transaction notifications |
| email_notifications | Checkbox | Yes | N/A | Email transaction alerts |
| sms_notifications | Checkbox | Yes | N/A | SMS transaction alerts |
| push_notifications | Checkbox | Yes | N/A | Push notification alerts |
| low_balance_alert | Currency Input | No | Positive amount | Low balance threshold |
| security_settings | Settings Panel | Yes | N/A | Security configuration |
| two_factor_auth | Toggle Switch | Yes | N/A | Enable 2FA for transactions |
| biometric_auth | Toggle Switch | No | Device support | Enable biometric authentication |
| session_timeout | Dropdown | Yes | 15min-4hrs | Wallet session timeout |

## Payment Processing Interface
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| payment_recipient | Text Display | Yes | N/A | Payment recipient name |
| payment_purpose | Text Display | Yes | N/A | Reason for payment |
| payment_amount | Currency Display | Yes | SAR format | Amount to pay |
| platform_fee | Fee Display | Yes | Auto-calculated | Platform commission |
| total_deduction | Currency Display | Yes | Amount + fee | Total wallet deduction |
| remaining_balance | Currency Display | Yes | After payment | Balance after payment |
| payment_confirmation | Checkbox | Yes | Must be checked | Confirm payment terms |
| authorize_payment_button | Primary Button | Yes | Sufficient balance | Authorize payment |

## Wallet Statistics Dashboard
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| monthly_activity_chart | Line Chart | Yes | 12 months data | Monthly wallet activity |
| transaction_breakdown | Pie Chart | Yes | Transaction types | Transaction type distribution |
| average_transaction | Currency Display | Yes | Calculated | Average transaction amount |
| total_transactions | Counter Display | Yes | N/A | Total transaction count |
| top_categories | List Display | No | N/A | Top spending categories |
| export_statement_button | Button | Yes | N/A | Export financial statement |
| date_range_selector | Date Picker | Yes | Valid range | Report date range |

## Error and Alert Messages
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| insufficient_balance_alert | Alert Message | Yes | N/A | Insufficient funds warning |
| transaction_failed_alert | Error Message | Yes | N/A | Failed transaction notification |
| verification_required_alert | Warning Message | Yes | N/A | Account verification needed |
| maintenance_notice | Info Message | No | N/A | System maintenance alerts |
| security_alert | Urgent Alert | Yes | N/A | Security-related warnings |

## Mobile Responsive Features

- **Touch Payments**: Biometric authentication for mobile transactions
- **Quick Balance**: Widget for quick balance check
- **Mobile Banking**: Integration with mobile banking apps
- **QR Payments**: QR code payment functionality
- **Offline Mode**: Basic wallet info available offline