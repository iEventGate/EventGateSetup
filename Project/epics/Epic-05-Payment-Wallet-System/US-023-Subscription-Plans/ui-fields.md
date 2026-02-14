# US-023: Subscription Plans - UI Fields

## Subscription Plans Overview
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| plan_cards | Plan Cards Grid | Yes | N/A | Subscription plan display cards |
| plan_name | Text Display | Yes | Plan name | Plan tier name |
| plan_price_monthly | Currency Display | Yes | SAR format | Monthly price |
| plan_price_annual | Currency Display | Yes | SAR format | Annual price |
| annual_discount | Discount Badge | No | Percentage | Annual discount percentage |
| feature_list | Feature List | Yes | Feature items | Plan features list |
| current_plan_badge | Badge | No | Highlight current | Current plan indicator |
| select_plan_button | Primary Button | Yes | N/A | Plan selection button |
| compare_plans_button | Secondary Button | No | N/A | Compare all plans |

## Plan Selection and Signup
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| selected_plan | Plan Summary | Yes | N/A | Selected plan summary |
| billing_cycle | Radio Group | Yes | Monthly/Annual | Billing frequency selection |
| payment_method_selector | Payment Methods | Yes | Valid method | Payment method selection |
| add_payment_method | Button | No | N/A | Add new payment method |
| billing_address | Address Form | Yes | Valid address | Billing address |
| tax_calculation | Tax Display | Yes | Calculated | Tax amount display |
| total_amount | Currency Display | Yes | SAR format | Total amount due |
| terms_agreement | Checkbox | Yes | Must be checked | Terms and conditions |
| start_subscription | Primary Button | Yes | Form validation | Start subscription |

## Subscription Management Dashboard
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| current_subscription | Subscription Card | Yes | N/A | Current plan details |
| plan_status | Status Badge | Yes | Status colors | Subscription status |
| next_billing_date | Date Display | Yes | Date format | Next billing date |
| billing_amount | Currency Display | Yes | SAR format | Next billing amount |
| usage_overview | Usage Cards | Yes | N/A | Feature usage overview |
| manage_subscription | Button Group | Yes | N/A | Subscription management buttons |
| billing_history_link | Link | Yes | N/A | View billing history |
| download_invoice | Button | No | N/A | Download latest invoice |

## Usage Monitoring and Limits
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| feature_usage_chart | Progress Chart | Yes | Usage data | Feature usage visualization |
| events_created | Progress Bar | Yes | 0-limit range | Events created this period |
| applications_received | Progress Bar | Yes | 0-limit range | Applications received |
| storage_used | Progress Bar | Yes | 0-limit range | Storage space used |
| api_calls_made | Progress Bar | Yes | 0-limit range | API calls made |
| team_members_count | Counter | Yes | 0-limit range | Active team members |
| usage_alerts | Alert Panel | No | N/A | Usage limit alerts |
| upgrade_prompts | Upgrade Card | No | N/A | Upgrade recommendations |

## Plan Comparison Matrix
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| comparison_table | Comparison Matrix | Yes | N/A | Feature comparison table |
| feature_categories | Category Headers | Yes | N/A | Feature category groupings |
| feature_availability | Feature Icons | Yes | Available/Not Available | Feature availability indicators |
| feature_limits | Limit Display | Yes | Numeric limits | Feature usage limits |
| plan_recommendations | Recommendation Panel | No | N/A | Personalized recommendations |
| highlight_differences | Highlight Toggle | No | N/A | Highlight plan differences |
| contact_sales | Button | No | Enterprise only | Contact sales for enterprise |

## Billing and Payment Management
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| payment_methods | Payment Method Cards | Yes | N/A | Saved payment methods |
| default_payment_method | Badge | Yes | Default indicator | Default payment method |
| add_payment_method_button | Button | Yes | N/A | Add new payment method |
| billing_history | Transaction Table | Yes | N/A | Billing transaction history |
| invoice_date | Date Display | Yes | Date format | Invoice date |
| invoice_amount | Currency Display | Yes | SAR format | Invoice amount |
| invoice_status | Status Badge | Yes | Status colors | Payment status |
| download_invoice_button | Button | Yes | N/A | Download invoice |
| auto_renewal | Toggle Switch | Yes | Boolean | Auto-renewal setting |

