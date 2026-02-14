# System Location: Vendor Registration

## Module Assignment
**Primary Module**: User Management Service  
**Secondary Modules**: Authentication Service, Specialization Service, Wallet Service

## Technical Implementation

### Frontend Components
- **Location**: `/src/components/auth/vendor-registration/`
- **Main Component**: `VendorRegistrationForm.tsx`
- **Supporting Components**: 
  - `SpecializationSelector.tsx`
  - `ServiceAreaSelector.tsx` 
  - `BusinessSizeSelector.tsx`
  - `LicenseRequirements.tsx`
- **State Management**: React Context + Zustand for complex form state
- **Validation**: React Hook Form + Zod schema with dynamic validation

### Backend Services
- **Primary Service**: User Management API (`/api/users/vendor/register`)
- **Specialization Service**: `/api/specializations/list` and `/api/specializations/requirements`
- **Wallet Service**: `/api/wallet/create` (auto-triggered)
- **Notification Service**: `/api/notifications/email/verification`

### Database Tables
```sql
-- Primary Tables:
users (id, email, password_hash, role, status, created_at)
vendors (user_id, business_name, commercial_registration, business_size, establishment_year)
vendor_specializations (vendor_id, specialization_id, is_primary, created_at)
vendor_service_areas (vendor_id, region_code, city_name)
specializations (id, name, category, license_required, status)
wallet (vendor_id, balance, currency, created_at, updated_at)
```

### API Endpoints
```
POST /api/auth/vendor/register
GET /api/specializations/list
GET /api/specializations/:id/requirements
POST /api/auth/verify-email
GET /api/regions/service-areas
POST /api/wallet/initialize
```

### External Integrations
- **MOC API**: Commercial Registration and business activity verification
- **ZATCA API**: VAT number validation
- **GOSI API**: Employee count verification (future)
- **Municipal APIs**: License verification for specific specializations
- **SendGrid**: Email delivery and verification

### Security Considerations
- **Specialization Fraud Prevention**: Cross-reference CR business activities with claimed specializations
- **Rate Limiting**: 3 registration attempts per IP per hour (stricter than company)
- **Document Verification**: Automated OCR + manual review for licenses
- **Wallet Security**: Separate encryption keys for financial data

### Dependencies
- **Internal**: Authentication middleware, specialization master data, regional data
- **External**: Government licensing APIs, payment gateway setup
- **Infrastructure**: PostgreSQL with partitioning for vendor tables

## Performance Requirements
- Registration form load: < 2 seconds
- Specialization loading: < 1 second  
- CR validation: < 3 seconds
- Service area selection: < 500ms
- Wallet creation: < 2 seconds

## Integration Points
- **With Epic-05** (Payment System): Automatic wallet creation
- **With Epic-04** (Event Management): Specialization-based event matching
- **With Epic-06** (Admin Platform): Verification workflow triggers
- **With Epic-07** (Communication): Welcome message automation