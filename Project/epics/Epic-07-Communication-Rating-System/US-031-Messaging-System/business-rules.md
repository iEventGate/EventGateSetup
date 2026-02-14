# Business Rules - US-031: Messaging System

## Communication Authorization Rules

### BR-MSG-001: User Communication Eligibility
- Only verified companies and vendors can participate in messaging
- Unverified users can view received messages but cannot initiate new conversations
- Suspended or banned users lose messaging privileges immediately
- Government entity representatives have unrestricted messaging access for oversight

### BR-MSG-002: Company-Vendor Communication Scope
- Companies can only message vendors who have applied to their events
- Vendors can only message companies whose events they have applied to
- Direct communication outside of event context requires admin approval
- Emergency communications bypass scope restrictions with automatic admin notification

### BR-MSG-003: Message Initiation Rights
- Companies can initiate conversations with applied vendors at any time
- Vendors can initiate conversations only after application submission
- First-time conversations require event context reference
- Admin users can initiate conversations with any platform user

## Content Moderation and Compliance

### BR-MSG-004: Content Filtering and Moderation
- All messages are scanned for inappropriate content before delivery
- Automated filters detect spam, harassment, and offensive language
- Arabic and English profanity filters are applied
- Messages containing external contact information trigger moderation review
- Commercial solicitations outside of platform scope are prohibited

### BR-MSG-005: Saudi Cultural and Legal Compliance
- Messages must comply with Saudi Communication and Information Technology Commission (CITC) regulations
- Content violating Islamic values or Saudi cultural norms is automatically flagged
- Business communications must maintain professional decorum
- Personal relationship development through business channels is monitored and restricted

### BR-MSG-006: Data Privacy and Protection
- Messages are encrypted in transit using TLS 1.3
- Message storage follows SAMA data residency requirements (Saudi territory only)
- User consent required for any message content analysis beyond security scanning
- Messages older than 7 years are automatically archived with restricted access

## Message Lifecycle Management

### BR-MSG-007: Message Delivery and Read Receipts
- Messages are delivered immediately to online users
- Offline users receive messages upon next login
- Read receipts are automatically generated when message is viewed for 3+ seconds
- Read status is updated in real-time for both parties
- Delivery failures trigger automatic retry mechanism (3 attempts over 24 hours)

### BR-MSG-008: Message Retention and Archival
- Active messages retained in primary storage for 3 years
- Messages automatically archived after 3 years but remain accessible
- Archived messages moved to cold storage after 7 years
- Legal hold process prevents deletion of messages under investigation
- User account deletion triggers 30-day message retention before final deletion

### BR-MSG-009: File Attachment Restrictions
- Maximum 5 attachments per message
- Total attachment size limit: 50MB per message
- Allowed file types: PDF, DOC, DOCX, XLS, XLSX, JPG, PNG, ZIP, RAR
- Executable files and scripts are strictly prohibited
- All attachments undergo virus scanning before delivery
- Attachments containing sensitive data require encryption

## Event-Related Communication Rules

### BR-MSG-010: Event Context Requirements
- All vendor-initiated messages must reference specific event/tender
- Companies must specify event context when messaging multiple vendors
- Event closure does not terminate existing message threads
- Post-award communications are flagged for compliance review
- Bid-related discussions are subject to enhanced monitoring

### BR-MSG-011: Pre-Submission Communication Restrictions
- Vendors cannot discuss pricing or bid strategies in messages
- Companies cannot provide preferential information to specific vendors
- All pre-submission communications are logged for audit purposes
- Questions about event requirements must use public Q&A forum
- Private clarifications require valid business justification

### BR-MSG-012: Post-Award Communication Management
- Winning vendor communications are subject to contract compliance monitoring
- Losing vendors receive standardized closure notification
- Post-award negotiations must be documented and approved
- Contract modification discussions require legal department involvement

## System Performance and Limitations

### BR-MSG-013: Rate Limiting and Spam Prevention
- Maximum 50 messages per hour per user account
- Bulk messaging to multiple recipients requires admin approval
- Identical message content to multiple recipients triggers spam detection
- Rapid successive messaging (>10 messages/minute) triggers temporary restriction
- Repeated policy violations result in progressive messaging restrictions

### BR-MSG-014: Real-time Delivery Requirements
- Online users receive messages within 5 seconds
- Message typing indicators timeout after 30 seconds of inactivity
- Connection status updates every 30 seconds
- Mobile push notifications delivered within 60 seconds
- System maintenance windows require 24-hour advance notice

### BR-MSG-015: Multi-language Support Requirements
- Interface supports Arabic (primary) and English
- Message content can be in Arabic, English, or mixed
- Automatic language detection for content moderation
- Right-to-left (RTL) text rendering for Arabic content
- Translation services available for cross-language communication (optional)

## Integration and API Rules

### BR-MSG-016: External System Integration
- Email notifications for offline users after 1 hour of inactivity
- SMS notifications for urgent messages to verified mobile numbers
- Integration with ZATCA system for business communication auditing
- MOC API integration for government entity verification
- Webhook notifications for enterprise customers

### BR-MSG-017: Audit Trail and Compliance Logging
- All message activities logged with user ID, timestamp, and IP address
- Message content changes tracked (edits/deletions)
- Access logs maintained for regulatory compliance
- ZATCA-compliant digital signatures for official communications
- Quarterly compliance reports generated automatically

## Security and Access Control

### BR-MSG-018: Authentication and Authorization
- Multi-factor authentication required for messaging access
- Session timeout after 30 minutes of inactivity
- Concurrent session limit: 3 devices per user
- IP-based access restrictions for admin users
- OAuth 2.0 integration with government identity systems

### BR-MSG-019: Data Encryption and Protection
- End-to-end encryption for messages containing commercial sensitive information
- Message metadata encryption in database storage
- Secure key management using AWS KMS
- Regular security audits and penetration testing
- Automatic logout on suspicious activity detection

### BR-MSG-020: Business Continuity and Disaster Recovery
- Message data replicated across multiple Saudi data centers
- Real-time backup of all message content and metadata
- Recovery time objective (RTO): 4 hours maximum
- Recovery point objective (RPO): 15 minutes maximum
- Annual disaster recovery testing mandatory