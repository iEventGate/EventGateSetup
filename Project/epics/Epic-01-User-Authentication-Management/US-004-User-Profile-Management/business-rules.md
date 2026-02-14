# Business Rules: User Profile Management

## Profile Update Rules

### BR-001: Information Change Classification
- **Non-Critical Changes**: Phone, address, description, contact person details
  - Applied immediately without verification
  - User receives instant confirmation
  - Changes reflected across platform in real-time

- **Critical Changes**: Company name, CR number, VAT number, business type
  - Require admin verification before activation
  - User account flagged "Update Pending"
  - Previous information remains active during review
  - 3-5 business day review timeline

### BR-002: Document Update Workflow
- Users can upload new versions of existing documents
- Old documents marked as "superseded" but retained for audit
- Document updates trigger automatic verification workflow
- Maximum 3 document updates per 30-day period (prevents abuse)
- Document history maintained for 7 years minimum

### BR-003: Verification Tier Management
- Tier downgrades not allowed (security measure)
- Tier upgrades require additional documentation
- Upgrade requests processed within 5 business days
- Failed upgrade attempts can be retried after 30 days
- Tier benefits remain during upgrade review process

### BR-004: Profile Completion Requirements
- Minimum 60% completion required for basic platform access
- 80% completion required for premium features
- Completion percentage calculated based on:
  - Basic information (30%)
  - Document verification (40%)
  - Additional details and certifications (30%)

## Security and Validation Rules

### BR-005: Change Approval Workflow
- Critical changes require email confirmation
- Admin approval required for:
  - Commercial Registration changes
  - Company type modifications
  - VAT number updates
  - Business name changes
- Non-critical changes applied immediately

### BR-006: Document Security Rules
- All document uploads scanned for malware
- Document format validation (PDF, JPG, PNG only)
- File size limit: 10MB per document
- Document encryption at rest using AES-256
- Access logging for all document views/downloads

### BR-007: Profile Deactivation Rules
- Account deactivation (not deletion) for data retention compliance
- 90-day grace period for reactivation
- After 90 days: Account archived, limited data retained
- Active contracts/applications prevent immediate deactivation
- Deactivation requires email confirmation

## Business Logic Rules

### BR-008: Specialization Management (Vendors)
- Minimum 1, maximum 5 specializations allowed
- Primary specialization cannot be removed if it's the only one
- Specialization changes affect event notification preferences
- Regulated specializations require license verification
- Specialization history tracked for compliance

### BR-009: Service Area Management (Vendors)
- Maximum 5 service areas for standard accounts
- Nationwide service requires Tier 2+ verification
- Service area changes affect event matching algorithm
- Geographic restrictions apply for certain specializations

### BR-010: Profile Analytics and Insights
- Profile views tracked and displayed to users
- Completion suggestions based on industry best practices
- Performance metrics available for premium users
- Profile optimization recommendations provided

## Data Integrity Rules

### BR-011: Cross-Reference Validation
- Commercial Registration verified against MOC database
- VAT numbers validated against ZATCA system
- Phone numbers verified via SMS confirmation
- Email changes require verification of new address

### BR-012: Duplicate Prevention
- CR numbers must be unique across all accounts
- Email addresses cannot be duplicated
- Business names checked for similarity (fraud prevention)
- Phone number uniqueness enforced per account type

## Edge Cases and Exception Handling

### EC-001: Government Entity Special Rules
- Government entities can bypass certain validation requirements
- Special approval workflow for government profile changes
- Enhanced security measures for government document handling
- Different deactivation procedures (require official communication)

### EC-002: Verification Failure Recovery
- If verification fails during profile update: Previous information restored
- User notified with specific failure reasons
- Guidance provided for successful resubmission
- Support ticket automatically created for complex cases

### EC-003: System Integration Failures
- If external APIs (MOC, ZATCA) are unavailable: Manual review triggered
- Profile updates queued for verification when systems restored
- Users notified of delays due to system issues
- Emergency contact procedures for critical updates