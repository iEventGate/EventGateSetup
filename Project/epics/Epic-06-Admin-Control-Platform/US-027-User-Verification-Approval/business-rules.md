# US-027: User Verification and Approval - Business Rules

## General Verification Rules

### BR-027-001: Verification Authority and Access
- Only admin users with "Verification Officer" role can approve/reject applications
- Senior Admin approval required for high-value company registrations (>SAR 10M capital)
- Emergency verification procedures require C-level authorization
- All verification decisions must be completed by licensed verification officers
- Verification officers must complete annual compliance training and certification

### BR-027-002: Processing Time Requirements
- Company verification must be completed within 3 business days
- Individual vendor verification must be completed within 24 hours
- Priority verification (premium users) must be completed within 4 hours
- Incomplete applications must receive feedback within 2 business days
- Appeals must be processed within 5 business days of submission

### BR-027-003: Document Authenticity Standards
- All submitted documents must be original or certified copies
- Document age cannot exceed 6 months from issue date
- Foreign documents require official translation and notarization
- Digital signatures must be verified through ZATCA integration
- Suspicious documents must trigger manual expert review

## Saudi Regulatory Compliance Rules

### BR-027-004: Ministry of Commerce (MOC) Integration
- Commercial Registration verification must use real-time MOC API
- Company status changes must be monitored daily through MOC integration
- Suspended or cancelled CR numbers must trigger immediate account suspension
- MOC verification failure requires manual escalation within 2 hours
- All MOC API calls must be logged for regulatory audit purposes

### BR-027-005: ZATCA VAT Registration Verification
- VAT registration status must be verified for all companies
- Non-VAT registered companies below threshold must provide exemption documentation
- VAT suspension or cancellation must trigger account review
- E-invoicing capability must be verified for Phase 2 compliance
- ZATCA integration must maintain 99.5% uptime during business hours

### BR-027-006: SAMA Financial Institution Verification
- Banks and financial institutions require SAMA license verification
- Fintech companies must provide SAMA Sandbox approval documentation
- Payment service providers must show SAMA authorization
- Investment companies require CMA (Capital Market Authority) registration
- Insurance companies must provide SAMA insurance license

## Identity Verification Rules

### BR-027-007: Saudi National ID Verification
- National ID numbers must be validated against Ministry of Interior database
- ID expiry dates must be checked and flagged if expired within 60 days
- Duplicate ID usage across multiple accounts triggers security investigation
- ID verification must include biometric comparison when available
- Failed ID verification requires manual review by senior officer

### BR-027-008: Iqama and Residency Verification
- Iqama numbers must be verified through MOI residency system
- Iqama expiry must be checked and account flagged if expired
- Sponsor company status must be verified for dependent Iqama holders
- Professional qualification verification required for skilled worker categories
- Residency status changes must trigger account review

### BR-027-009: International User Verification
- Passport verification required for all non-Saudi nationals
- Embassy attestation required for business registration documents
- Foreign company registration must be verified through origin country systems
- Anti-money laundering (AML) checks required for high-risk countries
- Enhanced due diligence required for PEP (Politically Exposed Persons)

## Business Entity Verification Rules

### BR-027-010: Company Size and Type Classification
- Micro enterprises (<SAR 3M revenue): Simplified verification process
- Small enterprises (SAR 3-40M): Standard verification requirements
- Medium enterprises (SAR 40-200M): Enhanced verification with financial audits
- Large enterprises (>SAR 200M): Full due diligence with legal review
- Government entities: Specialized verification through government channels

### BR-027-011: Authorized Signatory Verification
- Board resolution required for signatory authorization
- Signatory powers must be clearly defined and documented
- Individual signatory limits must not exceed SAR 1M without board approval
- Power of attorney documents require legal attestation
- Signatory changes must be notified and verified within 48 hours

### BR-027-012: Bank Account Verification
- Primary business bank account verification mandatory
- Account holder name must match exactly with commercial registration
- IBAN validation required for all Saudi bank accounts
- International banking relationships require enhanced scrutiny
- Bank certificate must be dated within 30 days of submission

