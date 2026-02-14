# US-014: Application Tracking - UI Fields

## Application Dashboard Header
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| page_title | Text Display | Yes | N/A | "My Applications" page header |
| total_applications | Counter Display | Yes | N/A | Total number of applications |
| active_applications | Counter Display | Yes | N/A | Applications under review |
| pending_applications | Counter Display | Yes | N/A | Draft applications |
| completed_applications | Counter Display | Yes | N/A | Finalized applications |
| success_rate | Percentage Display | Yes | Calculated | Application success percentage |

## Application Filters and Search
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| search_applications | Search Input | Yes | Max 200 chars | Search by event name or company |
| status_filter | Multi-select Dropdown | No | Application statuses | Filter by application status |
| date_filter | Date Range Picker | No | Valid date range | Filter by submission date |
| company_filter | Multi-select | No | Applied companies | Filter by company |
| category_filter | Multi-select | No | Event categories | Filter by event category |
| sort_dropdown | Single Select | Yes | Date, Status, Company | Sort applications |
| view_toggle | Toggle Buttons | Yes | List/Grid view | Display format toggle |
| clear_filters | Button | Yes | N/A | Reset all filters |

## Application Card/Row Display
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| application_id | Text Display | Yes | Reference format | Application reference number |
| event_title | Text Link | Yes | Clickable | Event name with link |
| company_name | Text Display | Yes | N/A | Company name |
| company_logo | Image | No | Small format | Company logo thumbnail |
| submission_date | Date Display | Yes | DD/MM/YYYY | Date application submitted |
| application_status | Status Badge | Yes | Color-coded | Current application status |
| deadline_date | Date Display | Yes | DD/MM/YYYY | Event deadline |
| urgency_indicator | Color Indicator | Yes | Visual priority | Time urgency indicator |
| last_updated | Relative Time | Yes | "X hours ago" | Last status update |
| view_details_button | Button | Yes | N/A | View full application |
| edit_draft_button | Button | No | Draft status only | Edit draft application |
| withdraw_button | Button | No | Submitted only | Withdraw application |

## Application Detail View
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| application_header | Header Section | Yes | N/A | Application summary header |
| event_details_section | Info Panel | Yes | N/A | Event information display |
| submission_summary | Summary Panel | Yes | N/A | Application submission overview |
| documents_section | Document List | Yes | N/A | Uploaded documents |
| status_timeline | Timeline Component | Yes | N/A | Status progression timeline |
| feedback_section | Text Display | No | N/A | Company feedback if available |
| notes_section | Text Area | No | Max 2000 chars | Personal application notes |
| download_application | Button | Yes | PDF format | Download application copy |

## Status Timeline Component
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| timeline_events | Timeline List | Yes | N/A | Chronological status events |
| status_icon | Status Icon | Yes | Color-coded | Visual status indicator |
| status_title | Text Display | Yes | N/A | Status name |
| status_date | DateTime Display | Yes | Full timestamp | When status changed |
| status_description | Text Display | No | N/A | Status change description |
| next_expected_step | Text Display | No | N/A | Expected next step |
| estimated_timeline | Text Display | No | N/A | Estimated completion time |

## Notification Settings
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| email_notifications | Checkbox | Yes | N/A | Enable email updates |
| sms_notifications | Checkbox | Yes | N/A | Enable SMS updates |
| push_notifications | Checkbox | Yes | N/A | Enable push notifications |
| status_change_alerts | Checkbox | Yes | N/A | Alert on status changes |
| deadline_reminders | Checkbox | Yes | N/A | Deadline reminder alerts |
| frequency_setting | Dropdown | Yes | Options | Notification frequency |

## Mobile Responsive Features

- **Card Layout**: Stack layout for mobile devices
- **Swipe Actions**: Swipe gestures for quick actions
- **Compact Timeline**: Collapsed timeline view
- **Touch Filters**: Touch-optimized filter interface
- **Quick Status**: One-tap status checking