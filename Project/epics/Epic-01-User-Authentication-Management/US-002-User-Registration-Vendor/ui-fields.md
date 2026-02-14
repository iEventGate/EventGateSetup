# UI Fields: Vendor Registration

## Registration Form Fields

### Basic Information Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| business_name | string | Yes | Min 2, Max 100 chars, Arabic/English | - | Top section, Order 1 | "Business name is required", "Invalid characters" |
| email | email | Yes | Valid email format, Uniqueness check | - | Top section, Order 2 | "Valid email required", "Email already exists" |
| password | password | Yes | Min 8 chars, 1 uppercase, 1 number, 1 special | - | Top section, Order 3 | "Password must be at least 8 characters" |
| confirm_password | password | Yes | Must match password | - | Top section, Order 4 | "Passwords do not match" |
| phone | string | Yes | Saudi format: +966XXXXXXXXX | +966 | Top section, Order 5 | "Valid Saudi phone number required" |

### Business Details Section  
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| commercial_registration | string | Yes | 10-digit CR format | - | Middle section, Order 1 | "Valid 10-digit CR number required" |
| vat_number | string | Conditional | 15-digit VAT format if applicable | - | Middle section, Order 2 | "Valid VAT number required" |
| business_size | enum | Yes | [Small, Medium, Large] | Small | Middle section, Order 3 | "Please select business size" |
| establishment_year | number | Yes | Min 1950, Max current year | - | Middle section, Order 4 | "Valid establishment year required" |
| employee_count | enum | Yes | [1-5, 6-20, 21-50, 51-200, 200+] | 1-5 | Middle section, Order 5 | "Please select employee count range" |

### Specialization Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| specializations | multi-select | Yes | Min 1, Max 5 selections | [] | Middle section, Order 6 | "Select at least one specialization" |
| primary_specialization | enum | Yes | Must be from selected specializations | - | Middle section, Order 7 | "Select primary specialization" |
| service_areas | multi-select | Yes | Saudi cities/regions | [] | Middle section, Order 8 | "Select service coverage areas" |

### Contact Information Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| owner_name | string | Yes | Min 2, Max 50 chars | - | Bottom section, Order 1 | "Business owner name required" |
| manager_name | string | No | Max 50 characters | - | Bottom section, Order 2 | - |
| business_address | text | Yes | Max 500 characters | - | Bottom section, Order 3 | "Business address required" |
| website_url | url | No | Valid URL format | - | Bottom section, Order 4 | "Valid website URL required" |

### Legal Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| terms_accepted | boolean | Yes | Must be true | false | Bottom section, Order 5 | "You must accept terms and conditions" |
| privacy_accepted | boolean | Yes | Must be true | false | Bottom section, Order 6 | "You must accept privacy policy" |

## Specialization Categories (Dynamic Options)
- Construction & Engineering
- Information Technology
- Healthcare & Medical
- Food & Catering Services  
- Security Services
- Cleaning & Maintenance
- Transportation & Logistics
- Marketing & Advertising
- Legal & Consulting
- Equipment Rental
- Event Management
- Training & Education

## Dynamic Field Behavior
- If `specializations` includes regulated industries (Healthcare, Security): Show license upload requirements
- If `business_size` = "Large": Make additional fields visible (certifications, quality standards)
- Service areas auto-populate based on specialization (e.g., nationwide for IT, regional for catering)
- Real-time CR validation with specialization matching