# UI Fields: User Profile Management

## Company Profile Management

### Basic Information Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| company_name | string | Yes | Min 2, Max 100 chars | Current value | Section 1 | "Company name required" |
| company_description | textarea | No | Max 1000 chars | Current value | Section 1 | "Description too long" |
| industry | enum | Yes | Predefined list | Current value | Section 1 | "Select industry" |
| website_url | url | No | Valid URL format | Current value | Section 1 | "Invalid URL format" |
| phone_primary | string | Yes | Saudi format | Current value | Section 1 | "Valid phone required" |
| phone_secondary | string | No | Saudi format | Current value | Section 1 | "Invalid phone format" |

### Business Details Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| commercial_registration | string | Yes | 10 digits, Admin approval required | Current value | Section 2 | "CR change requires verification" |
| vat_number | string | Conditional | 15 digits | Current value | Section 2 | "Invalid VAT format" |
| address_line1 | string | Yes | Max 100 chars | Current value | Section 2 | "Address required" |
| address_line2 | string | No | Max 100 chars | Current value | Section 2 | - |
| city | string | Yes | Saudi cities list | Current value | Section 2 | "Select city" |
| postal_code | string | Yes | 5 digits | Current value | Section 2 | "5-digit postal code required" |

### Contact Information Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| contact_person_name | string | Yes | Max 50 chars | Current value | Section 3 | "Contact name required" |
| contact_person_title | string | Yes | Max 100 chars | Current value | Section 3 | "Title required" |
| contact_email | email | Yes | Valid email | Current value | Section 3 | "Valid email required" |
| contact_phone | string | Yes | Saudi format | Current value | Section 3 | "Valid phone required" |

## Vendor Profile Management

### Business Information Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| business_name | string | Yes | Min 2, Max 100 chars | Current value | Section 1 | "Business name required" |
| business_description | textarea | No | Max 2000 chars | Current value | Section 1 | "Description too long" |
| specializations | multi-select | Yes | Min 1, Max 5 | Current selections | Section 1 | "Select specializations" |
| primary_specialization | enum | Yes | From selected specializations | Current value | Section 1 | "Select primary specialization" |
| service_areas | multi-select | Yes | Saudi regions | Current selections | Section 1 | "Select service areas" |
| establishment_year | number | Yes | 1950-current year | Current value | Section 1 | "Valid year required" |

### Capabilities Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| employee_count | enum | Yes | Count ranges | Current value | Section 2 | "Select employee range" |
| annual_capacity | string | No | Max 500 chars | Current value | Section 2 | - |
| portfolio_url | url | No | Valid URL | Current value | Section 2 | "Invalid URL format" |
| certifications | textarea | No | Max 1000 chars | Current value | Section 2 | - |
| equipment_owned | textarea | No | Max 1000 chars | Current value | Section 2 | - |

## Document Management Section

### Document Upload Interface
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| document_type | enum | Yes | Document categories | - | Document section | "Select document type" |
| document_file | file | Yes | PDF/JPG/PNG, Max 10MB | - | Document section | "Invalid file or too large" |
| document_description | string | No | Max 200 chars | - | Document section | - |
| replaces_document_id | number | No | Existing document ID | - | Document section | - |
| expiry_date | date | Conditional | Future date | - | Document section | "Expiry date required" |

## Profile Completion Tracker
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| completion_percentage | number | Display | 0-100% | Calculated | Top banner | - |
| missing_items | list | Display | Dynamic list | Calculated | Sidebar | - |
| verification_status | enum | Display | Status badges | Current status | Header | - |
| tier_upgrade_available | boolean | Display | Eligibility check | Calculated | Action panel | - |

## Dynamic Behavior Rules
- Critical fields (CR, VAT) show warning dialogs before changes
- Document uploads show real-time validation status
- Profile completion percentage updates automatically
- Verification tier benefits clearly displayed
- Recent activity timeline shows all profile changes