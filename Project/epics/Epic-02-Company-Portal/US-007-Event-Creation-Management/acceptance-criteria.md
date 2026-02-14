# Acceptance Criteria: Event Creation and Management

## Scenario 1: Basic Event Creation
**Given** I am a verified company user on the event creation page
**When** I fill in all required event information
**And** upload mandatory tender documents
**And** click "Create Event"
**Then** the event is created with "Draft" status
**And** I receive confirmation with event ID
**And** I can preview how the event appears to vendors

## Scenario 2: Event Publishing and Vendor Notification
**Given** I have a completed event in "Draft" status
**When** I review all details and click "Publish Event"
**Then** the event status changes to "Active"
**And** automatic notifications are sent to relevant vendors
**And** the event appears in vendor search results
**And** application fee is automatically calculated and displayed

## Scenario 3: Event Editing After Publication
**Given** I have a published event with no vendor applications yet
**When** I make minor edits (description, clarifications)
**Then** changes are saved immediately
**And** vendors are notified of updates
**But** when I try to edit critical fields (deadline, price range)
**Then** I see a warning about impact on existing applicants

## Scenario 4: Document Management
**Given** I am creating an event
**When** I upload tender specification documents
**Then** documents are validated for format and size
**And** I can organize documents into categories
**And** I can set different access levels (public overview vs. paid access)
**And** documents are automatically watermarked with event ID

## Scenario 5: Event Category and Pricing Assignment
**Given** I am setting up an event
**When** I select event category and enter contract value range
**Then** the system automatically suggests application fee
**And** I can see how my event compares to similar events
**And** I can adjust pricing within admin-defined limits
**And** fee structure is clearly displayed to vendors

## Scenario 6: Application Deadline Management
**Given** I have set an application deadline for my event
**When** the deadline approaches (48 hours before)
**Then** I receive reminder notifications
**And** I can extend the deadline if no applications received
**But** if applications exist, deadline extension requires vendor notification
**And** after deadline, event status automatically changes to "Closed"

## Scenario 7: Event Cancellation
**Given** I need to cancel an active event
**When** I select "Cancel Event" and provide reason
**Then** all applicant vendors receive cancellation notification
**And** refund process is automatically initiated based on platform policy
**And** event status changes to "Cancelled"
**And** I cannot create new events for 24 hours (cooling-off period)