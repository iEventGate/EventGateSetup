# US-014: Application Tracking - Acceptance Criteria

## Acceptance Criteria

### AC-014-01: Application Status Overview
```gherkin
Scenario: Vendor views all application statuses
  Given I am a vendor with submitted applications
  When I navigate to the application tracking page
  Then I should see all my applications with current statuses
  And statuses should include: Submitted, Under Review, Shortlisted, Rejected, Awarded
  And I should see status change dates and timestamps
  And applications should be sortable by status, date, and event name
```

### AC-014-02: Real-time Status Updates
```gherkin
Scenario: Vendor receives real-time application updates
  Given I have applications under review
  When the status of any application changes
  Then I should receive immediate notification
  And the application list should update automatically
  And I should see the new status with timestamp
  And I should receive email notification within 30 minutes
```

### AC-014-03: Application Details View
```gherkin
Scenario: Vendor views detailed application information
  Given I am on the application tracking page
  When I click on a specific application
  Then I should see complete application details
  And I should see submission timeline and status history
  And I should see all uploaded documents and responses
  And I should see company feedback if available
```