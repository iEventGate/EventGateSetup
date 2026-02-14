# Acceptance Criteria: Company Dashboard

## Scenario 1: Dashboard Overview Access
**Given** I am a verified company user logged into the platform
**When** I access my dashboard
**Then** I see an overview of my account status and key metrics
**And** I see my current verification tier and benefits
**And** I see quick action buttons for common tasks
**And** I see recent activity timeline

## Scenario 2: Event Management Summary
**Given** I have created events on the platform
**When** I view the "My Events" section
**Then** I see a list of all my events with current status
**And** I see application counts for each event
**And** I can filter events by status (Draft, Active, Closed, Awarded)
**And** I can quickly navigate to detailed event management

## Scenario 3: Application Management Overview
**Given** vendors have applied to my events
**When** I view the "Applications" section
**Then** I see pending applications requiring my review
**And** I see application statistics (total, pending, reviewed, awarded)
**And** I can sort applications by event, date, or vendor rating
**And** I can access detailed application review from the dashboard

## Scenario 4: Analytics and Reporting
**Given** I have historical data from my platform usage
**When** I view the "Analytics" section
**Then** I see charts showing application trends over time
**And** I see vendor engagement metrics for my events
**And** I see cost analysis of my platform usage
**And** I can export reports for internal use

## Scenario 5: Financial Summary
**Given** I have paid for platform services
**When** I view the "Financial" section
**Then** I see my current subscription status and usage
**And** I see billing history and upcoming charges
**And** I see cost per successful event completion
**And** I can upgrade my plan or modify billing details

## Scenario 6: Notifications and Alerts
**Given** there are important updates or actions needed
**When** I access my dashboard
**Then** I see prominent notifications for urgent items
**And** I see application deadlines approaching
**And** I see system announcements and feature updates
**And** I can mark notifications as read or take immediate action

## Scenario 7: Quick Actions
**Given** I want to perform common tasks quickly
**When** I use the quick action buttons on my dashboard
**Then** I can create a new event with one click
**And** I can search and invite specific vendors
**And** I can access my most recent events for editing
**And** I can view and respond to urgent vendor questions