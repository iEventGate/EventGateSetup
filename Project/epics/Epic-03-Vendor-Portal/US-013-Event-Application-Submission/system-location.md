# US-013: Event Application Submission - System Location

## Technical Implementation Details

### Frontend Implementation
- **Framework**: Next.js 14 with React 18 and TypeScript
- **Location**: `/src/pages/vendor/events/[eventId]/apply`
- **Main Components**: `/src/components/vendor/applications/`
  - `ApplicationForm.tsx` - Main application form container
  - `VendorInformationSection.tsx` - Vendor details section
  - `ProposalDetailsSection.tsx` - Proposal and technical content
  - `PricingSection.tsx` - Pricing and financial information
  - `DocumentUploadSection.tsx` - File upload management
  - `TermsAndConditions.tsx` - Terms acceptance
  - `ApplicationReview.tsx` - Final review before submission
  - `ProgressIndicator.tsx` - Form completion tracking
  - `DraftSaveManager.tsx` - Auto-save functionality
  - `FileUploadManager.tsx` - Advanced file handling

### Form State Management
- **Library**: React Hook Form with Zod validation
- **State Location**: `/src/hooks/useApplicationForm.ts`
- **Validation Schema**: `/src/schemas/applicationSchema.ts`
- **Auto-save**: Custom hook for draft management
- **File Management**: Separate state management for uploads

### Backend Services
- **API Endpoints**: `/api/v1/vendor/applications`
- **Service Location**: `/src/services/applicationService.js`
- **Controllers**: `/src/controllers/vendor/applicationController.js`
- **File Processing**: `/src/services/fileProcessingService.js`
- **Validation**: `/src/middleware/applicationValidation.js`

### Database Schema
- **Primary Tables**:
  - `applications` - Main application data
  - `application_documents` - Uploaded file metadata
  - `application_drafts` - Draft application storage
  - `application_history` - Status change tracking
  - `application_communications` - Clarification exchanges
  - `application_validations` - Validation results and scores

```sql
CREATE TABLE applications (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    vendor_id UUID NOT NULL REFERENCES vendors(id),
    event_id UUID NOT NULL REFERENCES events(id),
    reference_number VARCHAR(20) UNIQUE NOT NULL,
    status application_status DEFAULT 'draft',
    submitted_at TIMESTAMP,
    proposal_data JSONB NOT NULL,
    pricing_data JSONB NOT NULL,
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW(),
    UNIQUE(vendor_id, event_id)
);
```

### File Upload System
- **Storage**: Amazon S3 with intelligent tiering
- **Processing Pipeline**:
  - Virus scanning (ClamAV integration)
  - File type validation
  - Size and quality checks
  - Thumbnail generation for images
  - Text extraction for search
- **CDN**: CloudFront for fast file delivery
- **Security**: Signed URLs with time-based expiry

### API Endpoints
```
POST /api/v1/vendor/applications/draft
PUT /api/v1/vendor/applications/draft/:id
GET /api/v1/vendor/applications/draft/:id
DELETE /api/v1/vendor/applications/draft/:id

POST /api/v1/vendor/applications/:eventId/submit
GET /api/v1/vendor/applications/:id
PUT /api/v1/vendor/applications/:id/withdraw

POST /api/v1/vendor/applications/:id/documents
GET /api/v1/vendor/applications/:id/documents/:documentId
DELETE /api/v1/vendor/applications/:id/documents/:documentId

GET /api/v1/vendor/applications/history
POST /api/v1/vendor/applications/:id/clarification-response
```

### Real-time Features
- **Auto-save**: Every 30 seconds during active editing
- **WebSocket Events**: 
  - `application_auto_saved` - Draft save confirmation
  - `application_submitted` - Submission confirmation
  - `clarification_requested` - New clarification request
  - `status_updated` - Application status change
- **Progress Tracking**: Real-time form completion percentage
- **Collaboration**: Multiple users can work on draft (with conflict resolution)

### Validation Framework
- **Client-side**: Zod schema validation with real-time feedback
- **Server-side**: Express-validator with custom rules
- **File Validation**: Custom middleware for file type and content validation
- **Business Rules**: Separate validation layer for business logic
- **Cross-field Validation**: Validation rules that span multiple form sections

