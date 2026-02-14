# US-011: Vendor Dashboard - Business Rules

## Data Display Rules

### BR-011-01: Metrics Calculation
- **Total Applications**: Count of all applications submitted by vendor (including withdrawn)
- **Active Applications**: Count of applications with status: 'Submitted', 'Under Review', 'Shortlisted'
- **Success Rate**: (Won Applications / Total Completed Applications) × 100
- **Wallet Balance**: Real-time balance from payment service API
- **Vendor Rating**: Average of all received ratings, minimum 3 ratings required to display

### BR-011-02: Recent Activities
- Display maximum 10 most recent activities
- Activities older than 90 days are archived and not shown on dashboard
- Activity types include: Application Submitted, Application Accepted, Application Rejected, Payment Received, Profile Updated, Document Verified
- Activities are sorted by timestamp in descending order

### BR-011-03: Financial Information
- Wallet balance refreshed every 5 minutes during active session
- Pending payments include: Awarded contracts pending payment, Refunds being processed
- Monthly earnings calculated from first day of current month to present
- All amounts displayed in Saudi Riyal (SAR) with 2 decimal places

## Security and Access Rules

### BR-011-04: Data Privacy
- Only vendor's own data is displayed (strict tenant isolation)
- Financial information requires re-authentication if session > 30 minutes
- Sensitive data (full bank details, documents) not displayed on dashboard overview
- Personal information masked for data protection

### BR-011-05: Session Management
- Dashboard auto-refreshes every 10 minutes for real-time data
- User session timeout after 60 minutes of inactivity
- Concurrent session limit: Maximum 3 active sessions per vendor account
- Force logout if suspicious activity detected

## Performance and Loading Rules

### BR-011-06: Data Loading
- Dashboard must load within 3 seconds on stable internet connection
- Implement lazy loading for charts and secondary widgets
- Show loading skeletons while data is being fetched
- Cache dashboard data for 5 minutes to improve performance

### BR-011-07: Error Handling
- If API fails, show cached data with "Last updated" timestamp
- Display friendly error messages for failed data loads
- Provide refresh button for manual data reload
- Fallback to simplified view if multiple services are down

## Business Logic Rules

### BR-011-08: Application Status Priority
- **Critical**: Applications due within 24 hours
- **High**: Applications due within 7 days
- **Normal**: Applications due within 30 days
- **Low**: Applications due beyond 30 days
- Color-code applications based on urgency

### BR-011-09: Performance Metrics
- Success rate calculated only after minimum 5 completed applications
- Performance trends show 6-month rolling window
- Vendor rating requires minimum 3 reviews to be meaningful
- Response time calculated as average time from event publication to application submission

### BR-011-10: Notification Rules
- Show notification badge if unread notifications > 0
- Maximum notification badge count display: "99+"
- Auto-mark notifications as read when clicked
- Prioritize critical notifications (contract awards, payment confirmations)

## Integration Rules

### BR-011-11: External System Integration
- Wallet balance synced with payment gateway every 5 minutes
- Application status updates received via webhook in real-time
- Document verification status integrated with document management system
- Rating and review data pulled from review service API

### BR-011-12: Audit and Compliance
- Log all dashboard access attempts for security auditing
- Track user interactions for analytics and improvement
- Maintain data access logs for compliance requirements
- Ensure GDPR compliance for data display and storage

## Quick Actions Rules

### BR-011-13: Action Availability
- "Browse Events" always available for verified vendors
- "Submit Application" available only during active event periods
- "View Wallet" requires additional authentication for financial access
- "Update Profile" available but may require re-verification for certain changes

### BR-011-14: Feature Permissions
- Unverified vendors see limited dashboard with verification prompts
- Suspended vendors see read-only dashboard with suspension notice
- Premium vendors get additional analytics and insights widgets
- New vendors get onboarding guide overlays for first 3 dashboard visits