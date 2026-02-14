# US-030: Dispute Resolution - System Location

## Frontend Implementation

### Next.js 14 Application Structure
```
/src/app/admin/
├── disputes/
│   ├── page.tsx                    # Main dispute dashboard
│   ├── layout.tsx                  # Dispute resolution layout
│   ├── cases/
│   │   ├── page.tsx                # Case management list
│   │   ├── new/
│   │   │   └── page.tsx            # Create new case
│   │   └── [caseId]/
│   │       ├── page.tsx            # Case details
│   │       ├── evidence/
│   │       │   └── page.tsx        # Evidence management
│   │       ├── communication/
│   │       │   └── page.tsx        # Party communication
│   │       ├── mediation/
│   │       │   └── page.tsx        # Mediation scheduling
│   │       ├── resolution/
│   │       │   └── page.tsx        # Resolution decision
│   │       └── appeal/
│   │           └── page.tsx        # Appeal management
│   ├── analytics/
│   │   ├── page.tsx                # Dispute analytics
│   │   ├── performance/
│   │   │   └── page.tsx            # Performance metrics
│   │   └── reports/
│   │       └── page.tsx            # Reporting interface
│   ├── workflow/
│   │   ├── page.tsx                # Workflow management
│   │   ├── assignment/
│   │   │   └── page.tsx            # Case assignment
│   │   └── escalation/
│   │       └── page.tsx            # Escalation management
│   └── components/
│       ├── DisputeDashboard.tsx    # Main dashboard component
│       ├── CaseDetailsCard.tsx     # Case information display
│       ├── EvidenceManager.tsx     # Evidence handling
│       ├── CommunicationPanel.tsx  # Party communication
│       ├── MediationScheduler.tsx  # Mediation tools
│       ├── ResolutionInterface.tsx # Decision interface
│       └── AppealProcessor.tsx     # Appeal handling
```

### React Components Location
- **Path**: `/src/components/admin/disputes/`
- **Key Components**:
  - `DisputeOverview.tsx` - Overview and metrics display
  - `CaseWorkflow.tsx` - Case workflow management
  - `PartyManagement.tsx` - Involved parties interface
  - `DocumentViewer.tsx` - Evidence and document viewer
  - `TimelineComponent.tsx` - Case timeline visualization

### TypeScript Interfaces
- **Path**: `/src/types/admin/disputes.ts`
- **Key Interfaces**:
  ```typescript
  interface DisputeCase {
    id: string;
    caseNumber: string;
    title: string;
    category: DisputeCategory;
    priority: Priority;
    status: CaseStatus;
    parties: Party[];
    disputeAmount?: number;
    submissionDate: Date;
    targetResolutionDate: Date;
    assignedOfficer: string;
    evidence: Evidence[];
    communications: Communication[];
  }
  
  interface DisputeResolution {
    caseId: string;
    resolutionType: ResolutionType;
    decision: string;
    reasoning: string;
    financialSettlement?: FinancialSettlement;
    remedialActions: string[];
    implementationDeadline: Date;
    resolverId: string;
    resolutionDate: Date;
  }
  ```

## Backend API Implementation

