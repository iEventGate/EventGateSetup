# US-027: User Verification and Approval - UI Fields

## Verification Queue Dashboard

### Queue Overview Panel
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| pending_count | Number Badge | Min: 0 | Total pending verifications |
| priority_count | Number Badge | Min: 0 | High priority items |
| overdue_count | Number Badge | Min: 0 | Exceeded SLA items |
| processed_today | Number Display | Min: 0 | Daily completion count |
| avg_processing_time | Duration Display | Format: HH:MM | Rolling average |

### Queue Filters and Sorting
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| verification_type | Multi-select | Company/Vendor/Individual | Filter by type |
| priority_level | Dropdown | High/Medium/Low/All | Priority filtering |
| submission_date | Date Range | Max: today | Date filter |
| status_filter | Checkbox Group | Pending/InReview/Flagged | Status selection |
| assigned_to | Dropdown | Admin users list | Assignment filter |
| sort_by | Dropdown | Date/Priority/Type | Sorting options |
| items_per_page | Number Input | Range: 10-100 | Pagination control |

## Company Verification Section

### Company Information Display
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| company_name_ar | Text Display | - | Arabic company name |
| company_name_en | Text Display | - | English company name |
| commercial_registration | Text Display | Format: 10 digits | CR number |
| cr_expiry_date | Date Display | - | Registration expiry |
| moc_license_number | Text Display | - | MOC license ID |
| company_type | Badge | Limited/LLC/Corporation | Entity type |
| establishment_date | Date Display | - | Company founding |
| authorized_capital | Currency Display | Format: SAR #,###,### | Capital amount |

### Document Verification Checklist
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| commercial_registration_doc | File Display + Status | PDF only | Upload verification |
| moc_license_doc | File Display + Status | PDF only | License document |
| memorandum_association | File Display + Status | PDF only | MOA document |
| vat_certificate | File Display + Status | PDF only | ZATCA certificate |
| bank_certificate | File Display + Status | PDF only | Bank verification |
| authorized_signatory | File Display + Status | PDF only | Signatory documents |
| board_resolution | File Display + Status | PDF only | Authorization document |

### Verification Status Indicators
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| moc_verification_status | Status Badge | Verified/Pending/Failed | API check result |
| zatca_vat_status | Status Badge | Active/Inactive/Suspended | VAT status |
| bank_verification_status | Status Badge | Confirmed/Pending/Failed | Bank check |
| document_authenticity | Status Badge | Authentic/Suspicious/Pending | Doc verification |
| automated_score | Progress Bar | Range: 0-100 | Confidence score |

## Individual/Vendor Verification Section

### Personal Information
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| full_name_ar | Text Display | - | Arabic name |
| full_name_en | Text Display | - | English name |
| national_id | Text Display | Format: 1############ | Saudi ID |
| iqama_number | Text Display | Format: 2############ | Iqama for residents |
| passport_number | Text Display | - | International passport |
| nationality | Text Display | - | Country of origin |
| date_of_birth | Date Display | - | Birth date |
| mobile_number | Phone Display | Format: +966 5# ### #### | Saudi mobile |

### Professional Information
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| profession_category | Text Display | - | Professional field |
| experience_years | Number Display | Min: 0 | Years of experience |
| qualifications | List Display | - | Educational background |
| certifications | List Display | - | Professional certs |
| previous_companies | List Display | - | Work history |
| portfolio_links | Link Display | Valid URLs | Work samples |

### Verification Actions Panel
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| verification_decision | Radio Group | Approve/Reject/Conditional | Decision options |
| rejection_reason | Dropdown | Predefined reasons | Required if reject |
| conditional_requirements | Textarea | Max: 500 chars | Additional requirements |
| verification_notes | Textarea | Max: 1000 chars | Internal notes |
| assigned_reviewer | Dropdown | Admin users | Assignment |
| review_priority | Dropdown | High/Medium/Low | Priority level |
| escalation_required | Checkbox | Boolean | Escalation flag |

## Document Review Interface

