# Business Rules: Company Dashboard

## Dashboard Access and Permissions

### BR-001: Access Control
- Dashboard access restricted to verified company users only
- Users with "Pending Verification" status see limited dashboard with verification prompts
- Suspended accounts can view dashboard but cannot create events or review applications
- Admin-imposed restrictions override standard dashboard features
- Session timeout redirects to login page with return-to-dashboard functionality

### BR-002: Data Visibility Rules
- Companies can only see their own events, applications, and analytics
- Financial data access restricted to account owners and authorized users
- Vendor personal information masked unless application is under review
- Historical data available for 24 months maximum (performance optimization)
- Deleted events shown in analytics but marked as "Archived"

## Event and Application Display Rules

### BR-003: Event Status Logic
- **Draft**: Events created but not published (editable, no applications)
- **Active**: Published events accepting applications (limited editing)
- **Closed**: Past deadline, no new applications accepted
- **Awarded**: Contract awarded to vendor(s), event complete
- **Cancelled**: Event cancelled before completion (refund rules apply)
- Status transitions follow strict workflow (cannot skip stages)

### BR-004: Application Management Rules
- Applications shown in chronological order (newest first)
- Only applications to active/closed events visible in dashboard
- Application details accessible only after vendor payment confirmation
- Vendor contact information revealed only after application review
- Auto-archive applications older than 12 months

### BR-005: Notification Priority System
- **Critical**: Security alerts, payment failures, account suspensions
- **High**: Application deadlines <24 hours, urgent vendor questions
- **Medium**: New applications, event status changes, system updates
- **Low**: Marketing messages, feature announcements, tips
- Maximum 50 notifications stored per company
- Critical notifications cannot be dismissed without acknowledgment

## Analytics and Reporting Rules

### BR-006: Analytics Data Calculation
- **Success Rate**: (Awarded Events / Total Completed Events) × 100
- **Average Time to Award**: Mean days from event close to contract award
- **Vendor Engagement**: Applications per event relative to platform average
- **Cost Efficiency**: Total platform costs / Number of successful events
- Data updated every 6 hours for performance optimization
- Minimum 3 completed events required for meaningful analytics

### BR-007: Financial Data Display
- All amounts displayed in Saudi Riyals (SAR)
- VAT (15%) shown separately where applicable
- Subscription costs prorated for partial months
- Refunds and credits clearly marked with transaction dates
- Financial history available for current and previous 2 years
- Export limited to 1000 transactions per request

## Performance and User Experience Rules

### BR-008: Dashboard Performance Standards
- Dashboard initial load time: <3 seconds
- Chart rendering time: <2 seconds
- Data refresh operations: <5 seconds
- Real-time updates delivered within 30 seconds
- Progressive loading for data tables >100 rows
- Cached data acceptable for up to 5 minutes for non-critical information

### BR-009: Mobile and Responsive Design Rules
- All dashboard features accessible on mobile devices (min 360px width)
- Touch-friendly interface elements (minimum 44px touch targets)
- Simplified navigation for mobile with collapsible sections
- Charts and tables horizontally scrollable on small screens
- Critical actions (create event, review applications) prominent on mobile

## Data Export and Integration Rules

### BR-010: Export Functionality
- Data export available in CSV and PDF formats
- Maximum export range: 6 months of data
- Exported data includes timestamp and company identifier
- Personal vendor information excluded from exports (privacy compliance)
- Export request logged for audit purposes
- Rate limit: 5 exports per hour per company

### BR-011: Third-Party Integration Readiness
- API endpoints available for dashboard data (with proper authentication)
- Webhook support for real-time notifications
- Standard data formats (JSON/REST) for integration
- Rate limiting applied: 1000 API calls per hour per company
- Integration audit trail maintained

## Edge Cases and Exception Handling

### EC-001: System Outage Scenarios
- If analytics service down: Show cached data with "last updated" timestamp
- If payment service down: Show last known billing status with warning
- If notification service down: Critical alerts shown as banner messages
- Emergency contact information always visible during outages

### EC-002: Data Corruption or Missing Information
- Missing event data: Show placeholder with "Data unavailable" message
- Calculation errors: Default to conservative estimates with disclaimer
- Chart rendering failures: Fall back to tabular data presentation
- Automatic error reporting to system administrators

### EC-003: High-Volume Company Special Handling
- Companies with >100 active events get pagination for all lists
- Enterprise clients receive priority data processing
- Large data exports handled via email delivery system
- Dedicated support contact information for high-volume accounts