### Node.js API Structure
```
/src/api/admin/disputes/
├── dashboard/
│   ├── overview.ts             # GET /api/admin/disputes/dashboard/overview
│   ├── metrics.ts              # GET /api/admin/disputes/dashboard/metrics
│   └── workload.ts             # GET /api/admin/disputes/dashboard/workload
├── cases/
│   ├── index.ts                # GET/POST /api/admin/disputes/cases
│   ├── [caseId].ts             # GET/PUT /api/admin/disputes/cases/[id]
│   ├── assign.ts               # POST /api/admin/disputes/cases/assign
│   ├── escalate.ts             # POST /api/admin/disputes/cases/escalate
│   └── timeline.ts             # GET /api/admin/disputes/cases/[id]/timeline
├── evidence/
│   ├── upload.ts               # POST /api/admin/disputes/evidence/upload
│   ├── [evidenceId].ts         # GET/PUT/DELETE /api/admin/disputes/evidence/[id]
│   ├── verify.ts               # POST /api/admin/disputes/evidence/verify
│   └── download.ts             # GET /api/admin/disputes/evidence/download/[id]
├── communication/
│   ├── messages.ts             # GET/POST /api/admin/disputes/communication/messages
│   ├── send.ts                 # POST /api/admin/disputes/communication/send
│   ├── templates.ts            # GET /api/admin/disputes/communication/templates
│   └── notifications.ts       # POST /api/admin/disputes/communication/notifications
├── mediation/
│   ├── sessions.ts             # GET/POST /api/admin/disputes/mediation/sessions
│   ├── schedule.ts             # POST /api/admin/disputes/mediation/schedule
│   ├── [sessionId].ts          # GET/PUT /api/admin/disputes/mediation/sessions/[id]
│   └── outcomes.ts             # POST /api/admin/disputes/mediation/outcomes
├── resolution/
│   ├── decisions.ts            # GET/POST /api/admin/disputes/resolution/decisions
│   ├── settlements.ts          # POST /api/admin/disputes/resolution/settlements
│   ├── implement.ts            # POST /api/admin/disputes/resolution/implement
│   └── monitoring.ts           # GET /api/admin/disputes/resolution/monitoring
├── appeals/
│   ├── index.ts                # GET/POST /api/admin/disputes/appeals
│   ├── review.ts               # PUT /api/admin/disputes/appeals/review
│   ├── decisions.ts            # POST /api/admin/disputes/appeals/decisions
│   └── [appealId].ts           # GET /api/admin/disputes/appeals/[id]
├── workflow/
│   ├── status.ts               # GET/PUT /api/admin/disputes/workflow/status
│   ├── routing.ts              # POST /api/admin/disputes/workflow/routing
│   └── automation.ts           # GET/PUT /api/admin/disputes/workflow/automation
└── reporting/
    ├── performance.ts          # GET /api/admin/disputes/reporting/performance
    ├── compliance.ts           # GET /api/admin/disputes/reporting/compliance
    ├── generate.ts             # POST /api/admin/disputes/reporting/generate
    └── export.ts               # GET /api/admin/disputes/reporting/export/[id]
```

### API Endpoints

#### Case Management
```
GET /api/admin/disputes/cases
POST /api/admin/disputes/cases
GET /api/admin/disputes/cases/{id}
PUT /api/admin/disputes/cases/{id}
POST /api/admin/disputes/cases/{id}/assign
POST /api/admin/disputes/cases/{id}/escalate
```

#### Evidence Management
```
POST /api/admin/disputes/evidence/upload
GET /api/admin/disputes/evidence/{id}
PUT /api/admin/disputes/evidence/{id}/verify
DELETE /api/admin/disputes/evidence/{id}
GET /api/admin/disputes/evidence/download/{id}
```

#### Communication and Mediation
```
GET /api/admin/disputes/communication/messages/{caseId}
POST /api/admin/disputes/communication/send
POST /api/admin/disputes/mediation/schedule
GET /api/admin/disputes/mediation/sessions
```

#### Resolution and Appeals
```
POST /api/admin/disputes/resolution/decisions
POST /api/admin/disputes/resolution/settlements
GET /api/admin/disputes/appeals
POST /api/admin/disputes/appeals/review
```

## Database Schema

### PostgreSQL Tables

