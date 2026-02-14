# US-027: User Verification and Approval - System Location

## Frontend Implementation

### Next.js 14 Application Structure
```
/src/app/admin/
├── verification/
│   ├── page.tsx                    # Main verification dashboard
│   ├── queue/
│   │   ├── page.tsx                # Verification queue view
│   │   └── [id]/
│   │       ├── page.tsx            # Individual verification detail
│   │       └── documents/
│   │           └── page.tsx        # Document review interface
│   ├── bulk/
│   │   └── page.tsx                # Bulk operations interface
│   ├── analytics/
│   │   └── page.tsx                # Verification analytics
│   └── components/
│       ├── VerificationQueue.tsx   # Queue management component
│       ├── DocumentViewer.tsx      # PDF document viewer
│       ├── CompanyVerification.tsx # Company-specific verification
│       ├── VendorVerification.tsx  # Vendor/individual verification
│       ├── BulkOperations.tsx      # Bulk action component
│       └── APIIntegrationPanel.tsx # Government API status
```

### React Components Location
- **Path**: `/src/components/admin/verification/`
- **Key Components**:
  - `VerificationCard.tsx` - Individual verification item display
  - `DocumentAnnotation.tsx` - Document annotation tools
  - `RiskAssessment.tsx` - Risk scoring display
  - `ComplianceChecker.tsx` - Automated compliance validation
  - `CommunicationPanel.tsx` - User communication interface

### TypeScript Interfaces
- **Path**: `/src/types/admin/verification.ts`
- **Key Interfaces**:
  ```typescript
  interface VerificationItem {
    id: string;
    type: 'company' | 'vendor' | 'individual';
    status: VerificationStatus;
    submissionDate: Date;
    priority: 'high' | 'medium' | 'low';
    documents: DocumentInfo[];
    complianceScore: number;
    assignedOfficer?: string;
  }
  
  interface VerificationDecision {
    decision: 'approve' | 'reject' | 'conditional';
    reason?: string;
    requirements?: string[];
    reviewerNotes: string;
    escalationRequired: boolean;
  }
  ```

## Backend API Implementation

### Node.js API Structure
```
/src/api/admin/verification/
├── queue/
│   ├── index.ts                # GET /api/admin/verification/queue
│   ├── [id].ts                 # GET /api/admin/verification/queue/[id]
│   └── assign.ts               # POST /api/admin/verification/assign
├── documents/
│   ├── [id].ts                 # GET /api/admin/verification/documents/[id]
│   ├── annotations.ts          # POST /api/admin/verification/annotations
│   └── download.ts             # GET /api/admin/verification/download/[id]
├── decisions/
│   ├── approve.ts              # POST /api/admin/verification/approve
│   ├── reject.ts               # POST /api/admin/verification/reject
│   └── conditional.ts          # POST /api/admin/verification/conditional
├── bulk/
│   ├── approve.ts              # POST /api/admin/verification/bulk/approve
│   ├── reject.ts               # POST /api/admin/verification/bulk/reject
│   └── assign.ts               # POST /api/admin/verification/bulk/assign
└── integration/
    ├── moc.ts                  # POST /api/admin/verification/moc/verify
    ├── zatca.ts                # POST /api/admin/verification/zatca/verify
    └── government.ts           # POST /api/admin/verification/government/sync
```

### API Endpoints

#### Verification Queue Management
```
GET /api/admin/verification/queue
GET /api/admin/verification/queue/{id}
POST /api/admin/verification/queue/filter
PUT /api/admin/verification/queue/{id}/assign
GET /api/admin/verification/queue/stats
```

#### Document Management
```
GET /api/admin/verification/documents/{id}/preview
POST /api/admin/verification/documents/{id}/annotations
GET /api/admin/verification/documents/{id}/download
PUT /api/admin/verification/documents/{id}/validate
```

#### Verification Decisions
```
POST /api/admin/verification/decisions/approve
POST /api/admin/verification/decisions/reject
POST /api/admin/verification/decisions/conditional
GET /api/admin/verification/decisions/history/{userId}
```

#### Government Integration
```
POST /api/admin/verification/moc/company-lookup
POST /api/admin/verification/zatca/vat-status
POST /api/admin/verification/moi/identity-verify
GET /api/admin/verification/integration/status
```

## Database Schema

### PostgreSQL Tables

