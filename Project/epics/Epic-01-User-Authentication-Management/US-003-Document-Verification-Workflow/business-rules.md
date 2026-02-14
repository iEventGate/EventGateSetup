# Business Rules: Document Verification Workflow

## Verification Process Rules

### BR-001: Automated Verification Logic
- All uploaded documents first undergo automated API verification
- If 100% of required documents pass automated checks: Auto-approve to Tier 1
- If any critical document fails: Flag for manual review
- If API services are down: Queue for manual review with high priority
- Maximum 3 automated verification attempts per document

### BR-002: Manual Review Assignment
- Manual reviews assigned based on admin workload balancing
- Government entities get priority queue (reviewed within 24 hours)
- Standard manual review SLA: 3-5 business days
- Escalation to supervisor if review exceeds 7 days
- Admin cannot review users from the same organization

### BR-003: Verification Tier Assignment
- **Tier 1 (Basic)**: CR + VAT validation, standard documentation
- **Tier 2 (Enhanced)**: Tier 1 + Industry licenses + References
- **Tier 3 (Premium)**: Tier 2 + Financial statements + Insurance + Certifications
- Tier upgrades possible after initial verification through separate workflow
- Higher tiers unlock additional platform features and benefits

### BR-004: Document Requirements by User Type

#### Company Documents (Required)
- Commercial Registration (CR) - Must be valid and not expired
- VAT Certificate - Required if annual revenue >375K SAR
- Authorized signatory letter - On company letterhead

#### Company Documents (Enhanced Tier)
- Government entity verification letter
- Chamber of Commerce membership
- Etimad registration (for government entities)

#### Vendor Documents (Required)
- Commercial Registration matching business activities
- Specialization-specific licenses
- Business owner/manager identification

#### Vendor Documents (Premium Tier)
- ISO certifications
- Insurance certificates
- Financial statements (last 2 years)
- Project portfolio with references

### BR-005: Rejection and Resubmission Rules
- Maximum 3 resubmission attempts per verification cycle
- After 3rd rejection: Account suspended, requires phone verification
- Rejected users can contact support for guidance
- Each resubmission resets 7-day document upload deadline
- Admin must provide specific rejection reasons (cannot be generic)

### BR-006: API Integration Rules
- MOC API: Real-time CR validation, business activity verification
- ZATCA API: VAT certificate validation, tax status check
- API failures do not block manual approval process
- API results cached for 24 hours to reduce redundant calls
- Failed API calls logged for system monitoring

## Security and Compliance Rules

### BR-007: Document Security
- All documents encrypted at rest (AES-256)
- Document access logged with admin ID and timestamp
- Documents automatically deleted after 7 years
- Watermarked documents for download tracking
- No document access without proper authorization

### BR-008: Audit and Compliance
- All verification decisions logged with reasoning
- Regular audit reports generated for regulatory compliance
- Admin actions tracked for quality assurance
- Verification statistics monitored for process improvement
- Compliance with Saudi data protection regulations

## Edge Cases

### EC-001: Expired Documents During Verification
- If document expires during review process: Automatic rejection
- User notified to upload renewed documents
- Verification timeline resets from document renewal date

### EC-002: Government Entity Special Handling
- Government entities can bypass certain standard requirements
- Special verification track with dedicated admin team
- Enhanced security measures for government document handling

### EC-003: API Service Outages
- Manual verification continues without automated pre-checks
- Admin dashboard shows API status indicators
- Queue priority adjusted during service disruptions
- Batch re-verification when services restored