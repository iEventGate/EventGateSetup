# System Location: User Profile Management

## Module Assignment
**Primary Module**: Profile Management Service
**Secondary Modules**: Document Service, Verification Service, Notification Service

## Technical Implementation

### Frontend Components
- **Location**: `/src/components/profile/`
- **Main Components**:
  - `ProfileDashboard.tsx` - Main profile overview
  - `CompanyProfileForm.tsx` - Company-specific fields
  - `VendorProfileForm.tsx` - Vendor-specific fields
  - `DocumentManager.tsx` - Document upload/management
  - `VerificationStatus.tsx` - Tier and status display
  - `ProfileCompletion.tsx` - Progress tracking
  - `ChangeHistory.tsx` - Activity timeline

### Backend Services
- **Profile API**: `/api/profile/`
  - `GET /:id` - Get profile data
  - `PUT /:id` - Update profile information
  - `POST /:id/documents` - Upload documents
  - `GET /:id/completion` - Get completion status
  - `GET /:id/history` - Get change history
  - `POST /:id/deactivate` - Account deactivation
  - `POST /:id/upgrade-tier` - Request verification upgrade

### Database Schema
```sql
-- Profile Management Tables:
user_profiles (
  user_id, profile_data_json, completion_percentage,
  last_updated, verification_tier, status
)

profile_change_history (
  id, user_id, field_changed, old_value, 
  new_value, change_type, admin_approved, 
  created_at, approved_at
)

profile_documents (
  id, user_id, document_type, file_path,
  status, superseded_by, uploaded_at, verified_at
)

verification_upgrades (
  id, user_id, current_tier, requested_tier,
  additional_documents, status, requested_at, 
  reviewed_at, admin_notes
)
```

### External Integrations
- **MOC API**: Real-time CR validation for changes
- **ZATCA API**: VAT number verification
- **Document Storage**: AWS S3 with versioning enabled
- **Notification Service**: Email/SMS for change confirmations
- **Audit Service**: Change tracking and compliance logging

### Security Implementation
- **Change Authorization**: Role-based permissions for different field types
- **Data Validation**: Input sanitization and business rule enforcement
- **Audit Trail**: Complete logging of all profile modifications
- **Document Security**: Encrypted storage with access controls

### Performance Requirements
- **Profile Load Time**: <2 seconds for complete profile data
- **Document Upload**: <30 seconds for 10MB files
- **Change Persistence**: <1 second for non-critical updates
- **Validation Response**: <3 seconds for external API calls

## Integration Dependencies
- **Epic-01 US-003**: Document verification workflow integration
- **Epic-06**: Admin approval workflow for critical changes
- **Epic-07**: Notification system for change alerts
- **Epic-05**: Wallet profile information synchronization

## State Management
- **Frontend State**: Redux Toolkit for profile data management
- **Form State**: React Hook Form with validation schemas
- **Cache Strategy**: React Query for server state synchronization
- **Real-time Updates**: WebSocket for verification status changes

## Error Handling and Recovery
- **Validation Errors**: Inline field-level error messages
- **Network Errors**: Retry mechanism with exponential backoff
- **Partial Updates**: Optimistic updates with rollback capability
- **File Upload Errors**: Resume capability for large documents

## Monitoring and Analytics
- **Profile Metrics**: Completion rates, update frequency, verification success rates
- **Performance Monitoring**: Response times, error rates, user engagement
- **Business Intelligence**: Profile optimization recommendations, tier upgrade patterns