```typescript
const applicationSchema = z.object({
  vendorInfo: z.object({
    contactPerson: z.string().min(2).max(100),
    contactEmail: z.string().email(),
    contactPhone: z.string().regex(/^(\+966|0)?[5-9][0-9]{8}$/),
  }),
  proposal: z.object({
    executiveSummary: z.string().min(100).max(1000),
    detailedProposal: z.string().min(500).max(10000),
    deliverables: z.string().min(50).max(3000),
  }),
  pricing: z.object({
    totalAmount: z.number().min(1000).positive(),
    paymentTerms: z.enum(['upfront', '50-50', 'milestone', 'completion']),
    priceValidity: z.number().min(30).max(365),
  })
});
```

### Security Implementation
- **Authentication**: JWT token validation for all operations
- **Authorization**: Vendor ownership verification for applications
- **CSRF Protection**: CSRF tokens for all form submissions
- **Rate Limiting**: 
  - Application submissions: 10 per hour per vendor
  - Draft saves: 120 per hour per vendor
  - File uploads: 50 per hour per vendor
- **Input Sanitization**: XSS prevention and SQL injection protection

### Performance Optimization
- **Database Indices**:
  ```sql
  CREATE INDEX idx_applications_vendor_status ON applications(vendor_id, status);
  CREATE INDEX idx_applications_event_submitted ON applications(event_id, submitted_at);
  CREATE INDEX idx_applications_reference ON applications(reference_number);
  ```
- **Caching Strategy**:
  - Form schemas cached in Redis (1 hour)
  - Draft applications cached (15 minutes)
  - Event requirements cached (30 minutes)
- **File Upload Optimization**: 
  - Multipart upload for large files
  - Client-side compression for images
  - Progressive upload with resume capability

### Error Handling and Recovery
- **Network Interruption**: Automatic retry with exponential backoff
- **File Upload Failures**: Chunk-based upload with recovery
- **Form Validation**: Real-time validation with clear error messages
- **Draft Corruption**: Multiple backup versions of drafts
- **System Failures**: Graceful degradation with offline capabilities

### Integration Points
- **Event Management**: Real-time event data synchronization
- **Document Verification**: Integration with document validation service
- **Vendor Profile**: Live sync with vendor profile data
- **Payment System**: Integration for application fees (future enhancement)
- **Notification Service**: Email and SMS confirmations
- **Analytics Service**: Application completion funnel tracking

### Mobile Optimization
- **Progressive Web App**: Offline draft saving capability
- **Touch Optimization**: Touch-friendly form controls and file uploads
- **Camera Integration**: Direct photo upload for mobile users
- **Responsive Design**: Optimized layouts for all screen sizes
- **Performance**: Lazy loading and code splitting for mobile networks

### Monitoring and Analytics
- **Application Metrics**:
  - Form completion rates by section
  - Average time to complete application
  - Common validation errors and drop-off points
  - File upload success rates
- **Performance Monitoring**:
  - API response times
  - File upload speeds
  - Form rendering performance
  - Error rates and types
- **User Experience Analytics**:
  - Heat maps for form interactions
  - A/B testing for form layouts
  - User journey analysis
  - Conversion optimization

### Testing Strategy
- **Unit Tests**: Jest for component and utility testing (>90% coverage)
- **Integration Tests**: Supertest for API endpoint testing
- **E2E Tests**: Playwright for complete application flow testing
- **Performance Tests**: Artillery for load testing application submission
- **Accessibility Tests**: Axe-core for WCAG compliance
- **File Upload Tests**: Testing various file types and sizes

### Compliance and Audit
- **Data Retention**: 7-year retention policy for legal compliance
- **Audit Logging**: Complete audit trail of all application changes
- **GDPR Compliance**: Right to export and delete application data
- **Digital Signatures**: Legal validity of electronic submissions
- **Backup and Recovery**: Daily encrypted backups with point-in-time recovery

### Deployment and Infrastructure
- **Containerization**: Docker containers with Kubernetes orchestration
- **Auto-scaling**: Horizontal scaling based on application submission volume
- **Load Balancing**: Application Load Balancer with health checks
- **Database**: PostgreSQL with read replicas for query optimization
- **File Storage**: S3 with lifecycle policies for cost optimization
- **CDN**: Global content delivery for file downloads
- **Monitoring**: CloudWatch for infrastructure monitoring and alerting