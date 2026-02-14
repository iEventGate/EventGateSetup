# US-022: Payment Processing Gateway - UI Fields

## Payment Gateway Dashboard (Admin)
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| gateway_overview | Dashboard Grid | Yes | N/A | Gateway status overview |
| active_gateways | Status Cards | Yes | N/A | Active payment gateways |
| total_volume | Metric Card | Yes | Currency format | Daily payment volume |
| success_rate | Percentage Meter | Yes | 0-100% | Overall success rate |
| failed_transactions | Counter | Yes | Number | Failed transaction count |
| gateway_health | Health Indicators | Yes | Color-coded | Gateway health status |
| add_gateway_button | Primary Button | Yes | N/A | Add new gateway |

## Gateway Configuration Panel
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| gateway_name | Text Input | Yes | 3-50 characters | Gateway display name |
| gateway_provider | Dropdown | Yes | Provider options | Gateway provider selection |
| api_endpoint | URL Input | Yes | Valid URL | Gateway API endpoint |
| api_key | Password Input | Yes | API key format | Gateway API key |
| secret_key | Password Input | Yes | Secret format | Gateway secret key |
| webhook_url | URL Input | Yes | Valid URL | Webhook endpoint URL |
| webhook_secret | Password Input | Yes | Secret format | Webhook verification secret |
| test_mode | Toggle Switch | No | Boolean | Enable test/sandbox mode |
| is_active | Toggle Switch | Yes | Boolean | Gateway active status |

## Payment Method Configuration
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| supported_cards | Checkbox Group | Yes | Card types | Supported card types |
| visa_enabled | Checkbox | Yes | Boolean | Enable Visa payments |
| mastercard_enabled | Checkbox | Yes | Boolean | Enable Mastercard payments |
| mada_enabled | Checkbox | Yes | Boolean | Enable MADA payments |
| amex_enabled | Checkbox | No | Boolean | Enable American Express |
| apple_pay_enabled | Checkbox | No | Boolean | Enable Apple Pay |
| stc_pay_enabled | Checkbox | No | Boolean | Enable STC Pay |
| bank_transfer_enabled | Checkbox | Yes | Boolean | Enable bank transfers |

## Payment Form Interface
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| payment_amount | Currency Display | Yes | SAR format | Payment amount display |
| payment_description | Text Display | Yes | N/A | Payment description |
| payment_method_selector | Radio Group | Yes | Method options | Payment method selection |
| card_number | Card Input | No | Card format | Credit card number |
| card_expiry | Expiry Input | No | MM/YY format | Card expiry date |
| card_cvv | CVV Input | No | 3-4 digits | Card security code |
| cardholder_name | Text Input | No | Name format | Cardholder full name |
| billing_address | Address Input | No | Address format | Billing address |
| save_card_option | Checkbox | No | Boolean | Save card for future use |

## 3D Secure Authentication
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| secure_3d_frame | iFrame | Yes | Secure frame | 3D Secure authentication |
| authentication_status | Status Display | Yes | Status values | Authentication status |
| challenge_required | Alert | No | N/A | Challenge requirement notice |
| authentication_timeout | Timer | Yes | Countdown | Authentication timeout |
| retry_authentication | Button | No | N/A | Retry authentication |
| skip_authentication | Button | No | Admin only | Skip authentication (if allowed) |

## Payment Processing Status
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| processing_indicator | Loading Spinner | Yes | N/A | Payment processing indicator |
| current_step | Progress Stepper | Yes | Step indicators | Current processing step |
| estimated_time | Timer Display | Yes | Time format | Estimated processing time |
| processing_message | Text Display | Yes | Dynamic text | Current processing message |
| cancel_payment | Button | No | Confirmation | Cancel payment option |
| payment_status | Status Badge | Yes | Status colors | Final payment status |

## Gateway Routing Configuration
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| routing_rules | Rule Builder | Yes | N/A | Payment routing rules |
| primary_gateway | Dropdown | Yes | Gateway options | Primary gateway selection |
| fallback_gateway | Dropdown | Yes | Gateway options | Fallback gateway |
| routing_criteria | Criteria Builder | Yes | N/A | Routing decision criteria |
| card_type_routing | Mapping Table | Yes | Card mappings | Card type to gateway mapping |
| amount_threshold | Range Input | No | Amount ranges | Amount-based routing |
| geographic_routing | Geographic Selector | No | Region options | Geographic-based routing |

## Fraud Detection Controls
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| fraud_score_threshold | Slider | Yes | 0-100 range | Fraud score threshold |
| velocity_rules | Rule Editor | Yes | N/A | Transaction velocity rules |
| blacklist_management | List Editor | Yes | N/A | Blacklisted cards/IPs |
| whitelist_management | List Editor | No | N/A | Whitelisted entities |
| risk_categories | Category Selector | Yes | Risk levels | Risk category configuration |
| auto_block_suspicious | Toggle Switch | Yes | Boolean | Auto-block suspicious transactions |
| manual_review_threshold | Slider | Yes | 0-100 range | Manual review threshold |