### Document Viewer
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| document_preview | PDF Viewer | - | Embedded viewer |
| zoom_level | Slider | Range: 50-300% | Zoom control |
| page_navigation | Number Input | Range: 1-total pages | Page control |
| document_download | Button | - | Download original |
| document_print | Button | - | Print document |

### Document Annotation Tools
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| annotation_type | Toolbar | Highlight/Comment/Flag | Annotation tools |
| annotation_color | Color Picker | Predefined colors | Visual coding |
| annotation_text | Textarea | Max: 200 chars | Comment text |
| annotation_category | Dropdown | Issue/Query/Approved | Categorization |
| save_annotation | Button | - | Save annotation |

## API Integration Status Panel

### Government Integration Status
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| moc_api_status | Status Indicator | Online/Offline/Error | MOC connection |
| moc_last_sync | Timestamp | - | Last successful sync |
| zatca_api_status | Status Indicator | Online/Offline/Error | ZATCA connection |
| zatca_last_sync | Timestamp | - | Last VAT check |
| gosi_api_status | Status Indicator | Online/Offline/Error | GOSI connection |
| moi_api_status | Status Indicator | Online/Offline/Error | Interior Ministry |
| sama_api_status | Status Indicator | Online/Offline/Error | Central Bank |

### Integration Actions
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| refresh_moc_data | Button | - | Refresh MOC info |
| recheck_vat_status | Button | - | Re-verify VAT |
| validate_documents | Button | - | Re-run validation |
| sync_government_data | Button | - | Full data sync |
| generate_report | Button | - | Create verification report |

## Bulk Operations Panel

### Bulk Selection
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| select_all | Checkbox | Boolean | Select all visible |
| bulk_selection | Checkbox Group | Multiple items | Item selection |
| selection_count | Number Display | Min: 0 | Selected items count |
| bulk_action | Dropdown | Actions available | Bulk operations |
| action_reason | Textarea | Max: 300 chars | Justification |

### Bulk Actions
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| bulk_approve | Button | Disabled if none selected | Mass approval |
| bulk_reject | Button | Requires reason | Mass rejection |
| bulk_assign | Button + Dropdown | Admin selection | Assignment |
| bulk_priority | Button + Dropdown | Priority selection | Priority update |
| bulk_export | Button | - | Export selection |

## Communication Panel

### User Notification
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| notification_type | Radio Group | Email/SMS/Both | Communication method |
| message_template | Dropdown | Predefined templates | Template selection |
| custom_message | Textarea | Max: 1000 chars | Additional message |
| include_requirements | Checkbox | Boolean | Include requirements |
| send_notification | Button | - | Send message |

### Communication History
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| communication_log | List Display | - | Previous messages |
| message_timestamp | Timestamp Display | - | Send time |
| message_type | Badge | Email/SMS/Internal | Message type |
| message_content | Expandable Text | - | Message content |
| delivery_status | Status Badge | Delivered/Failed/Pending | Delivery status |

## Analytics and Reporting

### Performance Metrics
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| processing_time_chart | Line Chart | - | Time trends |
| approval_rate_gauge | Gauge Chart | Range: 0-100% | Success rate |
| rejection_reasons_pie | Pie Chart | - | Rejection analysis |
| workload_distribution | Bar Chart | - | Admin workload |
| compliance_score | Progress Bar | Range: 0-100% | Compliance rating |

### Report Generation
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| report_type | Dropdown | Daily/Weekly/Monthly | Report period |
| date_range | Date Range Picker | Max: today | Custom range |
| include_charts | Checkbox | Boolean | Visual elements |
| report_format | Radio Group | PDF/Excel/CSV | Output format |
| email_recipients | Email List | Valid emails | Distribution list |
| generate_report | Button | - | Create report |

## Mobile Responsive Design

### Mobile Breakpoints
- **Mobile (320-768px)**: Card-based layout, swipe gestures for documents
- **Tablet (768-1024px)**: Split view with document preview
- **Desktop (1024px+)**: Full dashboard with all panels visible

### Touch Optimizations
- Document zoom with pinch gestures
- Swipe navigation between verification items
- Touch-friendly annotation tools
- Quick action buttons for mobile
- Offline mode for document review