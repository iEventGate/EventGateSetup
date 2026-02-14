# US-030: Dispute Resolution - UI Fields

## Dispute Management Dashboard

### Dashboard Overview Panel
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| active_disputes | Number Display | Min: 0 | Current active cases |
| overdue_cases | Number Badge | Min: 0 | Past SLA deadline |
| resolved_today | Number Display | Min: 0 | Today's resolutions |
| average_resolution_time | Duration Display | Format: ## days | Average time |
| satisfaction_score | Percentage Display | Range: 0-100% | Customer satisfaction |
| pending_appeals | Number Badge | Min: 0 | Appeal cases |

### Case Priority and Status Indicators
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| high_priority_count | Number Badge | Min: 0 | Urgent cases |
| medium_priority_count | Number Display | Min: 0 | Standard cases |
| low_priority_count | Number Display | Min: 0 | Low priority |
| legal_escalation_count | Number Badge | Min: 0 | Legal involvement |
| regulatory_cases | Number Badge | Min: 0 | Regulatory disputes |

### Case Filtering and Search
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| case_search | Text Input | Max: 100 chars | Search cases |
| dispute_type_filter | Multi-select | Predefined types | Category filter |
| status_filter | Multi-select | Active/Resolved/Appealed | Status filter |
| priority_filter | Multi-select | High/Medium/Low | Priority filter |
| assigned_officer | Dropdown | Officer list | Assignment filter |
| date_range_filter | Date Range Picker | Max: today | Date filter |
| amount_range_filter | Currency Range | Min: SAR 0 | Dispute value |

## Dispute Case Details Section

### Case Information Panel
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| case_number | Text Display | - | Unique case ID |
| case_title | Text Display | - | Dispute title |
| dispute_category | Badge | Predefined categories | Dispute type |
| dispute_subcategory | Badge | Subcategories | Specific type |
| case_priority | Status Badge | High/Medium/Low | Priority level |
| case_status | Status Badge | Open/InProgress/Resolved | Current status |
| submission_date | Date Display | - | Case creation date |
| target_resolution_date | Date Display | - | SLA deadline |
| actual_resolution_date | Date Display | - | Resolution date |
| assigned_officer | Text Display + Avatar | - | Case officer |

### Parties Involved
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| complainant_name | Text Display | - | Primary complainant |
| complainant_type | Badge | Individual/Company | User type |
| complainant_contact | Contact Display | Email + Phone | Contact info |
| respondent_name | Text Display | - | Other party |
| respondent_type | Badge | Individual/Company | User type |
| respondent_contact | Contact Display | Email + Phone | Contact info |
| additional_parties | List Display | - | Other involved parties |

### Dispute Details
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| dispute_description | Rich Text Display | - | Full description |
| dispute_amount | Currency Display | Format: SAR #,###,###.## | Financial impact |
| transaction_reference | Link Display | - | Related transaction |
| event_reference | Link Display | - | Related event |
| dispute_timeline | Timeline Component | - | Chronological events |
| case_tags | Tag Display | - | Case categorization |

## Evidence and Documentation

### Evidence Upload Interface
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| evidence_type | Dropdown | Document/Image/Video/Audio | Evidence type |
| evidence_title | Text Input | Max: 200 chars | Evidence title |
| evidence_description | Textarea | Max: 500 chars | Description |
| file_upload | File Upload | PDF/JPG/PNG/MP4/MP3 | File upload |
| evidence_date | Date Picker | Max: today | Evidence date |
| submitted_by | Dropdown | Complainant/Respondent/Admin | Submitter |
| is_confidential | Checkbox | Boolean | Confidential flag |

### Evidence Management Table
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| evidence_id | Text Display | - | Evidence identifier |
| evidence_title | Link Display | - | Clickable title |
| evidence_type | Badge | Document/Image/Video/Audio | Type indicator |
| file_size | Text Display | Format: ## MB | File size |
| upload_date | Date Display | - | Upload timestamp |
| uploaded_by | Text Display | - | Uploader name |
| verification_status | Status Badge | Verified/Pending/Invalid | Verification |
| download_link | Button | - | Download file |

### Document Annotation Tools
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| annotation_tool | Toolbar | Highlight/Comment/Arrow | Annotation type |
| annotation_color | Color Picker | Standard colors | Visual coding |
| annotation_text | Textarea | Max: 300 chars | Annotation note |
| annotation_visibility | Radio Group | Public/Internal/Private | Visibility level |
| save_annotation | Button | - | Save annotation |

## Communication and Mediation

### Communication Panel
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| message_recipient | Multi-select | All parties | Recipients |
| message_subject | Text Input | Max: 200 chars | Message subject |
| message_body | Rich Text Editor | Max: 2000 chars | Message content |
| message_priority | Dropdown | High/Medium/Low | Message priority |
| include_translation | Checkbox | Boolean | Auto-translate |
| attach_documents | File Upload | Multiple files | Attachments |
| send_message | Button | - | Send message |

### Communication History
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| message_timestamp | DateTime Display | - | Message time |
| sender_name | Text Display | - | Sender |
| recipient_list | Text Display | - | Recipients |
| message_subject | Text Display | - | Subject line |
| message_preview | Expandable Text | - | Content preview |
| message_status | Status Badge | Sent/Delivered/Read | Delivery status |
| attachments_count | Number Display | Min: 0 | Attachment count |

