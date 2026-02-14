# US-015: Company Research Profiles - Acceptance Criteria

## Acceptance Criteria

### AC-015-01: Company Profile Access
```gherkin
Scenario: Vendor accesses company profiles
  Given I am browsing events or applications
  When I click on a company name
  Then I should be taken to the company's profile page
  And I should see company basic information and verification status
  And I should see company's event history and statistics
  And I should see public ratings and reviews from other vendors
```

### AC-015-02: Company Information Display
```gherkin
Scenario: Vendor views company details
  Given I am on a company profile page
  Then I should see company legal name and CR number
  And I should see business category and industry
  And I should see company size and establishment date
  And I should see location and contact information
  And I should see verification badges and certifications
```

### AC-015-03: Company Performance Metrics
```gherkin
Scenario: Vendor views company performance data
  Given I am viewing a company profile
  Then I should see total events published
  And I should see average project value and payment history
  And I should see response time and communication rating
  And I should see vendor satisfaction scores
  And I should see recent activity and engagement levels
```