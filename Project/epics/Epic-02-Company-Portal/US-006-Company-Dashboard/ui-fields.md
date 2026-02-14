# UI Fields: Company Dashboard

## Dashboard Header

### Company Information Bar
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| company_name | string | Display | Read-only | Current company | Header left | - |
| verification_badge | enum | Display | [Tier1, Tier2, Tier3] | Current tier | Header left | - |
| account_status | enum | Display | [Active, Suspended, etc.] | Current status | Header left | - |
| profile_completion | number | Display | 0-100% | Calculated | Header right | - |
| notifications_count | number | Display | Unread count | Calculated | Header right | - |

### Quick Action Buttons
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| create_event_btn | button | Action | - | - | Header right | - |
| search_vendors_btn | button | Action | - | - | Header right | - |
| view_applications_btn | button | Action | - | - | Header right | - |

## Key Metrics Cards

### Event Statistics Card
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| total_events | number | Display | Read-only | Calculated | Metrics row 1 | - |
| active_events | number | Display | Read-only | Calculated | Metrics row 1 | - |
| total_applications | number | Display | Read-only | Calculated | Metrics row 1 | - |
| pending_reviews | number | Display | Read-only | Calculated | Metrics row 1 | - |

### Financial Overview Card
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| current_plan | string | Display | Read-only | Current subscription | Metrics row 2 | - |
| monthly_spend | currency | Display | SAR format | Calculated | Metrics row 2 | - |
| remaining_credits | currency | Display | SAR format | Calculated | Metrics row 2 | - |
| next_billing_date | date | Display | Read-only | Next bill date | Metrics row 2 | - |

## Recent Events Section

### Events List Table
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| event_title | string | Display | Clickable link | - | Table column 1 | - |
| event_status | enum | Display | Status badge | [Draft, Active, Closed] | Table column 2 | - |
| application_count | number | Display | Clickable number | Calculated | Table column 3 | - |
| deadline | date | Display | Formatted date | - | Table column 4 | - |
| actions | buttons | Action | View/Edit/Close | - | Table column 5 | - |

## Recent Applications Section

### Applications Summary Table
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| vendor_name | string | Display | Clickable link | - | Table column 1 | - |
| event_title | string | Display | Clickable link | - | Table column 2 | - |
| application_date | datetime | Display | Formatted date | - | Table column 3 | - |
| vendor_rating | number | Display | Star rating | 0-5 | Table column 4 | - |
| application_status | enum | Display | Status badge | [New, Reviewed, Shortlisted] | Table column 5 | - |
| review_actions | buttons | Action | View/Approve/Reject | - | Table column 6 | - |

## Analytics Charts Section

### Performance Charts
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| applications_trend_chart | chart | Display | Line chart data | Last 6 months | Analytics section | "No data available" |
| event_success_rate_chart | chart | Display | Donut chart | Percentage data | Analytics section | "Insufficient data" |
| vendor_engagement_chart | chart | Display | Bar chart | Engagement metrics | Analytics section | "No events yet" |
| cost_analysis_chart | chart | Display | Line chart | Financial data | Analytics section | "No billing data" |

## Notifications Panel

### Notification List
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| notification_type | enum | Display | [Info, Warning, Action] | - | Notification item | - |
| notification_title | string | Display | Read-only | - | Notification item | - |
| notification_message | text | Display | Read-only | - | Notification item | - |
| notification_date | datetime | Display | Relative time | - | Notification item | - |
| notification_actions | buttons | Action | Action buttons | - | Notification item | - |
| mark_read_btn | button | Action | - | - | Notification item | - |

## Filter and Search Controls

### Dashboard Filters
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| date_range_filter | daterange | No | Valid date range | Last 30 days | Filter bar | "Invalid date range" |
| event_status_filter | multi-select | No | Status options | All | Filter bar | - |
| application_status_filter | multi-select | No | Application statuses | All | Filter bar | - |
| search_query | string | No | Max 100 chars | - | Filter bar | - |
| export_data_btn | button | Action | - | - | Filter bar | - |

## Dynamic Behavior
- Real-time updates for new applications and status changes
- Responsive layout adjusting for mobile and tablet
- Progressive loading for large data sets
- Auto-refresh every 5 minutes for critical data
- Contextual help tooltips for complex metrics
- Keyboard shortcuts for power users
- Export functionality for all data tables