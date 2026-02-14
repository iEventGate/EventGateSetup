# UI Fields: Event Creation and Management

## Basic Event Information

### Event Details Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| event_title | string | Yes | Min 10, Max 200 chars | - | Section 1, Order 1 | "Title must be 10-200 characters" |
| event_description | textarea | Yes | Min 100, Max 5000 chars | - | Section 1, Order 2 | "Description too short/long" |
| event_category | enum | Yes | Predefined categories | - | Section 1, Order 3 | "Please select category" |
| event_type | enum | Yes | [Public Tender, Private RFQ, etc.] | Public Tender | Section 1, Order 4 | "Select event type" |
| project_location | string | Yes | Saudi cities/regions | - | Section 1, Order 5 | "Project location required" |
| contract_duration | number | Yes | Days, Min 1, Max 365 | - | Section 1, Order 6 | "Valid duration required" |

### Financial Information Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| estimated_value_min | currency | Yes | Min 1000 SAR | - | Section 2, Order 1 | "Minimum value 1000 SAR" |
| estimated_value_max | currency | Yes | Must be > min_value | - | Section 2, Order 2 | "Max must exceed minimum" |
| budget_breakdown_required | boolean | No | - | false | Section 2, Order 3 | - |
| payment_terms | textarea | No | Max 1000 chars | - | Section 2, Order 4 | - |
| currency | enum | Yes | [SAR] | SAR | Section 2, Order 5 | "Currency required" |

### Timeline Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| application_deadline | datetime | Yes | Must be future, Min +48 hours | - | Section 3, Order 1 | "Deadline must be at least 48 hours away" |
| project_start_date | date | Yes | Must be after deadline | - | Section 3, Order 2 | "Start date must be after application deadline" |
| project_end_date | date | Yes | Must be after start date | - | Section 3, Order 3 | "End date must be after start date" |
| evaluation_period | number | No | Days, Max 30 | 7 | Section 3, Order 4 | "Max 30 days evaluation period" |

## Document Management Section

### Document Upload Interface
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| document_title | string | Yes | Max 200 chars | - | Document item | "Document title required" |
| document_file | file | Yes | PDF/DOC/XLS, Max 50MB | - | Document item | "Invalid file type or too large" |
| document_category | enum | Yes | [Specifications, Requirements, etc.] | - | Document item | "Select document category" |
| access_level | enum | Yes | [Public, Paid_Access] | Paid_Access | Document item | "Select access level" |
| document_description | textarea | No | Max 500 chars | - | Document item | - |

### Document Organization
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| document_order | number | System | Auto-assigned | - | Document list | - |
| is_mandatory | boolean | No | - | true | Document item | - |
| vendor_questions_allowed | boolean | No | - | true | Document item | - |

## Requirements and Specifications

### Vendor Requirements Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| required_specializations | multi-select | Yes | Min 1 selection | [] | Section 4, Order 1 | "Select at least one specialization" |
| minimum_experience_years | number | No | 0-50 years | - | Section 4, Order 2 | "Valid experience range" |
| required_certifications | textarea | No | Max 1000 chars | - | Section 4, Order 3 | - |
| geographic_restrictions | multi-select | No | Saudi regions | [] | Section 4, Order 4 | - |
| vendor_tier_minimum | enum | No | [Tier1, Tier2, Tier3] | Tier1 | Section 4, Order 5 | - |

### Technical Requirements Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| technical_specifications | textarea | No | Max 3000 chars | - | Section 5, Order 1 | - |
| equipment_requirements | textarea | No | Max 2000 chars | - | Section 5, Order 2 | - |
| quality_standards | textarea | No | Max 1000 chars | - | Section 5, Order 3 | - |
| compliance_requirements | textarea | No | Max 1000 chars | - | Section 5, Order 4 | - |

## Pricing and Application Fees

### Application Fee Configuration
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| application_fee | currency | Display | Auto-calculated | Calculated | Pricing section | - |
| fee_calculation_basis | enum | Display | [Contract_Value, Category] | Contract_Value | Pricing section | - |
| estimated_applicants | number | Display | Algorithm prediction | Calculated | Pricing section | - |
| fee_adjustment_request | textarea | No | Max 500 chars | - | Pricing section | - |

## Event Management Actions

### Event Status Controls
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| event_status | enum | Display | [Draft, Active, Closed, etc.] | Draft | Status bar | - |
| save_draft_btn | button | Action | - | - | Action bar | - |
| preview_btn | button | Action | - | - | Action bar | - |
| publish_btn | button | Action | Form validation required | - | Action bar | "Complete all required fields" |
| edit_btn | button | Action | Status dependent | - | Action bar | "Cannot edit after applications received" |
| cancel_event_btn | button | Action | Confirmation required | - | Action bar | - |

### Publishing Checklist
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| basic_info_complete | boolean | Display | Form validation | false | Checklist | - |
| documents_uploaded | boolean | Display | Min 1 document | false | Checklist | - |
| requirements_defined | boolean | Display | Required fields filled | false | Checklist | - |
| timeline_valid | boolean | Display | Date validation | false | Checklist | - |
| pricing_confirmed | boolean | Display | Fee calculation | false | Checklist | - |

## Dynamic Behavior Rules
- Auto-save functionality every 30 seconds for draft events
- Real-time fee calculation based on contract value and category
- Document preview functionality with watermarking
- Timeline validation with automatic conflict detection
- Vendor notification preview before publishing
- Smart suggestions based on similar events
- Progressive disclosure of advanced options