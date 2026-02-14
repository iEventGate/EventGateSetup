# System Location: Document Verification Workflow

## Module Assignment
**Primary Module**: Verification Service  
**Secondary Modules**: Document Management Service, Admin Service, Notification Service

## Technical Implementation

### Frontend Components
- **Admin Interface**: `/src/components/admin/verification/`
  - `VerificationQueue.tsx` - Main queue management
  - `DocumentReviewer.tsx` - Document viewing and annotation
  - `VerificationActions.tsx` - Approve/reject controls
  - `APIStatusIndicator.tsx` - External API status display

- **User Interface**: `/src/components/user/verification/`
  - `DocumentUpload.tsx` - Document upload interface
  - `VerificationStatus.tsx` - Status tracking display
  - `RejectionReasons.tsx` - Rejection details and resubmission

### Backend Services
- **Verification API**: `/api/verification/`
  - `POST /queue` - Add to verification queue
  - `GET /queue` - Admin queue listing
  - `PUT /:id/approve` - Approve verification
  - `PUT /:id/reject` - Reject with reasons
  - `GET /:id/status` - Check verification status

- **External API Integration**: `/api/external/`
  - `POST /moc/validate-cr` - MOC CR validation
  - `POST /zatca/validate-vat` - ZATCA VAT validation
  - `GET /apis/status` - External API health check

### Database Schema
```sql
-- Verification Tables:
verification_queue (
  id, user_id, submission_date, status, 
  auto_check_results, assigned_admin_id, 
  reviewed_at, verification_tier
)

document_reviews (
  id, verification_id, document_id, 
  review_status, rejection_reasons, 
  admin_notes, created_at
)

api_verification_logs (
  id, user_id, api_name, request_data, 
  response_data, status, created_at
)

verification_audit_trail (
  id, verification_id, admin_id, action, 
  previous_status, new_status, notes, timestamp
)
```

### External Integrations
- **MOC API**: Commercial Registration validation
- **ZATCA API**: VAT certificate verification  
- **Document Storage**: AWS S3 with encryption
- **OCR Service**: AWS Textract for document analysis
- **Notification Service**: Email/SMS for status updates

### Security Implementation
- **Role-Based Access**: Only admin users can access verification queue
- **Document Security**: Encrypted storage, access logging
- **API Security**: Rate limiting, authentication tokens
- **Audit Trail**: Complete logging of all verification activities

### Performance Requirements
- **Queue Loading**: <2 seconds for 1000 pending verifications
- **Document Viewer**: <3 seconds to load 10MB PDF
- **API Validation**: <5 seconds per external API call
- **Status Updates**: Real-time via WebSocket connections

## Integration Dependencies
- **Epic-01 US-001**: Company registration triggers verification
- **Epic-01 US-002**: Vendor registration triggers verification  
- **Epic-06**: Admin dashboard hosts verification interface
- **Epic-07**: Notification system for status updates

## Monitoring and Analytics
- **Verification Metrics**: Processing time, approval rates, rejection reasons
- **API Performance**: External service response times, failure rates
- **Admin Productivity**: Reviews per admin, average processing time
- **User Experience**: Time to verification completion, satisfaction scores