#### Dispute Cases
```sql
CREATE TABLE dispute_cases (
    id SERIAL PRIMARY KEY,
    case_number VARCHAR(50) UNIQUE NOT NULL,
    title VARCHAR(500) NOT NULL,
    description TEXT,
    dispute_category VARCHAR(100) NOT NULL,
    dispute_subcategory VARCHAR(100),
    priority VARCHAR(20) DEFAULT 'medium' CHECK (priority IN ('high', 'medium', 'low')),
    status VARCHAR(50) DEFAULT 'open' CHECK (status IN ('open', 'in_progress', 'mediation', 'resolved', 'closed', 'appealed')),
    dispute_amount DECIMAL(15,2),
    currency CHAR(3) DEFAULT 'SAR',
    submission_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    target_resolution_date DATE,
    actual_resolution_date TIMESTAMP,
    assigned_officer_id INTEGER REFERENCES admin_users(id),
    escalation_level INTEGER DEFAULT 1,
    requires_legal_review BOOLEAN DEFAULT false,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_case_number (case_number),
    INDEX idx_status (status),
    INDEX idx_assigned_officer (assigned_officer_id),
    INDEX idx_submission_date (submission_date)
);
```

#### Dispute Parties
```sql
CREATE TABLE dispute_parties (
    id SERIAL PRIMARY KEY,
    case_id INTEGER NOT NULL REFERENCES dispute_cases(id),
    user_id INTEGER REFERENCES users(id),
    party_type VARCHAR(20) NOT NULL CHECK (party_type IN ('complainant', 'respondent', 'witness', 'third_party')),
    party_name VARCHAR(255) NOT NULL,
    contact_email VARCHAR(255),
    contact_phone VARCHAR(20),
    legal_representative VARCHAR(255),
    is_primary BOOLEAN DEFAULT false,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_case_id (case_id),
    INDEX idx_user_id (user_id),
    INDEX idx_party_type (party_type)
);
```

#### Evidence Management
```sql
CREATE TABLE case_evidence (
    id SERIAL PRIMARY KEY,
    case_id INTEGER NOT NULL REFERENCES dispute_cases(id),
    evidence_type VARCHAR(50) NOT NULL,
    title VARCHAR(255) NOT NULL,
    description TEXT,
    file_path TEXT,
    file_name VARCHAR(255),
    file_size BIGINT,
    mime_type VARCHAR(100),
    submitted_by_party_id INTEGER REFERENCES dispute_parties(id),
    submitted_by_admin_id INTEGER REFERENCES admin_users(id),
    evidence_date DATE,
    is_confidential BOOLEAN DEFAULT false,
    verification_status VARCHAR(20) DEFAULT 'pending',
    verified_by INTEGER REFERENCES admin_users(id),
    verified_at TIMESTAMP,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_case_id (case_id),
    INDEX idx_evidence_type (evidence_type),
    INDEX idx_verification_status (verification_status)
);
```

#### Communication Log
```sql
CREATE TABLE dispute_communications (
    id SERIAL PRIMARY KEY,
    case_id INTEGER NOT NULL REFERENCES dispute_cases(id),
    sender_type VARCHAR(20) CHECK (sender_type IN ('admin', 'party', 'system')),
    sender_id INTEGER,
    recipient_type VARCHAR(20) CHECK (recipient_type IN ('admin', 'party', 'all_parties')),
    recipient_ids INTEGER[],
    subject VARCHAR(500),
    message_body TEXT NOT NULL,
    message_type VARCHAR(50) DEFAULT 'general',
    priority VARCHAR(20) DEFAULT 'medium',
    is_confidential BOOLEAN DEFAULT false,
    requires_translation BOOLEAN DEFAULT false,
    attachments JSONB,
    read_status JSONB DEFAULT '{}',
    sent_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_case_id (case_id),
    INDEX idx_sender_type (sender_type),
    INDEX idx_sent_at (sent_at)
);
```

