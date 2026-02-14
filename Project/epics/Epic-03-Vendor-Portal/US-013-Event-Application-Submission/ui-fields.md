# US-013: Event Application Submission - UI Fields

## Application Header Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| event_title | Text Display | Yes | N/A | Display event/tender title |
| company_name | Text Display | Yes | N/A | Publishing company name |
| application_deadline | Date Display | Yes | DD/MM/YYYY HH:mm | Deadline with countdown |
| reference_number | Text Display | Yes | Auto-generated | Application reference ID |
| progress_indicator | Progress Bar | Yes | 0-100% | Form completion progress |
| save_draft_button | Secondary Button | Yes | N/A | Save current progress |

## Vendor Information Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| company_legal_name | Text Display | Yes | Pre-filled | From verified profile |
| cr_number | Text Display | Yes | Pre-filled | Commercial registration |
| vat_number | Text Display | Yes | Pre-filled | VAT registration number |
| contact_person_name | Text Input | Yes | Max 100 chars | Primary contact |
| contact_email | Email Input | Yes | Valid email format | Contact email |
| contact_phone | Phone Input | Yes | Saudi phone format | Contact phone number |
| company_address | Text Area | Yes | Max 500 chars | Complete business address |
| edit_profile_link | Link Button | No | N/A | Link to profile management |

## Event-Specific Information
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| application_category | Single Select | Yes | Event-specific options | Category of application |
| project_experience | Text Area | Yes | Max 2000 chars | Relevant experience description |
| team_size | Number Input | No | 1-1000 | Proposed team size |
| project_duration | Number Input | No | 1-365 days | Estimated completion time |
| availability_date | Date Input | Yes | Future date only | When vendor can start |

## Proposal Details Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| executive_summary | Rich Text Editor | Yes | Max 1000 chars | Project overview |
| detailed_proposal | Rich Text Editor | Yes | Max 10000 chars | Comprehensive proposal |
| project_methodology | Rich Text Editor | No | Max 5000 chars | Approach and methodology |
| deliverables | Rich Text Editor | Yes | Max 3000 chars | Expected deliverables |
| timeline_milestones | Rich Text Editor | No | Max 2000 chars | Project timeline |
| risk_assessment | Text Area | No | Max 1500 chars | Risk mitigation strategies |

## Pricing Information
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| total_bid_amount | Currency Input | Yes | Min 1000 SAR | Total project cost |
| payment_terms | Single Select | Yes | Predefined options | Preferred payment schedule |
| price_breakdown | Table | No | N/A | Detailed cost breakdown |
| additional_costs | Currency Input | No | Min 0 SAR | Additional expenses |
| vat_inclusion | Checkbox | Yes | N/A | Whether VAT is included |
| price_validity | Number Input | Yes | 30-365 days | Price validity period |
| currency | Single Select | Yes | SAR (default) | Pricing currency |

## Document Upload Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| required_documents_list | File Upload List | Yes | Event-specific | Required document uploads |
| commercial_proposal | File Upload | Yes | PDF, DOC (max 10MB) | Commercial proposal document |
| technical_proposal | File Upload | Yes | PDF, DOC (max 10MB) | Technical proposal document |
| company_profile | File Upload | No | PDF, DOC (max 5MB) | Company capability statement |
| portfolio_samples | Multi-file Upload | No | PDF, images (max 20MB) | Previous work examples |
| certificates | Multi-file Upload | No | PDF, images (max 10MB) | Relevant certifications |
| financial_statements | File Upload | No | PDF, XLS (max 5MB) | Financial documents |
| additional_documents | Multi-file Upload | No | Various formats (max 50MB) | Supporting documents |

### File Upload Controls
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| file_upload_area | Drag & Drop Zone | Yes | N/A | File upload interface |
| upload_progress | Progress Bar | Yes | 0-100% | Upload progress indicator |
| file_preview | Modal/Popup | No | N/A | Preview uploaded files |
| file_replace_button | Icon Button | No | N/A | Replace existing file |
| file_delete_button | Icon Button | No | N/A | Remove uploaded file |
| upload_status | Status Icon | Yes | Success/Error/Loading | Upload status indicator |

## Terms and Conditions
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| terms_agreement | Checkbox | Yes | Must be checked | Agreement to platform terms |
| event_terms_agreement | Checkbox | Yes | Must be checked | Agreement to event-specific terms |
| data_privacy_consent | Checkbox | Yes | Must be checked | Data processing consent |
| terms_text_display | Scrollable Text | Yes | N/A | Full terms and conditions |

## Application Actions
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| save_draft_button | Secondary Button | Yes | N/A | Save application as draft |
| preview_application | Secondary Button | Yes | N/A | Preview before submission |
| submit_application | Primary Button | Yes | Form validation | Submit final application |
| cancel_application | Text Button | Yes | Confirmation required | Cancel and return |

## Validation and Error Display
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| field_error_messages | Error Text | Yes | Dynamic | Individual field error messages |
| form_error_summary | Error Panel | Yes | N/A | Summary of all validation errors |
| required_field_indicators | Visual Marker | Yes | Red asterisk | Required field marking |
| validation_success_icons | Icon | No | Green checkmark | Successfully validated fields |

## Review and Confirmation Modal
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| modal_overlay | Overlay | Yes | N/A | Background overlay |
| application_summary | Structured Display | Yes | N/A | Complete application review |
| edit_section_buttons | Link Buttons | Yes | N/A | Edit specific sections |
| final_submit_button | Primary Button | Yes | N/A | Confirm final submission |
| cancel_review_button | Secondary Button | Yes | N/A | Return to edit mode |

## Success Confirmation Page
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| success_message | Text Display | Yes | N/A | Submission confirmation message |
| application_ref_number | Text Display | Yes | N/A | Reference number for tracking |
| next_steps_info | Text Display | Yes | N/A | Information about next steps |
| download_receipt_button | Button | Yes | N/A | Download submission receipt |
| view_application_button | Button | Yes | N/A | View submitted application |
| return_dashboard_button | Primary Button | Yes | N/A | Return to vendor dashboard |

## Mobile Responsive Considerations

- **Form Sections**: Collapsible accordion layout on mobile
- **File Upload**: Touch-optimized with camera integration
- **Text Areas**: Auto-resize for better mobile experience
- **Progress Indicator**: Sticky header for constant visibility
- **Save Draft**: Auto-save functionality for mobile users