## Risk Assessment Rules

### BR-027-013: Anti-Money Laundering (AML) Compliance
- All new registrations undergo automated AML screening
- High-risk score (>70) requires manual investigation
- Sanctions list screening mandatory for all users
- Source of funds verification required for large capital companies
- Suspicious activity reports must be filed with SAMA within 24 hours

### BR-027-014: Know Your Customer (KYC) Requirements
- Customer due diligence (CDD) required for all business relationships
- Enhanced due diligence (EDD) for high-risk customers
- Ongoing monitoring required with annual review cycles
- Politically Exposed Person (PEP) screening mandatory
- Adverse media screening for reputational risk assessment

### BR-027-015: Industry-Specific Verification
- Construction companies require MOMRAH contractor license
- Healthcare providers need Ministry of Health licensing
- Educational institutions require Ministry of Education approval
- Food businesses need SFDA (Saudi Food and Drug Authority) permits
- Technology companies may require CITC telecommunications licenses

## Operational Business Rules

### BR-027-016: Queue Management and Prioritization
- Premium subscribers receive priority verification (4-hour SLA)
- Government entities processed with highest priority
- Large enterprise registrations assigned to senior verification officers
- Queue overflow triggers additional staff allocation
- Weekend and holiday verification available for emergency cases

### BR-027-017: Quality Assurance and Audit
- Random quality audits conducted on 10% of approved verifications
- All rejections require secondary review before finalization
- Monthly calibration sessions required for verification officers
- Performance metrics tracked for each verification officer
- Annual external audit required for verification process compliance

### BR-027-018: Appeals and Dispute Resolution
- Appeal window: 30 days from verification decision
- Appeals reviewed by independent verification committee
- Additional evidence acceptance limited to new documents only
- Appeal decision timeline: maximum 15 business days
- Final appeal escalation to Chief Compliance Officer

## Technology Integration Rules

### BR-027-019: API Integration Standards
- All government API integrations must maintain 99% uptime
- Fallback procedures required for API downtime scenarios
- API rate limits must be monitored and not exceeded
- Integration testing required monthly for all external APIs
- Error handling must include automatic retry with exponential backoff

### BR-027-020: Data Security and Privacy
- All verification data encrypted at rest and in transit
- Access logs maintained for all document viewing activities
- Personal data retention aligned with Saudi data protection regulations
- Cross-border data transfer requires explicit consent
- Right to data deletion honored within 30 days (where legally permissible)

### BR-027-021: Automated Decision Making
- Automated approval allowed only for low-risk, complete applications
- Machine learning confidence threshold set at 95% for auto-approval
- Human review mandatory for automated rejections
- AI decision explanability required for all automated decisions
- Regular model performance monitoring and bias detection

## Communication and Notification Rules

### BR-027-022: User Communication Standards
- Verification status updates sent via SMS and email
- Arabic language support mandatory for all communications
- Clear explanation required for all rejection reasons
- Next steps guidance provided for incomplete applications
- Response time commitment communicated upfront

### BR-027-023: Internal Communication Protocols
- Escalation notifications sent within 15 minutes of triggering event
- Daily queue status reports generated for management
- Weekly performance dashboards shared with verification team
- Monthly compliance reports submitted to executive committee
- Quarterly external audit reports prepared for regulators

## Emergency and Exception Handling Rules

### BR-027-024: Emergency Verification Procedures
- Natural disasters or national emergencies trigger expedited verification
- Temporary verification status granted for critical business continuity
- Emergency contact list maintained for after-hours verification needs
- Government directive compliance overrides standard procedures
- Post-emergency verification audit required within 30 days

### BR-027-025: Exception Approval Authority
- Minor exceptions (<SAR 100K impact): Department Manager approval
- Major exceptions (>SAR 100K impact): Chief Compliance Officer approval
- Regulatory exceptions: Legal Department and Executive approval
- Technical exceptions: CTO approval required
- All exceptions documented with business justification and risk assessment