#### Mediation Sessions
```sql
CREATE TABLE mediation_sessions (
    id SERIAL PRIMARY KEY,
    case_id INTEGER NOT NULL REFERENCES dispute_cases(id),
    session_type VARCHAR(20) CHECK (session_type IN ('virtual', 'physical', 'phone')),
    scheduled_date TIMESTAMP NOT NULL,
    duration_minutes INTEGER DEFAULT 60,
    location TEXT,
    video_conference_url TEXT,
    mediator_id INTEGER REFERENCES admin_users(id),
    participants JSONB,
    agenda TEXT,
    session_status VARCHAR(20) DEFAULT 'scheduled',
    outcome_summary TEXT,
    next_steps TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_case_id (case_id),
    INDEX idx_scheduled_date (scheduled_date),
    INDEX idx_mediator_id (mediator_id)
);
```

#### Dispute Resolutions
```sql
CREATE TABLE dispute_resolutions (
    id SERIAL PRIMARY KEY,
    case_id INTEGER NOT NULL REFERENCES dispute_cases(id),
    resolution_type VARCHAR(50) NOT NULL,
    decision_summary TEXT NOT NULL,
    detailed_reasoning TEXT NOT NULL,
    legal_basis TEXT,
    financial_settlement_amount DECIMAL(15,2),
    settlement_currency CHAR(3) DEFAULT 'SAR',
    settlement_recipient INTEGER REFERENCES dispute_parties(id),
    remedial_actions TEXT[],
    implementation_deadline DATE,
    monitoring_required BOOLEAN DEFAULT false,
    resolved_by INTEGER NOT NULL REFERENCES admin_users(id),
    approved_by INTEGER REFERENCES admin_users(id),
    resolution_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    is_final BOOLEAN DEFAULT false,
    INDEX idx_case_id (case_id),
    INDEX idx_resolution_type (resolution_type),
    INDEX idx_resolved_by (resolved_by)
);
```

#### Appeal Management
```sql
CREATE TABLE dispute_appeals (
    id SERIAL PRIMARY KEY,
    original_case_id INTEGER NOT NULL REFERENCES dispute_cases(id),
    original_resolution_id INTEGER NOT NULL REFERENCES dispute_resolutions(id),
    appeal_case_number VARCHAR(50) UNIQUE NOT NULL,
    appellant_party_id INTEGER NOT NULL REFERENCES dispute_parties(id),
    appeal_grounds TEXT NOT NULL,
    appeal_description TEXT NOT NULL,
    new_evidence_submitted BOOLEAN DEFAULT false,
    requested_outcome TEXT,
    appeal_fee_paid DECIMAL(10,2),
    appeal_status VARCHAR(20) DEFAULT 'submitted',
    assigned_reviewer_id INTEGER REFERENCES admin_users(id),
    review_deadline DATE,
    appeal_decision VARCHAR(50),
    appeal_outcome TEXT,
    costs_allocation JSONB,
    submitted_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    reviewed_at TIMESTAMP,
    INDEX idx_original_case_id (original_case_id),
    INDEX idx_appellant_party_id (appellant_party_id),
    INDEX idx_appeal_status (appeal_status)
);
```

### Database Views

#### Dispute Dashboard View
```sql
CREATE VIEW vw_dispute_dashboard AS
SELECT 
    dc.status,
    dc.priority,
    COUNT(*) as case_count,
    AVG(EXTRACT(EPOCH FROM (COALESCE(dc.actual_resolution_date, CURRENT_TIMESTAMP) - dc.submission_date)) / 86400) as avg_resolution_days,
    COUNT(CASE WHEN dc.target_resolution_date < CURRENT_DATE AND dc.status NOT IN ('resolved', 'closed') THEN 1 END) as overdue_cases
FROM dispute_cases dc
WHERE dc.created_at >= CURRENT_DATE - INTERVAL '90 days'
GROUP BY dc.status, dc.priority;
```

## Services and Business Logic

### Dispute Management Service
- **Path**: `/src/services/admin/disputeManagementService.ts`
- **Responsibilities**:
  - Case lifecycle management
  - Workflow automation and routing
  - SLA monitoring and escalation
  - Performance metrics calculation

