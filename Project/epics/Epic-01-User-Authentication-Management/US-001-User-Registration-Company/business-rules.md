# Business Rules: Company Registration

## Registration Logic Rules

### BR-001: Account Creation
- New company accounts start with status "Pending Verification"
- Email verification must be completed within 24 hours
- After 24 hours, unverified accounts are flagged for deletion (after 7 days)
- Each email address can only be associated with one company account

### BR-002: Commercial Registration Validation
- CR number must be exactly 10 digits
- Real-time validation against MOC (Ministry of Commerce) API
- Expired CR numbers are rejected
- CR number must match company name provided
- System maintains audit log of all CR validation attempts

### BR-003: Company Type Verification Requirements
- **Government Entities**: Must provide government email domain (@gov.sa, ministry domains)
- **Semi-Government**: Additional documentation required during verification phase
- **Private Companies**: Standard verification process

### BR-004: VAT Number Requirements
- Required for companies with annual revenue > 375,000 SAR
- Must be valid 15-digit format
- Real-time validation against ZATCA API
- Optional for smaller companies but recommended for credibility

### BR-005: Password Security
- Minimum 8 characters required
- Must contain: 1 uppercase, 1 lowercase, 1 number, 1 special character
- Cannot contain company name or email
- Password history: cannot reuse last 5 passwords
- Maximum 5 login attempts before account lockout (15 minutes)

### BR-006: Email Verification
- Verification emails expire after 24 hours
- Maximum 3 verification emails per 24 hours
- Failed verification after 7 days results in account deletion
- Verification link can only be used once

## Edge Cases

### EC-001: Duplicate Company Registration
- If same CR number is used for multiple registrations, only first valid account is maintained
- Subsequent attempts receive error message with contact information for existing account

### EC-002: Government Entity Special Handling
- Government entities bypass certain standard verification requirements
- May require additional approval workflow through government relations team
- Special onboarding process with dedicated support

### EC-003: International Companies
- Non-Saudi companies must have valid Saudi business registration
- Additional documentation required during verification
- Foreign contact information accepted but Saudi phone number required

## Data Retention
- Incomplete registrations deleted after 7 days
- Complete user data retained for 7 years per Saudi regulations
- Password reset tokens expire after 1 hour
- Session management: 24 hours inactivity timeout