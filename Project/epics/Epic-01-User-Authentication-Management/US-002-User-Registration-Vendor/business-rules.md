# Business Rules: Vendor Registration

## Registration Logic Rules

### BR-001: Vendor Account Creation
- New vendor accounts start with status "Pending Verification"
- Email verification must be completed within 24 hours
- Vendor accounts require more extensive verification than company accounts
- Each email and CR number can only be associated with one vendor account

### BR-002: Specialization Requirements
- Vendors must select minimum 1, maximum 5 specializations
- Primary specialization determines main notification categories
- Regulated specializations (Healthcare, Security, Food) require additional licensing
- Specialization changes after verification require admin approval

### BR-003: Business Size Impact on Features
- **Small (1-20 employees)**: Standard verification, basic subscription options
- **Medium (21-200 employees)**: Enhanced verification, priority support
- **Large (200+ employees)**: Enterprise verification, dedicated account management

### BR-004: Required Licenses by Specialization
- **Healthcare**: SFDA registration, Ministry of Health permits
- **Food & Catering**: Municipality health permits, food safety certificates
- **Security Services**: Interior Ministry license, security training certificates
- **Construction**: MOMRA contractor license, safety certifications
- **Transportation**: Commercial transport license, vehicle registration

### BR-005: Service Area Restrictions
- Vendors can serve maximum 5 regions/cities initially
- Nationwide service requires higher verification tier
- Service area expansion requires performance history review
- International vendors must have Saudi business presence

### BR-006: Wallet and Payment Setup
- Vendor accounts automatically get digital wallet created
- Initial wallet balance is 0 SAR
- Payment method setup required before first event application
- Banking details (IBAN) required for future direct payments

## Verification Tier Assignment

### Tier 1 (Basic Verification)
- Valid CR and basic business information
- Can apply for events up to 100K SAR value
- Standard application fees apply
- 2-3 business day verification time

### Tier 2 (Enhanced Verification)  
- Tier 1 + Industry licenses + References
- Can apply for events up to 1M SAR value
- 5% discount on application fees
- Priority customer support

### Tier 3 (Premium Verification)
- Tier 2 + Financial statements + Insurance + ISO certifications
- Unlimited event access including government tenders
- 10% discount on fees + subscription benefits
- Dedicated account manager

## Edge Cases

### EC-001: Cross-Platform Registration
- If vendor tries to register as both vendor and company: System prevents dual registration
- Existing company users cannot register as vendors with same email
- Contact support workflow provided for legitimate business cases

### EC-002: Inactive Specializations
- If admin deactivates a specialization category: Existing vendors keep access but cannot select it
- Vendors notified 30 days before specialization category changes
- Automatic migration path provided for similar categories

### EC-003: Regulatory Changes
- System monitors changes in licensing requirements
- Automated notifications sent to affected vendors
- Grace period provided for compliance updates
- Temporary access restrictions for non-compliant accounts

## Data Validation Rules
- CR number must match actual business activity codes in MOC records
- Business establishment year cross-referenced with CR issuance date
- Employee count verified against social insurance records (future integration)
- Phone number ownership verification via SMS (immediate)
- Email domain verification for corporate emails (preferred)