## Transaction Monitoring
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| live_transactions | Live Feed | Yes | Real-time data | Live transaction feed |
| transaction_status | Status Filter | Yes | Status options | Filter by transaction status |
| gateway_filter | Multi-select | No | Gateway options | Filter by gateway |
| amount_range_filter | Range Slider | No | Amount ranges | Filter by amount range |
| time_period_filter | Date Range Picker | Yes | Valid dates | Filter by time period |
| search_transaction | Search Input | No | Transaction ID/Ref | Search specific transactions |
| export_transactions | Button | No | N/A | Export transaction data |

## Gateway Performance Metrics
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| success_rate_chart | Line Chart | Yes | Percentage data | Gateway success rates |
| response_time_chart | Area Chart | Yes | Time data | Average response times |
| volume_chart | Bar Chart | Yes | Volume data | Transaction volumes |
| error_rate_chart | Line Chart | Yes | Error data | Error rate trends |
| uptime_indicator | Uptime Display | Yes | Percentage | Gateway uptime |
| latency_metrics | Metric Cards | Yes | Time metrics | Performance latencies |

## Webhook Management
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| webhook_status | Status Panel | Yes | N/A | Webhook endpoint status |
| webhook_events | Event List | Yes | N/A | Recent webhook events |
| event_type_filter | Multi-select | No | Event types | Filter webhook events |
| webhook_retry_count | Counter | Yes | Number | Failed webhook retries |
| webhook_test_button | Button | Yes | N/A | Test webhook endpoint |
| webhook_logs | Log Viewer | Yes | N/A | Webhook delivery logs |
| purge_old_logs | Button | No | Admin only | Purge old webhook logs |

## Reconciliation Dashboard
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| reconciliation_status | Status Overview | Yes | N/A | Reconciliation status overview |
| matched_transactions | Metric Card | Yes | Number | Successfully matched transactions |
| unmatched_transactions | Alert Card | Yes | Number | Unmatched transactions |
| discrepancy_amount | Currency Display | Yes | SAR format | Total discrepancy amount |
| last_reconciliation | DateTime Display | Yes | Timestamp | Last reconciliation run |
| run_reconciliation | Primary Button | Yes | N/A | Start reconciliation process |
| reconciliation_report | Download Button | No | N/A | Download reconciliation report |

## Fee and Cost Analysis
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| gateway_fees | Fee Breakdown | Yes | Currency data | Gateway fees breakdown |
| total_fees_paid | Metric Card | Yes | SAR format | Total fees paid |
| fee_percentage | Percentage Display | Yes | Calculated | Average fee percentage |
| cost_comparison | Comparison Chart | Yes | Gateway comparison | Cost comparison between gateways |
| fee_trends | Trend Chart | Yes | Time series | Fee trends over time |
| cost_optimization | Suggestion Panel | No | N/A | Cost optimization suggestions |

## Security and Compliance
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| pci_compliance_status | Compliance Badge | Yes | Pass/Fail | PCI DSS compliance status |
| security_scan_results | Security Panel | Yes | Scan results | Latest security scan results |
| ssl_certificate_status | Certificate Display | Yes | Valid/Expired | SSL certificate status |
| encryption_status | Security Indicator | Yes | Enabled/Disabled | Data encryption status |
| audit_logs | Log Table | Yes | N/A | Security audit logs |
| security_alerts | Alert Panel | No | N/A | Security alerts and warnings |

## Gateway Testing Tools
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| test_payment_form | Form | Yes | N/A | Test payment processing |
| test_card_numbers | Card List | Yes | N/A | Test card numbers |
| simulation_scenarios | Scenario Selector | Yes | Test scenarios | Payment simulation scenarios |
| test_result_display | Result Panel | Yes | N/A | Test results display |
| performance_test | Button | No | N/A | Run performance tests |
| load_test_results | Chart Display | No | N/A | Load test results |

## Configuration Management
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| configuration_backup | Button | Yes | N/A | Backup current configuration |
| configuration_restore | File Upload | No | Config format | Restore from backup |
| environment_selector | Dropdown | Yes | Environment options | Select environment (prod/test) |
| configuration_diff | Diff Viewer | No | N/A | Compare configurations |
| apply_changes | Primary Button | Yes | Confirmation | Apply configuration changes |
| rollback_changes | Secondary Button | No | Confirmation | Rollback to previous config |

## Mobile Payment Interface

- **Touch-Optimized**: Large buttons for card input and payment confirmation
- **Biometric Auth**: Support for fingerprint and face ID authentication
- **Mobile Wallets**: Integration with Apple Pay, Google Pay, and STC Pay
- **QR Payments**: QR code-based payment options
- **Responsive Cards**: Mobile-optimized payment method cards
- **Offline Support**: Limited offline capability for payment caching