# US-014: Application Tracking - Business Rules

## Application Status Rules

### BR-014-01: Status Categories and Definitions
- **Draft**: Application created but not submitted (editable)
- **Submitted**: Application submitted and under initial review
- **Under Review**: Company actively reviewing application
- **Shortlisted**: Application selected for further consideration
- **Interview Scheduled**: Vendor invited for presentation/interview
- **Pending Decision**: Final decision pending from company
- **Awarded**: Contract awarded to vendor
- **Rejected**: Application not selected
- **Withdrawn**: Vendor withdrew application
- **Expired**: Application deadline passed without submission

### BR-014-02: Status Transition Rules
- **Draft → Submitted**: Only vendor can submit (before deadline)
- **Submitted → Under Review**: Automatic transition after submission
- **Under Review → Shortlisted/Rejected**: Company decision only
- **Shortlisted → Interview/Rejected**: Company decision only
- **Any Status → Withdrawn**: Vendor can withdraw before award
- **Awarded/Rejected**: Final states (no further transitions)

### BR-014-03: Status Update Notifications
- **Immediate Notification**: Status changes trigger instant notifications
- **Email Notification**: Sent within 5 minutes of status change
- **SMS Notification**: For critical statuses (Awarded, Rejected)
- **Push Notification**: Real-time mobile app notifications
- **Notification Batching**: Max 3 notifications per hour to prevent spam

## Access and Permission Rules

### BR-014-04: Application Visibility
- **Own Applications Only**: Vendors see only their submitted applications
- **Company Perspective**: Companies see all applications to their events
- **Admin View**: Platform admins see all applications for support
- **Historical Access**: Access to applications up to 2 years old
- **Archived Applications**: Completed applications archived after 1 year

### BR-014-05: Edit and Modification Rules
- **Draft Applications**: Full edit access until submission
- **Submitted Applications**: Read-only, no modifications allowed
- **Supporting Documents**: Can add documents during "Under Review" status
- **Withdrawal Window**: Can withdraw until "Awarded" status
- **Application Notes**: Vendors can add private notes at any time

## Timeline and Deadline Rules

### BR-014-06: Application Timeline Tracking
- **Submission Timestamp**: Recorded with millisecond precision
- **Status Change History**: Complete audit trail maintained
- **Response Time Tracking**: Measure company response times
- **SLA Monitoring**: Track against platform SLA commitments
- **Deadline Enforcement**: System enforces all deadline restrictions

### BR-014-07: Deadline and Reminder Rules
- **Draft Reminder**: Notify 48 hours before submission deadline
- **Final Reminder**: Notify 6 hours before deadline
- **Deadline Enforcement**: No submissions accepted after deadline
- **Grace Period**: No grace period for late submissions
- **Timezone Handling**: All deadlines in Saudi Arabia timezone (GMT+3)

## Performance and Analytics Rules

### BR-014-08: Success Rate Calculation
- **Success Rate Formula**: (Awarded Applications / Total Submitted) × 100
- **Minimum Sample**: Requires minimum 5 applications for meaningful rate
- **Calculation Period**: Rolling 12-month calculation window
- **Exclusions**: Withdrawn applications excluded from success rate
- **Category-Specific**: Success rates calculated per event category

### BR-014-09: Data Retention and Privacy
- **Active Applications**: Retained indefinitely while account active
- **Completed Applications**: Retained for 7 years for legal compliance
- **Draft Applications**: Auto-deleted 90 days after event deadline
- **Access Logging**: All application views and actions logged
- **Data Encryption**: Application data encrypted at rest and in transit