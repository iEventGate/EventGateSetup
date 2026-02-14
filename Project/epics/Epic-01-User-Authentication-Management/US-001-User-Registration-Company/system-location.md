# System Location: Company Registration

## Module Assignment
**Primary Module**: User Management Service  
**Secondary Modules**: Authentication Service, Notification Service

## Technical Implementation

### Frontend Components
- **Location**: `/src/components/auth/company-registration/`
- **Main Component**: `CompanyRegistrationForm.tsx`
- **Supporting Components**: 
  - `CompanyTypeSelector.tsx`
  - `ContactInformationForm.tsx`
  - `DocumentUploadPreview.tsx`
- **State Management**: React Context + Zustand for form state
- **Validation**: React Hook Form + Zod schema validation

### Backend Services
- **Primary Service**: User Management API (`/api/users/company/register`)
- **Authentication Service**: `/api/auth/register`
- **Notification Service**: `/api/notifications/email/verification`
- **File Service**: `/api/files/upload` (for later document upload)

### Database Tables
```sql
-- Primary Tables Involved:
users (id, email, password_hash, role, status, created_at)
companies (user_id, company_name, commercial_registration, vat_number, company_type)
verification_tokens (user_id, token, type, expires_at)
audit_logs (user_id, action, details, created_at)
```

### API Endpoints
```
POST /api/auth/company/register
POST /api/auth/verify-email
POST /api/auth/resend-verification
GET /api/validation/commercial-registration/:cr_number
GET /api/validation/vat-number/:vat_number
```

### External Integrations
- **MOC API**: Commercial Registration verification
- **ZATCA API**: VAT number validation
- **SendGrid**: Email delivery service
- **Twilio**: SMS notifications (future)

### Security Considerations
- **Rate Limiting**: 5 registration attempts per IP per hour
- **Data Encryption**: AES-256 for sensitive data at rest
- **Input Sanitization**: XSS prevention on all text fields
- **CSRF Protection**: Required for form submissions
- **Audit Logging**: All registration attempts logged

### Dependencies
- **Internal**: Authentication middleware, validation utilities
- **External**: Government API services, email service
- **Infrastructure**: PostgreSQL, Redis (for rate limiting)

## Performance Requirements
- Page load time: < 2 seconds
- Form validation: Real-time (<500ms)
- API response time: < 1 second for registration
- CR validation: < 3 seconds (external API dependent)