#### Verification Queue
```sql
CREATE TABLE verification_queue (
    id SERIAL PRIMARY KEY,
    user_id INTEGER NOT NULL REFERENCES users(id),
    verification_type VARCHAR(20) NOT NULL CHECK (verification_type IN ('company', 'vendor', 'individual')),
    status VARCHAR(20) DEFAULT 'pending' CHECK (status IN ('pending', 'in_review', 'approved', 'rejected', 'conditional')),
    priority VARCHAR(10) DEFAULT 'medium' CHECK (priority IN ('high', 'medium', 'low')),
    submission_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    assigned_officer_id INTEGER REFERENCES admin_users(id),
    deadline_date TIMESTAMP,
    compliance_score DECIMAL(5,2),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_status_priority (status, priority),
    INDEX idx_assigned_officer (assigned_officer_id),
    INDEX idx_submission_date (submission_date)
);
```

#### Document Submissions
```sql
CREATE TABLE document_submissions (
    id SERIAL PRIMARY KEY,
    verification_id INTEGER NOT NULL REFERENCES verification_queue(id),
    document_type VARCHAR(100) NOT NULL,
    file_path TEXT NOT NULL,
    original_filename VARCHAR(255),
    file_size BIGINT,
    mime_type VARCHAR(100),
    upload_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    verification_status VARCHAR(20) DEFAULT 'pending',
    authenticity_score DECIMAL(5,2),
    expiry_date DATE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_verification_id (verification_id),
    INDEX idx_document_type (document_type),
    INDEX idx_verification_status (verification_status)
);
```

#### Verification Decisions
```sql
CREATE TABLE verification_decisions (
    id SERIAL PRIMARY KEY,
    verification_id INTEGER NOT NULL REFERENCES verification_queue(id),
    decision VARCHAR(20) NOT NULL CHECK (decision IN ('approve', 'reject', 'conditional')),
    decision_reason TEXT,
    reviewer_id INTEGER NOT NULL REFERENCES admin_users(id),
    review_notes TEXT,
    conditional_requirements TEXT[],
    escalation_required BOOLEAN DEFAULT false,
    decision_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    appeal_deadline DATE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_verification_id (verification_id),
    INDEX idx_reviewer_id (reviewer_id),
    INDEX idx_decision_date (decision_date)
);
```

#### Government API Verifications
```sql
CREATE TABLE government_api_verifications (
    id SERIAL PRIMARY KEY,
    verification_id INTEGER NOT NULL REFERENCES verification_queue(id),
    api_source VARCHAR(50) NOT NULL,
    request_data JSONB,
    response_data JSONB,
    verification_result VARCHAR(20),
    api_response_time INTEGER,
    error_message TEXT,
    verified_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_verification_id (verification_id),
    INDEX idx_api_source (api_source),
    INDEX idx_verified_at (verified_at)
);
```

#### Document Annotations
```sql
CREATE TABLE document_annotations (
    id SERIAL PRIMARY KEY,
    document_id INTEGER NOT NULL REFERENCES document_submissions(id),
    reviewer_id INTEGER NOT NULL REFERENCES admin_users(id),
    annotation_type VARCHAR(20) CHECK (annotation_type IN ('highlight', 'comment', 'flag', 'approval')),
    page_number INTEGER NOT NULL,
    coordinates JSONB,
    content TEXT,
    color VARCHAR(7),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_document_id (document_id),
    INDEX idx_reviewer_id (reviewer_id)
);
```

### Database Views

#### Verification Dashboard View
```sql
CREATE VIEW vw_verification_dashboard AS
SELECT 
    vq.id,
    vq.user_id,
    u.company_name,
    u.email,
    vq.verification_type,
    vq.status,
    vq.priority,
    vq.submission_date,
    vq.assigned_officer_id,
    au.name as officer_name,
    vq.compliance_score,
    COUNT(ds.id) as document_count,
    AVG(ds.authenticity_score) as avg_authenticity_score,
    CASE 
        WHEN vq.deadline_date < CURRENT_TIMESTAMP THEN true 
        ELSE false 
    END as is_overdue
FROM verification_queue vq
LEFT JOIN users u ON vq.user_id = u.id
LEFT JOIN admin_users au ON vq.assigned_officer_id = au.id
LEFT JOIN document_submissions ds ON vq.id = ds.verification_id
GROUP BY vq.id, u.company_name, u.email, au.name;
```

## Services and Business Logic

### Verification Service
- **Path**: `/src/services/admin/verificationService.ts`
- **Responsibilities**:
  - Queue management and prioritization
  - Document processing and validation
  - Government API integration
  - Compliance scoring calculation
  - Decision workflow management