### Evidence Service
- **Path**: `/src/services/admin/evidenceService.ts`
- **Functions**:
  ```typescript
  class EvidenceService {
    async uploadEvidence(evidenceData: EvidenceUpload): Promise<Evidence>
    async verifyEvidence(evidenceId: string, verifierId: string): Promise<VerificationResult>
    async downloadEvidence(evidenceId: string, userId: string): Promise<Buffer>
    async annotateEvidence(evidenceId: string, annotation: Annotation): Promise<void>
    async generateEvidenceSummary(caseId: string): Promise<EvidenceSummary>
  }
  ```

### Communication Service
- **Path**: `/src/services/admin/disputeCommunicationService.ts`
- **Functions**:
  ```typescript
  class DisputeCommunicationService {
    async sendMessage(messageData: DisputeMessage): Promise<MessageResult>
    async scheduleMediation(sessionData: MediationSession): Promise<SessionResult>
    async generateNotification(notificationData: NotificationData): Promise<void>
    async translateMessage(message: string, targetLanguage: string): Promise<string>
  }
  ```

## File Storage and Management

### AWS S3 Evidence Storage
```
s3://fa3al-disputes-prod/
├── evidence/
│   ├── {caseId}/
│   │   ├── documents/
│   │   ├── images/
│   │   ├── audio/
│   │   └── video/
│   └── verified/
│       └── {caseId}/
├── resolutions/
│   ├── decisions/
│   └── settlements/
└── communications/
    ├── templates/
    └── attachments/
```

### Document Processing Service
- **Path**: `/src/services/storage/disputeDocumentService.ts`
- **Features**:
  - Secure document upload and storage
  - Document verification and integrity checks
  - OCR text extraction for searchability
  - Redaction tools for confidential information

## External Integrations

### Legal Document Management
- **Service**: Integration with legal document management systems
- **Path**: `/src/services/external/legalDocumentService.ts`
- **Functions**: Legal template generation, document authentication

### Translation Services
- **Service**: Google Translate API / Microsoft Translator
- **Path**: `/src/services/external/translationService.ts`
- **Functions**: Arabic-English translation for communications

### Saudi Legal System Integration
- **Service**: Integration with Saudi court systems (future)
- **Path**: `/src/services/external/saudiLegalService.ts`
- **Functions**: Case filing, legal precedent lookup

## Workflow and Automation

### Case Routing Engine
- **Service**: `/src/services/workflow/caseRoutingService.ts`
- **Rules Engine**: Automated case assignment based on type, complexity, and officer workload
- **Escalation**: Automatic escalation for overdue cases

### SLA Monitoring
- **Service**: `/src/services/monitoring/slaMonitoringService.ts`
- **Functions**: Real-time SLA tracking, alert generation, performance reporting

### Automated Notifications
- **Service**: `/src/services/automation/disputeNotificationService.ts`
- **Triggers**: Case updates, deadline reminders, escalation alerts

## Security and Compliance

### Access Control
- **Middleware**: `/src/middleware/admin/disputeAuthMiddleware.ts`
- **Permissions**: Role-based access to cases, evidence, and resolution decisions
- **Audit Trail**: Complete logging of all dispute resolution activities

### Data Privacy
- **Service**: `/src/services/privacy/disputePrivacyService.ts`
- **Functions**: Data anonymization, consent management, right to deletion

### Legal Compliance
- **Service**: `/src/services/compliance/disputeComplianceService.ts`
- **Functions**: Regulatory reporting, legal requirement validation

## Performance Monitoring

### Dispute System Metrics
- **Service**: AWS CloudWatch + Custom metrics
- **Metrics**: Case processing time, resolution rates, customer satisfaction
- **Dashboards**: Real-time performance monitoring for dispute resolution team

### Analytics and Reporting
- **Service**: `/src/services/analytics/disputeAnalyticsService.ts`
- **Reports**: Performance reports, trend analysis, compliance reporting
- **ML Integration**: Predictive analytics for case outcomes and processing times