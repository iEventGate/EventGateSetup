# US-029: Financial Management - UI Fields

## Financial Dashboard Overview

### Key Financial Metrics Panel
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| total_revenue_today | Currency Display | Format: SAR #,###,###.## | Daily revenue |
| total_revenue_month | Currency Display | Format: SAR #,###,###.## | Monthly revenue |
| total_commission_earned | Currency Display | Format: SAR #,###,###.## | Platform commission |
| active_subscriptions | Number Display | Min: 0 | Current subscriptions |
| pending_payments | Currency Display | Format: SAR #,###,###.## | Awaiting processing |
| total_refunds_processed | Currency Display | Format: SAR #,###,###.## | Refund amount |
| payment_success_rate | Percentage Display | Format: ##.##% | Success rate |
| average_transaction_value | Currency Display | Format: SAR #,###.## | Average transaction |

### Revenue Trend Visualization
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| revenue_chart_period | Dropdown | Daily/Weekly/Monthly/Yearly | Time period |
| revenue_line_chart | Line Chart | - | Revenue trends |
| commission_area_chart | Area Chart | - | Commission trends |
| payment_method_pie_chart | Pie Chart | - | Payment method breakdown |
| subscription_growth_chart | Bar Chart | - | Subscription growth |

## Commission Management Section

### Commission Configuration
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| user_tier | Dropdown | Bronze/Silver/Gold/Platinum | User tier |
| event_category | Dropdown | Event categories list | Category selection |
| commission_rate | Decimal Input | Range: 0-50% | Commission percentage |
| minimum_commission | Currency Input | Min: SAR 0 | Minimum amount |
| maximum_commission | Currency Input | Max: SAR 100,000 | Maximum amount |
| effective_date | Date Picker | Min: today | Start date |
| expiration_date | Date Picker | Min: effective_date | End date |

### Commission Processing Queue
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| commission_queue_filters | Multi-select | Pending/Processed/Failed | Status filter |
| date_range_filter | Date Range Picker | Max: today | Date filter |
| amount_range_filter | Currency Range | Min: SAR 0 | Amount filter |
| user_search | Text Input | Max: 100 chars | User search |
| batch_selection | Checkbox Group | Multiple items | Bulk selection |
| process_selected | Button | - | Bulk processing |

### Commission Details Table
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| commission_id | Text Display | - | Unique identifier |
| user_name | Link Display | - | User profile link |
| event_title | Link Display | - | Event details link |
| transaction_amount | Currency Display | Format: SAR #,###.## | Original amount |
| commission_rate_applied | Percentage Display | Format: ##.##% | Rate used |
| commission_amount | Currency Display | Format: SAR #,###.## | Commission earned |
| processing_status | Status Badge | Pending/Processed/Failed | Current status |
| processing_date | Date Display | - | Processing timestamp |
| payment_method | Badge | Bank/Wallet/Check | Payment method |

## Payment Processing Section

### Payment Overview Dashboard
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| total_transactions_today | Number Display | Min: 0 | Daily transactions |
| payment_volume_today | Currency Display | Format: SAR #,###,###.## | Daily volume |
| successful_payments | Number Display | Min: 0 | Success count |
| failed_payments | Number Display | Min: 0 | Failed count |
| pending_payments | Number Display | Min: 0 | Processing count |
| average_processing_time | Duration Display | Format: MM:SS | Processing time |

### Payment Method Performance
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| moyasar_status | Status Indicator | Online/Offline/Maintenance | Gateway status |
| moyasar_success_rate | Percentage Display | Format: ##.##% | Success rate |
| moyasar_avg_time | Duration Display | Format: SS.sss | Response time |
| bank_transfer_status | Status Indicator | Online/Offline/Maintenance | Bank status |
| bank_transfer_success_rate | Percentage Display | Format: ##.##% | Success rate |
| wallet_payment_status | Status Indicator | Online/Offline/Maintenance | Wallet status |
| wallet_success_rate | Percentage Display | Format: ##.##% | Success rate |

### Failed Payment Analysis
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| failure_reason_chart | Bar Chart | - | Failure reasons |
| retry_success_rate | Percentage Display | Format: ##.##% | Retry success |
| failed_payment_filters | Multi-select | Reason codes | Filter options |
| auto_retry_enabled | Checkbox | Boolean | Auto-retry setting |
| retry_attempts_limit | Number Input | Range: 1-5 | Max retry attempts |
| retry_interval_minutes | Number Input | Range: 5-1440 | Retry interval |

## Refund Management Section

### Refund Processing Queue
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| refund_request_id | Text Display | - | Unique identifier |
| original_transaction_id | Link Display | - | Original transaction |
| refund_amount | Currency Display | Format: SAR #,###.## | Refund amount |
| refund_reason | Text Display | - | Reason for refund |
| requested_by | Text Display | - | Requester name |
| requested_date | Date Display | - | Request timestamp |
| processing_status | Status Badge | Pending/Approved/Rejected/Processed | Status |
| estimated_completion | Date Display | - | Expected completion |

### Refund Approval Interface
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| refund_decision | Radio Group | Approve/Reject/Investigate | Decision |
| approval_reason | Textarea | Max: 500 chars | Approval reason |
| rejection_reason | Dropdown | Predefined reasons | Rejection reason |
| partial_refund_amount | Currency Input | Max: original amount | Partial amount |
| processing_priority | Dropdown | High/Medium/Low | Priority level |
| notify_customer | Checkbox | Boolean | Send notification |
| internal_notes | Textarea | Max: 1000 chars | Admin notes |