### Document Processing Service
- **Path**: `/src/services/admin/documentProcessingService.ts`
- **Functions**:
  ```typescript
  class DocumentProcessingService {
    async validateDocument(documentId: string): Promise<ValidationResult>
    async extractTextFromPDF(fileBuffer: Buffer): Promise<string>
    async verifyDocumentAuthenticity(documentData: DocumentData): Promise<AuthenticityScore>
    async generateThumbnails(documentId: string): Promise<string[]>
    async annotateDocument(documentId: string, annotation: Annotation): Promise<void>
  }
  ```

### Government Integration Service
- **Path**: `/src/services/external/governmentIntegrationService.ts`
- **Integration Points**:
  - MOC API for company verification
  - ZATCA API for VAT status
  - MOI API for identity verification
  - GOSI API for employment verification
  - SAMA API for financial institution checks

## External Integrations

### Ministry of Commerce (MOC) Integration
- **Endpoint**: `https://api.moc.gov.sa/v1/companies/verify`
- **Service**: `/src/services/external/mocService.ts`
- **Authentication**: OAuth 2.0 with government certificate
- **Rate Limits**: 500 requests/hour per admin user
- **Data Sync**: Real-time verification with fallback caching

### ZATCA Integration
- **Endpoint**: `https://gw-fatoora.zatca.gov.sa/e-invoicing/taxpayers/`
- **Service**: `/src/services/external/zatcaService.ts`
- **Authentication**: Certificate-based with API key
- **Functions**: VAT registration verification, tax status check

### Ministry of Interior (MOI) Integration
- **Endpoint**: `https://api.moi.gov.sa/v2/identity/verify`
- **Service**: `/src/services/external/moiService.ts`
- **Authentication**: Government security certificate
- **Functions**: National ID verification, Iqama status check

## File Storage and Management

### AWS S3 Document Storage
```
s3://fa3al-documents-prod/
├── verification/
│   ├── submissions/
│   │   ├── {userId}/
│   │   │   ├── commercial_registration/
│   │   │   ├── vat_certificate/
│   │   │   ├── bank_certificate/
│   │   │   └── authorization_docs/
│   │   └── thumbnails/
│   └── processed/
│       ├── annotations/
│       └── extracted_text/
```

### Document Service
- **Path**: `/src/services/storage/documentStorageService.ts`
- **Features**:
  - Secure upload with virus scanning
  - Automatic thumbnail generation
  - OCR text extraction
  - Encryption at rest
  - Access logging and audit trail

## Notification and Communication

### Email Service Integration
- **Service**: AWS SES
- **Templates**: `/src/templates/verification/`
  - `approval_notification.html`
  - `rejection_notification.html`
  - `conditional_approval.html`
  - `document_request.html`

### SMS Service Integration
- **Service**: Local SMS gateway (STC/Mobily)
- **Path**: `/src/services/communication/smsService.ts`
- **Templates**: Arabic and English templates for all notification types

## Real-time Updates

### WebSocket Implementation
- **Path**: `/src/services/websocket/verificationSocket.ts`
- **Events**:
  - `verification:status-update`
  - `verification:new-submission`
  - `verification:assignment-change`
  - `verification:api-integration-status`

### Server-Sent Events (SSE)
- **Endpoint**: `/api/admin/verification/events`
- **Events**: Real-time queue updates, API status changes

## Security Implementation

### Role-Based Access Control
- **Middleware**: `/src/middleware/admin/verificationAuthMiddleware.ts`
- **Roles**:
  - `verification_officer`: Basic verification permissions
  - `senior_verification_officer`: Advanced permissions + escalation handling
  - `verification_manager`: All permissions + analytics access

### Document Security
- **Encryption**: AES-256 for stored documents
- **Access Control**: Signed URLs for document access
- **Audit Trail**: All document access logged
- **Retention Policy**: Automated deletion after regulatory retention period

## Monitoring and Logging

### Performance Monitoring
- **Service**: AWS CloudWatch + Custom metrics
- **Metrics**:
  - Verification processing time by type
  - API response times for government integrations
  - Document upload success rates
  - Queue processing throughput

### Audit Logging
- **Service**: `/src/services/audit/verificationAuditLogger.ts`
- **Events**: All verification decisions, document access, API calls
- **Storage**: PostgreSQL + AWS CloudTrail
- **Retention**: 10 years for regulatory compliance

### Error Tracking
- **Service**: Sentry integration
- **Scope**: Verification workflow errors, API integration failures
- **Alerting**: Immediate notification for critical verification system failures