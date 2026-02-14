# Business Rules: Event Creation and Management

## Event Creation Rules

### BR-001: Event Information Requirements
- Event title must be descriptive and unique within company's active events
- Description must provide sufficient detail for vendor decision-making
- Contract value range must be realistic and based on market research
- Project location must be within Saudi Arabia (initially)
- Event category determines application fee calculation and vendor targeting

### BR-002: Document Management Rules
- Minimum 1 document required (tender specifications or requirements)
- Maximum 20 documents per event (performance limitation)
- Each document limited to 50MB (total event limit: 1GB)
- Supported formats: PDF, DOC, DOCX, XLS, XLSX, JPG, PNG
- Documents automatically watermarked with event ID and company name
- Version control maintained for document updates

### BR-003: Timeline and Deadline Rules
- Application deadline minimum: 48 hours from publication
- Application deadline maximum: 180 days from publication
- Project start date must be at least 7 days after application deadline
- Evaluation period cannot exceed 30 days
- Timeline changes after publication require admin approval if applications exist

## Pricing and Fee Structure Rules

### BR-004: Application Fee Calculation
- **Contract Value <100K SAR**: 150 SAR application fee
- **Contract Value 100K-500K SAR**: 250 SAR application fee
- **Contract Value 500K-1M SAR**: 400 SAR application fee
- **Contract Value >1M SAR**: 500 SAR application fee
- Government entities receive 20% discount on all fees (Phase 1)
- Special categories (healthcare, education) may have custom pricing

### BR-005: Pricing Adjustment Rules
- Companies can request fee adjustments for exceptional circumstances
- Adjustments require admin approval and justification
- Maximum 30% reduction from standard fees
- Fee increases not permitted (fairness policy)
- Adjustment decisions final and logged for audit

## Event Status and Lifecycle Rules

### BR-006: Event Status Transitions
- **Draft → Active**: All required fields completed + admin approval (if required)
- **Active → Closed**: Automatic at deadline OR manual closure
- **Active → Cancelled**: Only with valid business reason + applicant compensation
- **Closed → Awarded**: After evaluation period + vendor selection
- **Cancelled → Archived**: After refund processing completion
- No backward transitions allowed (data integrity)

### BR-007: Event Editing Restrictions
- Draft events: Full editing capability
- Active events with NO applications: Limited editing (non-critical fields)
- Active events with applications: Description clarifications only
- Closed events: No editing allowed (archive only)
- Critical field changes (deadline, value, requirements) trigger vendor notifications

### BR-008: Event Publication Rules
- Events automatically published if all criteria met
- Government events may require additional approval workflow
- High-value events (>1M SAR) flagged for admin review
- Suspected duplicate events require admin clearance
- Publication triggers immediate vendor notification system

## Vendor Targeting and Notification Rules

### BR-009: Vendor Notification Criteria
- Notifications sent to vendors matching required specializations
- Geographic filters applied based on project location
- Vendor tier requirements filter notification list
- Vendors can opt-out of specific categories but not all notifications
- Maximum 5000 vendors notified per event (system limit)

### BR-010: Communication and Q&A Rules
- Public Q&A forum opens with event publication
- Anonymous vendor questions allowed to encourage participation
- Company response time: 48 hours maximum for questions
- Private vendor communications only after application submission
- All communications logged for dispute resolution

## Document Access and Security Rules

### BR-011: Document Access Control
- Public documents visible to all vendors immediately
- Paid access documents available only after application fee payment
- Document download tracking with vendor identification
- Watermarking includes timestamp and vendor ID
- Maximum 3 downloads per document per vendor

### BR-012: Document Security and Compliance
- All documents scanned for malware before storage
- Encryption at rest using AES-256
- Access logs maintained for 2 years minimum
- Automatic deletion of documents after event completion + 1 year
- Compliance with Saudi data protection regulations

## Quality Control and Validation Rules

### BR-013: Event Quality Standards
- Minimum description length: 100 characters
- Required sections: Scope, deliverables, timeline, evaluation criteria
- Automated checks for common issues (unrealistic timelines, unclear requirements)
- Quality score assigned based on completeness and clarity
- Low-quality events flagged for company consultation

### BR-014: Fraud Prevention Rules
- Companies cannot create identical events within 30 days
- Contract values cross-referenced against company profile
- Suspicious patterns (multiple rapid events) trigger admin review
- IP address and behavioral analysis for fraud detection
- Automatic account suspension for confirmed fraudulent activity

## Edge Cases and Exception Handling

### EC-001: System Outage During Event Creation
- Auto-save prevents data loss during creation process
- Draft events recoverable for up to 7 days
- Emergency publishing procedures for critical events
- Vendor notification queuing during service disruptions

### EC-002: Large-Scale Event Management
- Events expecting >500 applications get enhanced infrastructure
- Batch processing for high-volume vendor notifications
- Performance monitoring and scaling triggers
- Priority support for enterprise clients during major events

### EC-003: Regulatory Compliance Events
- Government tenders may have special requirements (Etimad integration)
- Compliance checklists for regulated industries (healthcare, defense)
- Automatic routing to compliance team for sensitive categories
- Enhanced audit trails for government and regulated events