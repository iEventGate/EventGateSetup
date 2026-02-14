# UI Fields: Company Registration

## Registration Form Fields

### Basic Information Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| company_name | string | Yes | Min 2, Max 100 chars, Arabic/English only | - | Top section, Order 1 | "Company name is required", "Invalid characters" |
| email | email | Yes | Valid email format, Uniqueness check | - | Top section, Order 2 | "Valid email required", "Email already exists" |
| password | password | Yes | Min 8 chars, 1 uppercase, 1 number, 1 special | - | Top section, Order 3 | "Password must be at least 8 characters" |
| confirm_password | password | Yes | Must match password | - | Top section, Order 4 | "Passwords do not match" |
| phone | string | Yes | Saudi format: +966XXXXXXXXX | +966 | Top section, Order 5 | "Valid Saudi phone number required" |

### Company Details Section  
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| commercial_registration | string | Yes | 10-digit CR format: XXXXXXXXXX | - | Middle section, Order 1 | "Valid 10-digit CR number required" |
| vat_number | string | Conditional | 15-digit VAT format if revenue >375K | - | Middle section, Order 2 | "Valid VAT number required" |
| company_type | enum | Yes | [Government, Semi-Government, Private] | Private | Middle section, Order 3 | "Please select company type" |
| industry | enum | Yes | [Construction, Healthcare, IT, Catering, etc.] | - | Middle section, Order 4 | "Please select industry" |
| address | text | Yes | Max 500 characters | - | Middle section, Order 5 | "Company address is required" |

### Contact Information Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| contact_person_name | string | Yes | Min 2, Max 50 chars, Arabic/English | - | Bottom section, Order 1 | "Contact person name required" |
| contact_person_title | string | Yes | Max 100 characters | - | Bottom section, Order 2 | "Contact person title required" |
| contact_person_phone | string | No | Saudi format: +966XXXXXXXXX | - | Bottom section, Order 3 | "Valid phone format required" |

### Legal Section
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| terms_accepted | boolean | Yes | Must be true | false | Bottom section, Order 4 | "You must accept terms and conditions" |
| privacy_accepted | boolean | Yes | Must be true | false | Bottom section, Order 5 | "You must accept privacy policy" |

## Dynamic Field Behavior
- If `company_type` = "Government": Show additional field `government_entity_id`
- If `company_type` = "Private" AND annual revenue > 375K: Make `vat_number` required
- Real-time validation on `commercial_registration` field via MOC API
- Auto-format phone numbers with +966 prefix