## Plan Upgrade/Downgrade
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| upgrade_options | Plan Cards | Yes | Higher tiers only | Available upgrade options |
| immediate_upgrade | Radio Button | Yes | Default | Immediate upgrade |
| scheduled_upgrade | Radio Button | Yes | N/A | Scheduled upgrade |
| upgrade_date | Date Picker | No | Future date | Upgrade date selection |
| prorated_amount | Currency Display | Yes | Calculated | Prorated billing amount |
| feature_preview | Feature Panel | Yes | New features | Preview new features |
| confirm_upgrade | Primary Button | Yes | Confirmation | Confirm plan upgrade |
| downgrade_warning | Warning Panel | No | Data loss warning | Downgrade impact warning |

## Team and Enterprise Management
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| team_overview | Team Dashboard | Yes | N/A | Team subscription overview |
| seat_usage | Seat Counter | Yes | Used/Total format | Team seat usage |
| add_team_member | Button | Yes | Seat availability | Add team member |
| team_member_list | Member Table | Yes | N/A | Team member management |
| member_role | Role Dropdown | Yes | Role options | Team member role |
| member_permissions | Permission Matrix | Yes | Permission options | Member permissions |
| remove_member | Button | Yes | Confirmation | Remove team member |
| billing_contact | Contact Form | Yes | Valid contact | Billing contact info |

## Subscription Analytics
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| cost_analysis | Cost Chart | Yes | Financial data | Subscription cost analysis |
| roi_metrics | ROI Dashboard | Yes | Calculated metrics | Return on investment |
| usage_trends | Trend Charts | Yes | Historical data | Usage trend analysis |
| feature_utilization | Utilization Chart | Yes | Usage data | Feature utilization rates |
| optimization_suggestions | Suggestion Panel | No | N/A | Cost optimization suggestions |
| plan_efficiency | Efficiency Score | Yes | 0-100% | Plan efficiency rating |
| export_analytics | Button | No | N/A | Export analytics data |

## Subscription Notifications
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| notification_preferences | Preference Panel | Yes | N/A | Notification preferences |
| billing_reminders | Toggle Switch | Yes | Boolean | Billing reminder notifications |
| usage_alerts | Toggle Switch | Yes | Boolean | Usage limit alerts |
| plan_recommendations | Toggle Switch | No | Boolean | Plan recommendation alerts |
| feature_announcements | Toggle Switch | No | Boolean | New feature announcements |
| notification_frequency | Dropdown | Yes | Frequency options | Notification frequency |
| notification_channels | Checkbox Group | Yes | Channel options | Notification delivery channels |

## Cancellation and Retention
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| cancellation_reason | Dropdown | Yes | Reason options | Cancellation reason |
| cancellation_feedback | Textarea | No | Max 500 characters | Detailed feedback |
| retention_offers | Offer Cards | No | N/A | Retention offers |
| pause_subscription | Option Card | No | N/A | Temporary pause option |
| downgrade_alternative | Option Card | No | N/A | Downgrade alternative |
| effective_date | Date Display | Yes | End of billing cycle | Cancellation effective date |
| data_retention_policy | Info Panel | Yes | N/A | Data retention information |
| confirm_cancellation | Primary Button | Yes | Double confirmation | Confirm cancellation |

## Admin Subscription Management
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| subscription_overview | Admin Dashboard | Yes | N/A | Subscription management overview |
| active_subscriptions | Metric Card | Yes | Number | Active subscriptions count |
| revenue_metrics | Revenue Dashboard | Yes | Financial data | Revenue analytics |
| churn_analysis | Churn Chart | Yes | Churn data | Customer churn analysis |
| plan_performance | Performance Chart | Yes | Plan metrics | Plan performance comparison |
| customer_search | Search Input | Yes | Search filters | Customer subscription search |
| bulk_operations | Bulk Action Menu | No | Admin only | Bulk subscription operations |

## Trial and Freemium Management
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| trial_status | Trial Banner | Yes | Trial info | Trial period status |
| trial_days_remaining | Countdown | Yes | Days remaining | Trial countdown |
| trial_limitations | Limitation Panel | Yes | N/A | Trial feature limitations |
| upgrade_to_paid | CTA Button | Yes | Prominent | Upgrade to paid plan |
| trial_usage | Usage Overview | Yes | Trial usage data | Trial period usage |
| conversion_incentives | Incentive Cards | No | N/A | Trial conversion incentives |

## Mobile Responsive Features

- **Swipeable Plan Cards**: Horizontal swipe through plan options
- **Collapsible Sections**: Expandable feature lists and details
- **Touch-Friendly Controls**: Large buttons and touch targets
- **Mobile Payment**: Optimized mobile payment flows
- **Usage Widgets**: Compact usage monitoring widgets
- **Quick Actions**: Mobile-specific quick action menus