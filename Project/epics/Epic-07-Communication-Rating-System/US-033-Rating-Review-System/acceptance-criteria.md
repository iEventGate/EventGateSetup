# Acceptance Criteria - US-033: Rating Review System

## Feature: Rating and Review System for Companies and Vendors

### Scenario 1: Company Rates Vendor Performance
**Given** I am a company representative who has worked with a vendor
**And** the project/contract has been completed
**When** I access the vendor's profile page
**And** I click "Rate & Review Vendor"
**And** I provide ratings for different criteria (Quality, Timeliness, Communication, Value)
**And** I write a detailed review of their performance
**And** I submit the rating
**Then** the rating should be recorded and made visible
**And** the vendor's overall rating should be updated
**And** the vendor should be notified of the new review

### Scenario 2: Vendor Reviews Company Experience
**Given** I am a vendor who has completed work for a company
**And** the contract has been finalized
**When** I navigate to the company's profile
**And** I click "Review Company"
**And** I rate the company on criteria (Payment Timeliness, Communication, Project Clarity, Fairness)
**And** I provide written feedback about the collaboration
**And** I submit my review
**Then** the review should be published on the company's profile
**And** the company's reputation score should be updated
**And** the company should receive a notification

### Scenario 3: Multi-criteria Rating System
**Given** I am submitting a rating
**When** I access the rating form
**Then** I should see different rating categories:
- Overall satisfaction (1-5 stars)
- Quality of work/requirements (1-5 stars)
- Communication effectiveness (1-5 stars)
- Timeliness/adherence to deadlines (1-5 stars)
- Value for money/fair pricing (1-5 stars)
- Professionalism (1-5 stars)
**And** each category should be required
**And** I should be able to provide explanatory comments for each

### Scenario 4: Review Authenticity Verification
**Given** someone attempts to submit a review
**When** the system validates the review
**Then** only verified users who have actual business relationship can review
**And** duplicate reviews from the same user for the same project are prevented
**And** Reviews can only be submitted after project completion
**And** Fake or suspicious reviews are flagged for moderation

### Scenario 5: Review Response and Dialogue
**Given** I have received a review on my profile
**When** I view the review details
**Then** I should be able to respond to the review professionally
**And** my response should appear below the original review
**And** The original reviewer should be notified of my response
**And** No further back-and-forth dialogue is allowed

### Scenario 6: Review Reporting and Moderation
**Given** I believe a review is inappropriate or false
**When** I click "Report Review"
**And** I select a reason (False information, Personal attack, Spam, Other)
**And** I provide additional details
**And** I submit the report
**Then** the review should be flagged for moderation
**And** Admin team should be notified for review
**And** I should receive confirmation of the report

### Scenario 7: Aggregate Rating Calculation
**Given** a user has multiple reviews
**When** their overall rating is calculated
**Then** ratings should be weighted by recency (newer ratings have more weight)
**And** ratings from verified, established users have higher weight
**And** overall score should be displayed prominently on profile
**And** rating distribution should show breakdown by star count

### Scenario 8: Review Filtering and Sorting
**Given** I am viewing reviews on a profile
**When** I want to find specific reviews
**Then** I should be able to filter by:
- Rating level (1-5 stars)
- Date range
- Project type/category
- Reviewer type (company/vendor)
**And** sort by:
- Most recent
- Highest rating
- Lowest rating
- Most helpful

### Scenario 9: Review Helpfulness Voting
**Given** I am reading reviews
**When** I find a review particularly helpful or unhelpful
**Then** I should be able to mark it as "Helpful" or "Not Helpful"
**And** helpful reviews should be promoted in display order
**And** my voting should be recorded to prevent multiple votes
**And** helpful review indicators should be visible to others

### Scenario 10: Anonymous Review Option
**Given** I want to provide honest feedback without revealing my identity
**When** I submit a review
**Then** I should have an option to post anonymously
**And** my identity should be hidden from the reviewed party
**And** admin should still be able to verify authenticity
**And** anonymous reviews should be clearly marked

### Scenario 11: Review Statistics and Analytics
**Given** I am viewing a user's profile
**When** I look at their rating information
**Then** I should see comprehensive statistics:
- Overall rating score
- Total number of reviews
- Rating distribution chart
- Recent rating trend
- Response rate to reviews
- Average project value of reviewed work

### Scenario 12: Review Reminder System
**Given** I have completed a project with another user
**When** the project is marked as complete
**Then** I should receive a reminder to provide a rating and review
**And** reminders should be sent at appropriate intervals (immediate, 1 week, 1 month)
**And** I should be able to dismiss or snooze reminders
**And** reminders should stop once review is submitted

### Scenario 13: Review Export and Sharing
**Given** I want to showcase my positive reviews
**When** I access my review management section
**Then** I should be able to export reviews as PDF or image
**And** I should be able to generate shareable links to specific reviews
**And** privacy settings should control what can be shared externally
**And** export should maintain review authenticity indicators

### Scenario 14: Review Dispute Resolution
**Given** there is a disagreement about a review
**When** formal dispute process is initiated
**Then** admin team should facilitate resolution
**And** both parties should be able to present evidence
**And** admin decision should be final and binding
**And** disputed reviews should be marked during resolution process