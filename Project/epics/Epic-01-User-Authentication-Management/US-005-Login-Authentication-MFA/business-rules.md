# Business Rules: Login Authentication with MFA

## Authentication Security Rules

### BR-001: Password Requirements
- Minimum 8 characters, maximum 128 characters
- Must contain: 1 uppercase, 1 lowercase, 1 number, 1 special character
- Cannot contain user's email, name, or company name
- Cannot reuse last 5 passwords
- Password expires every 90 days for admin users, 180 days for regular users
- Temporary passwords (reset) expire after 24 hours

### BR-002: Multi-Factor Authentication Rules
- MFA required for ALL users (no opt-out)
- SMS OTP: 6 digits, valid for 5 minutes
- Email OTP: 6 digits, valid for 10 minutes
- Maximum 3 OTP resend attempts per 30-minute window
- OTP codes are single-use only
- Backup codes provided during account setup (10 codes)

### BR-003: Account Lockout Policy
- **3 failed login attempts**: 5-minute lockout
- **5 failed login attempts**: 15-minute lockout
- **10 failed login attempts in 24 hours**: 2-hour lockout
- **Persistent attacks (20+ attempts)**: Manual admin review required
- Lockout applies to account, not IP address
- Failed OTP attempts count toward total failed attempts

### BR-004: Session Management Rules
- Standard session duration: 24 hours of inactivity
- "Remember Me" extends session to 30 days
- Maximum 3 concurrent sessions per user
- New session on different device requires email notification
- Admin users: Maximum 8-hour sessions (security requirement)
- Session tokens refresh every 2 hours

## Device and Location Security

### BR-005: Device Recognition
- First login from new device triggers additional verification
- Device fingerprinting includes: Browser, OS, Screen resolution, Timezone
- Trusted devices remembered for 90 days
- Users can view and revoke trusted devices
- Maximum 5 trusted devices per account

### BR-006: Suspicious Activity Detection
- **Geographic anomalies**: Login from different country within 4 hours
- **Device anomalies**: Multiple new devices in short timeframe
- **Timing anomalies**: Login attempts outside normal business hours
- **Volume anomalies**: Rapid succession of login attempts
- Suspicious activity triggers enhanced verification

### BR-007: Enhanced Verification Triggers
- Login from new country or VPN/proxy
- Password change requested from new device
- Multiple failed attempts from same IP
- Account accessed after 30+ days of inactivity
- High-value actions (financial transactions, profile changes)

## Password Reset and Recovery

### BR-008: Password Reset Process
- Reset links valid for 60 minutes only
- Only one active reset link per account
- New reset request invalidates previous links
- Reset requires answering security question OR admin approval
- Password reset logged and user notified via secondary email/SMS

### BR-009: Backup Authentication Methods
- **Backup codes**: 10 single-use codes generated during setup
- **Security questions**: Minimum 3 questions, answers case-insensitive
- **Admin override**: For business-critical accounts with proper authorization
- **Phone verification**: Alternative to email for password reset

## Compliance and Security Standards

### BR-010: Saudi Cybersecurity Compliance
- Meets NCA (National Cybersecurity Authority) requirements
- Password complexity aligns with Saudi government standards
- Audit logs maintained for 2 years minimum
- Encryption standards: AES-256 for data at rest, TLS 1.3 for transit
- Regular security assessments and penetration testing

### BR-011: Data Protection Rules
- Login attempts logged with IP, timestamp, success/failure
- No plain text password storage (bcrypt with salt)
- PII (phone numbers, emails) masked in logs
- GDPR-style data retention: Login logs kept for 12 months
- Right to data deletion honored within 30 days

## Business Continuity Rules

### BR-012: Emergency Access Procedures
- Business-critical accounts can request emergency access
- Emergency access requires:
  - Phone verification with registered number
  - Manager/supervisor approval email
  - Temporary 4-hour session with limited privileges
  - Mandatory password reset within 24 hours

### BR-013: System Outage Handling
- If SMS service down: Automatic fallback to email OTP
- If email service down: Admin can manually verify users
- If both services down: Emergency access procedures activated
- Service status page updated automatically
- Users notified of service disruptions

## Edge Cases and Exceptions

### EC-001: Government Entity Special Rules
- Government users may have different MFA requirements
- Extended session times for government entities (up to 48 hours)
- Enhanced audit logging for government account access
- Special recovery procedures involving official government channels

### EC-002: International User Access
- Non-Saudi phone numbers supported for international vendors
- Time zone adjustments for session timing
- Geographic restrictions for certain account types
- VPN detection and handling procedures

### EC-003: Accessibility Considerations
- Screen reader support for all authentication forms
- Alternative input methods for OTP (voice calls)
- Large text and high contrast options
- Keyboard-only navigation support