### Mediation Scheduling
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| session_type | Dropdown | Virtual/Physical/Phone | Meeting type |
| session_date | Date Picker | Min: tomorrow | Session date |
| session_time | Time Picker | Business hours | Session time |
| session_duration | Dropdown | 30m/60m/90m/120m | Duration |
| participants | Multi-select | All parties + mediator | Attendees |
| meeting_location | Text Input | Max: 200 chars | Location |
| video_conference_link | URL Display | Auto-generated | Virtual meeting |
| session_agenda | Textarea | Max: 1000 chars | Agenda |

## Decision and Resolution

### Resolution Decision Interface
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| resolution_type | Radio Group | Favor Complainant/Favor Respondent/Compromise/Dismiss | Decision type |
| resolution_summary | Textarea | Max: 500 chars | Brief summary |
| detailed_reasoning | Rich Text Editor | Max: 3000 chars | Full reasoning |
| legal_basis | Textarea | Max: 1000 chars | Legal justification |
| remedial_actions | Checkbox Group | Predefined actions | Required actions |
| implementation_deadline | Date Picker | Min: today | Action deadline |
| monitoring_required | Checkbox | Boolean | Follow-up needed |

### Financial Settlement
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| settlement_amount | Currency Input | Min: SAR 0 | Settlement amount |
| settlement_currency | Dropdown | SAR/USD/EUR | Currency |
| payment_recipient | Dropdown | Party selection | Who receives |
| payment_source | Dropdown | Platform/Other party | Payment source |
| processing_fee | Currency Input | Min: SAR 0 | Admin fee |
| payment_method | Dropdown | Bank/Wallet/Check | Payment method |
| payment_timeline | Date Range | Min: today | Payment schedule |
| tax_implications | Checkbox | Boolean | Tax considerations |

### Resolution Documentation
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| resolution_document | File Upload | PDF only | Formal document |
| resolution_language | Radio Group | Arabic/English/Both | Language |
| notification_method | Checkbox Group | Email/SMS/Post | Notification |
| publication_required | Checkbox | Boolean | Public disclosure |
| confidentiality_level | Dropdown | Public/Restricted/Confidential | Access level |
| legal_review_required | Checkbox | Boolean | Legal approval |

## Appeal Process Interface

### Appeal Submission
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| appeal_reason | Dropdown | Predefined reasons | Appeal grounds |
| appeal_description | Textarea | Max: 1000 chars | Detailed reason |
| new_evidence | File Upload | Multiple files | Additional evidence |
| requested_outcome | Textarea | Max: 500 chars | Desired resolution |
| appeal_fee | Currency Display | Format: SAR ###.## | Required fee |
| appeal_deadline | Date Display | - | Submission deadline |
| submit_appeal | Button | - | Submit appeal |

### Appeal Review Interface
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| original_case_link | Link Display | - | Original case |
| appeal_grounds | Text Display | - | Appeal reasons |
| appeal_reviewer | Dropdown | Senior officers | Reviewer assignment |
| review_timeline | Date Range | System calculated | Review period |
| appeal_decision | Radio Group | Upheld/Overturned/Modified | Appeal outcome |
| revised_resolution | Rich Text Editor | Max: 2000 chars | New resolution |
| appeal_costs | Currency Input | Min: SAR 0 | Cost allocation |

## Analytics and Reporting

### Performance Metrics Dashboard
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| resolution_time_chart | Bar Chart | - | Average resolution time |
| case_volume_trend | Line Chart | - | Case volume trends |
| resolution_outcome_pie | Pie Chart | - | Outcome distribution |
| satisfaction_score_gauge | Gauge Chart | Range: 0-100% | Satisfaction metric |
| officer_performance_table | Data Table | - | Performance metrics |

### Report Generation
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| report_type | Dropdown | Performance/Compliance/Financial | Report type |
| report_period | Dropdown | Weekly/Monthly/Quarterly | Time period |
| custom_date_range | Date Range Picker | Max: today | Custom period |
| include_charts | Checkbox | Boolean | Visual elements |
| report_format | Radio Group | PDF/Excel/CSV | Output format |
| distribution_list | Email List | Valid emails | Recipients |
| generate_report | Button | - | Create report |

## Case Workflow Management

### Workflow Status
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| workflow_stage | Progress Steps | Multi-step process | Current stage |
| stage_description | Text Display | - | Stage description |
| required_actions | Checklist | - | Pending tasks |
| stage_deadline | Date Display | - | Stage deadline |
| next_stage_trigger | Button | - | Advance stage |
| workflow_notes | Textarea | Max: 500 chars | Stage notes |

### Case Assignment
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| assigned_officer | Dropdown | Available officers | Primary officer |
| secondary_officer | Dropdown | Available officers | Backup officer |
| case_priority | Dropdown | High/Medium/Low | Priority level |
| assignment_reason | Textarea | Max: 300 chars | Assignment reason |
| workload_balance | Progress Bar | Range: 0-100% | Officer workload |
| reassign_case | Button | - | Reassign |

## Mobile and Responsive Design

### Mobile Breakpoints
- **Mobile (320-768px)**: Single column layout, collapsible sections
- **Tablet (768-1024px)**: Two-column layout with sidebar navigation
- **Desktop (1024px+)**: Full dashboard with all panels visible

### Touch Optimizations
- Large touch targets for action buttons
- Swipe gestures for case navigation
- Touch-friendly form controls
- Offline capability for case review