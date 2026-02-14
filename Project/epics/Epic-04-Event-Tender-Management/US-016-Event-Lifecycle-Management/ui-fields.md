# US-016: Event Lifecycle Management - UI Fields

## Lifecycle Dashboard Header
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| event_title | Text Display | Yes | N/A | Event name and identifier |
| current_status | Status Badge | Yes | Predefined statuses | Current lifecycle phase |
| progress_percentage | Progress Bar | Yes | 0-100% | Overall completion percentage |
| days_remaining | Numeric Display | Yes | Calculated value | Days until event deadline |
| last_updated | DateTime Display | Yes | Timestamp format | Last modification time |
| assigned_manager | User Display | Yes | Active user | Primary event manager |

## Event Status Management
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| status_selector | Dropdown | Yes | Workflow-based options | Status transition selector |
| status_change_reason | Text Area | No | Max 500 chars | Reason for status change |
| notify_stakeholders | Multi-checkbox | No | Active stakeholders | Users to notify of change |
| effective_date | Date Picker | Yes | Current or future date | When status change takes effect |
| update_status_button | Primary Button | Yes | N/A | Confirm status change |

## Phase Management Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| phase_timeline | Timeline Component | Yes | N/A | Visual phase progression |
| phase_name | Text Input | Yes | Max 100 chars | Name of lifecycle phase |
| phase_description | Text Area | No | Max 1000 chars | Phase details and requirements |
| phase_start_date | Date Picker | Yes | Logical sequence | Phase start date |
| phase_end_date | Date Picker | Yes | After start date | Phase completion deadline |
| phase_owner | User Selector | Yes | Company users | Phase responsible person |
| phase_status | Status Indicator | Yes | Auto-calculated | Current phase status |
| phase_dependencies | Multi-select | No | Other phases | Prerequisite phases |
| add_phase_button | Secondary Button | Yes | N/A | Add new phase |
| edit_phase_button | Icon Button | Yes | N/A | Modify existing phase |
| delete_phase_button | Icon Button | Yes | Confirmation required | Remove phase |

## Milestone Tracking
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| milestone_list | Table Component | Yes | N/A | List of event milestones |
| milestone_name | Text Input | Yes | Max 150 chars | Milestone description |
| milestone_date | Date Picker | Yes | Within event timeline | Milestone target date |
| milestone_type | Single Select | Yes | Predefined types | Type of milestone |
| completion_status | Checkbox | No | N/A | Milestone completion indicator |
| completion_notes | Text Area | No | Max 500 chars | Notes about milestone completion |
| milestone_owner | User Selector | Yes | Company users | Responsible team member |
| add_milestone_button | Secondary Button | Yes | N/A | Add new milestone |

## Event Activities Log
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| activity_feed | List Component | Yes | N/A | Chronological activity list |
| activity_type | Icon + Text | Yes | Predefined types | Type of activity |
| activity_description | Text Display | Yes | N/A | Activity details |
| activity_timestamp | DateTime Display | Yes | ISO format | When activity occurred |
| activity_user | User Link | Yes | N/A | User who performed activity |
| activity_details_link | Link | No | N/A | Link to detailed view |
| filter_activities | Multi-select Filter | No | Activity types | Filter by activity type |
| export_log_button | Button | No | N/A | Export activity log |

## Stakeholder Management
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| stakeholder_list | Card List | Yes | N/A | Event stakeholders |
| stakeholder_name | Text Display | Yes | N/A | Stakeholder name |
| stakeholder_role | Badge | Yes | Predefined roles | Role in event |
| stakeholder_permissions | Permission Matrix | Yes | Role-based | Access permissions |
| stakeholder_contact | Contact Info | Yes | Email/Phone | Contact information |
| notification_preferences | Checkbox List | No | Notification types | Communication preferences |
| add_stakeholder_button | Secondary Button | Yes | N/A | Add new stakeholder |
| edit_permissions_button | Icon Button | Yes | N/A | Modify permissions |

## Document and Asset Tracking
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| document_library | File Browser | Yes | N/A | Event-related documents |
| document_category | Categorized Tabs | Yes | Predefined categories | Document organization |
| document_version | Version Display | Yes | Semantic versioning | Document version |
| document_status | Status Badge | Yes | Draft/Review/Approved | Document approval status |
| upload_document_button | Primary Button | Yes | N/A | Upload new document |
| document_approval_workflow | Workflow Display | No | N/A | Approval process status |

## Communication Center
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| message_thread | Chat Component | Yes | N/A | Event-related communications |
| announcement_board | Announcement List | Yes | N/A | Important event announcements |
| vendor_qa_section | Q&A Component | No | N/A | Vendor questions and answers |
| send_announcement_button | Primary Button | Yes | N/A | Create new announcement |
| message_input | Rich Text Editor | No | Max 2000 chars | Message composition |
| message_recipients | Multi-select | No | Stakeholders | Message recipients |

## Analytics and Reporting
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| lifecycle_metrics | Dashboard Cards | Yes | N/A | Key performance indicators |
| time_per_phase_chart | Bar Chart | Yes | N/A | Phase duration analysis |
| bottleneck_analysis | Heat Map | No | N/A | Process bottleneck identification |
| completion_rate | Percentage Display | Yes | Calculated | Event completion rate |
| export_report_button | Secondary Button | No | N/A | Export analytics report |
| date_range_selector | Date Range Picker | No | Valid date range | Report date range |

## Event Closure Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| closure_checklist | Checklist Component | Yes | N/A | Event closure requirements |
| final_report_upload | File Upload | No | PDF format | Final event report |
| lessons_learned | Text Area | No | Max 2000 chars | Project lessons learned |
| stakeholder_feedback | Rating Component | No | 1-5 stars | Stakeholder satisfaction |
| archive_event_button | Warning Button | Yes | Confirmation required | Archive completed event |
| closure_summary | Rich Text Display | Yes | N/A | Event closure summary |

## Mobile Responsive Features

- **Timeline View**: Horizontal scrollable timeline on mobile
- **Phase Cards**: Collapsible card layout for phases
- **Quick Actions**: Floating action button for common tasks
- **Status Updates**: Simplified status change interface
- **Notifications**: Mobile-optimized notification system