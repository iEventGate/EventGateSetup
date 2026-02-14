# US-011: Vendor Dashboard - UI Fields

## Dashboard Layout Structure

### Header Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| welcome_message | Text Display | Yes | N/A | "Welcome back, [Vendor Name]" |
| notification_badge | Badge | No | Numeric (0-999) | Red badge showing unread notifications |
| profile_avatar | Image | No | Image file types | Vendor profile picture or default avatar |
| logout_button | Button | Yes | N/A | Secure logout functionality |

### Metrics Overview Cards
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| total_applications | Numeric Display | Yes | Non-negative integer | Total applications submitted |
| active_applications | Numeric Display | Yes | Non-negative integer | Currently pending applications |
| wallet_balance | Currency Display | Yes | Decimal (2 places) | Current wallet balance in SAR |
| success_rate | Percentage Display | Yes | 0-100% | Application success rate |
| vendor_rating | Rating Display | Yes | 1-5 stars | Average vendor rating |

### Recent Activities Widget
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| activity_list | List Component | Yes | Max 10 items | Recent vendor activities |
| activity_type | Icon + Text | Yes | Predefined types | Activity category (submission, award, etc.) |
| activity_description | Text | Yes | Max 200 chars | Brief activity description |
| activity_timestamp | DateTime | Yes | ISO 8601 format | When activity occurred |
| view_all_button | Link Button | Yes | N/A | Link to full activity log |

### Active Applications Widget
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| application_cards | Card List | Yes | Max 6 visible | Active application previews |
| event_title | Text Link | Yes | Max 100 chars | Clickable event name |
| application_status | Status Badge | Yes | Predefined statuses | Current application status |
| submission_date | Date | Yes | DD/MM/YYYY | When application was submitted |
| deadline_date | Date | Yes | DD/MM/YYYY | Application deadline |
| view_details_button | Button | Yes | N/A | Link to full application |

### Financial Overview Widget
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| current_balance | Currency | Yes | SAR format | Available wallet balance |
| pending_payments | Currency | Yes | SAR format | Payments being processed |
| monthly_earnings | Currency | Yes | SAR format | Current month earnings |
| recent_transactions | List | Yes | Max 5 items | Latest financial transactions |
| view_wallet_button | Button | Yes | N/A | Link to full wallet page |

### Quick Actions Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| browse_events_button | Primary Button | Yes | N/A | Navigate to event discovery |
| submit_application_button | Secondary Button | Yes | N/A | Quick application submission |
| view_profile_button | Secondary Button | Yes | N/A | Edit vendor profile |
| contact_support_button | Link Button | Yes | N/A | Customer support access |

### Performance Charts
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| application_trend_chart | Line Chart | Yes | 6 month data | Application submission trends |
| success_rate_chart | Donut Chart | Yes | Percentage data | Success vs failure ratio |
| earnings_chart | Bar Chart | Yes | 12 month data | Monthly earnings visualization |

## Responsive Breakpoints

- **Desktop (1200px+)**: 4-column grid layout
- **Tablet (768px-1199px)**: 2-column grid layout
- **Mobile (320px-767px)**: Single column stack layout