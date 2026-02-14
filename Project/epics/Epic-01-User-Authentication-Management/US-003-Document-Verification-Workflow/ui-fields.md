# UI Fields: Document Verification Workflow

## Admin Verification Dashboard

### Verification Queue List
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| user_id | number | System | Auto-generated | - | Hidden | - |
| user_name | string | Display | Read-only | - | List column 1 | - |
| user_type | enum | Display | [Company, Vendor] | - | List column 2 | - |
| submission_date | datetime | Display | Read-only | - | List column 3 | - |
| auto_check_status | enum | Display | [Passed, Failed, Pending] | - | List column 4 | - |
| priority | enum | Display | [High, Medium, Low] | Medium | List column 5 | - |
| days_pending | number | Display | Calculated | - | List column 6 | - |

### Document Review Interface
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| document_viewer | iframe | Display | PDF/Image viewer | - | Main panel | "Document cannot be displayed" |
| document_list | list | Display | Uploaded files | - | Left sidebar | - |
| verification_notes | textarea | No | Max 1000 chars | - | Right sidebar | "Notes too long" |
| rejection_reasons | multi-select | Conditional | Required if rejecting | [] | Right sidebar | "Select rejection reason" |
| verification_tier | enum | Yes | [Tier1, Tier2, Tier3] | Tier1 | Right sidebar | "Select verification tier" |
| approve_btn | button | Action | - | - | Bottom right | - |
| reject_btn | button | Action | - | - | Bottom right | - |

### API Verification Results
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| moc_status | enum | Display | [Valid, Invalid, Error] | - | API section | - |
| moc_details | json | Display | API response details | - | API section | - |
| zatca_status | enum | Display | [Valid, Invalid, Error] | - | API section | - |
| zatca_details | json | Display | API response details | - | API section | - |
| last_api_check | datetime | Display | Auto-updated | - | API section | - |

## Rejection Reasons (Multi-select Options)
- Document expired or invalid
- Commercial Registration mismatch
- VAT certificate issues
- Poor document quality/illegible
- Missing required information
- Suspected fraud/forgery
- Business activity mismatch
- License requirements not met
- Contact information inconsistent
- Other (specify in notes)

## User Document Upload Interface
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| document_type | enum | Yes | [CR, VAT, License, etc.] | - | Upload section | "Select document type" |
| document_file | file | Yes | PDF/JPG/PNG, Max 10MB | - | Upload section | "Invalid file type or too large" |
| document_description | string | No | Max 200 chars | - | Upload section | - |
| expiry_date | date | Conditional | Future date required | - | Upload section | "Document expired" |
| issue_authority | string | Conditional | Required for licenses | - | Upload section | "Issuing authority required" |

## Dynamic Field Behavior
- If `user_type` = "Vendor" AND specialization requires license: Show license-specific upload fields
- If `auto_check_status` = "Failed": Highlight issues in red and show API error details
- If verification is rejected: Show previous rejection reasons and allow document replacement
- Real-time document preview with zoom and annotation capabilities