## Subscription Management Section

### Subscription Plans Dashboard
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| plan_name | Text Display | - | Subscription plan |
| plan_type | Badge | Monthly/Annual/Custom | Billing type |
| plan_price | Currency Display | Format: SAR #,###.## | Plan price |
| active_subscribers | Number Display | Min: 0 | Current subscribers |
| monthly_revenue | Currency Display | Format: SAR #,###,###.## | Plan revenue |
| churn_rate | Percentage Display | Format: ##.##% | Cancellation rate |
| average_lifetime | Duration Display | Format: ## months | Avg subscription life |

### Subscription Analytics
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| new_subscriptions_chart | Line Chart | - | New subscriptions |
| cancellation_trend_chart | Line Chart | - | Cancellation trends |
| upgrade_downgrade_chart | Bar Chart | - | Plan changes |
| revenue_by_plan_chart | Pie Chart | - | Revenue breakdown |
| subscription_duration_chart | Histogram | - | Duration distribution |

### Subscription Operations
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| subscriber_search | Text Input | Max: 100 chars | Find subscriber |
| subscription_status_filter | Multi-select | Active/Cancelled/Expired | Status filter |
| plan_filter | Multi-select | All plans | Plan filter |
| bulk_operations | Dropdown | Cancel/Upgrade/Downgrade | Bulk actions |
| subscription_alerts | List Display | - | Expiry alerts |

## Financial Compliance Section

### SAMA Compliance Dashboard
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| sama_reporting_status | Status Indicator | Compliant/Warning/Non-compliant | Status |
| last_sama_submission | Date Display | - | Last report date |
| next_sama_deadline | Date Display | - | Next deadline |
| sama_report_generation | Button | - | Generate report |
| sama_compliance_score | Progress Bar | Range: 0-100% | Compliance score |
| regulatory_capital_ratio | Percentage Display | Format: ##.##% | Capital ratio |

### ZATCA Tax Reporting
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| zatca_integration_status | Status Indicator | Connected/Disconnected/Error | Connection status |
| last_tax_submission | Date Display | - | Last submission |
| pending_tax_invoices | Number Display | Min: 0 | Pending invoices |
| vat_collection_total | Currency Display | Format: SAR #,###,###.## | VAT collected |
| zatca_compliance_rate | Percentage Display | Format: ##.##% | Compliance rate |
| generate_tax_report | Button | - | Generate report |

### Financial Audit Trail
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| audit_trail_search | Text Input | Max: 200 chars | Search criteria |
| transaction_type_filter | Multi-select | Payment/Refund/Commission | Transaction filter |
| date_range_audit | Date Range Picker | Max: today | Date range |
| amount_range_audit | Currency Range | Min: SAR 0 | Amount range |
| export_audit_data | Button | - | Export data |

## Wallet Management Section

### Wallet Overview
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| total_wallet_balance | Currency Display | Format: SAR #,###,###.## | Total balance |
| active_wallets | Number Display | Min: 0 | Active wallets |
| wallet_transactions_today | Number Display | Min: 0 | Daily transactions |
| average_wallet_balance | Currency Display | Format: SAR #,###.## | Average balance |
| wallet_top_ups | Currency Display | Format: SAR #,###.## | Daily top-ups |
| wallet_withdrawals | Currency Display | Format: SAR #,###.## | Daily withdrawals |

### Wallet Operations
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| wallet_user_search | Text Input | Max: 100 chars | Find wallet |
| wallet_balance_filter | Currency Range | Min: SAR 0 | Balance filter |
| wallet_status_filter | Multi-select | Active/Frozen/Suspended | Status filter |
| bulk_wallet_operations | Dropdown | Freeze/Unfreeze/Adjust | Bulk actions |
| wallet_transaction_history | Data Table | - | Transaction list |

## Financial Reporting Section

### Report Generation
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| report_type | Dropdown | Revenue/Commission/Tax/Audit | Report type |
| report_period | Dropdown | Daily/Weekly/Monthly/Quarterly | Period |
| custom_date_range | Date Range Picker | Max: today | Custom range |
| report_format | Radio Group | PDF/Excel/CSV | Output format |
| include_charts | Checkbox | Boolean | Include visuals |
| email_recipients | Email List | Valid emails | Distribution |
| schedule_report | Checkbox | Boolean | Recurring report |
| generate_report | Button | - | Create report |

### Financial KPIs
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| revenue_growth_rate | Percentage Display | Format: +/-##.##% | Growth rate |
| profit_margin | Percentage Display | Format: ##.##% | Profit margin |
| customer_acquisition_cost | Currency Display | Format: SAR #,###.## | CAC |
| customer_lifetime_value | Currency Display | Format: SAR #,###.## | CLV |
| monthly_recurring_revenue | Currency Display | Format: SAR #,###,###.## | MRR |
| annual_recurring_revenue | Currency Display | Format: SAR #,###,###.## | ARR |

## Responsive Design

### Mobile Breakpoints
- **Mobile (320-768px)**: Single column cards, simplified charts
- **Tablet (768-1024px)**: Two-column layout with condensed tables
- **Desktop (1024px+)**: Full dashboard with all financial panels

### Touch Optimizations
- Large touch targets for financial controls
- Swipe gestures for transaction navigation
- Pinch-to-zoom for detailed charts
- Touch-friendly form controls for mobile entry