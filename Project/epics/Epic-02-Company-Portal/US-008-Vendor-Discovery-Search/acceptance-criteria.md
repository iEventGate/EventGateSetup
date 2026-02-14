# Acceptance Criteria: Vendor Discovery and Search

## Scenario 1: Basic Vendor Search
**Given** I am on the vendor discovery page
**When** I enter search keywords in the search bar
**And** click "Search"
**Then** I see a list of vendors matching my search criteria
**And** results show vendor name, specialization, rating, and location
**And** results are ranked by relevance and rating

## Scenario 2: Advanced Filter Application
**Given** I want to find vendors with specific qualifications
**When** I apply filters (specialization, location, rating, experience)
**And** set specific criteria (minimum rating 4.0, Riyadh location)
**Then** search results update automatically
**And** I see only vendors meeting all selected criteria
**And** filter counts show available vendors per category

## Scenario 3: Vendor Profile Preview
**Given** I have search results displayed
**When** I click on a vendor name or "View Profile"
**Then** I see a detailed vendor profile with key information
**And** I can view their specializations, certifications, and past projects
**And** I can see their verification tier and rating details
**But** I cannot see sensitive contact information without connection

## Scenario 4: Vendor Invitation to Event
**Given** I have found suitable vendors in my search
**When** I select multiple vendors and click "Invite to Event"
**Then** I can choose which of my active events to invite them to
**And** personalized invitation messages are sent to selected vendors
**And** I receive confirmation that invitations were sent successfully

## Scenario 5: Saved Search and Alerts
**Given** I have performed a useful search with specific criteria
**When** I click "Save Search" and provide a name
**Then** the search is saved to my account
**And** I can set up alerts for new vendors matching these criteria
**And** I receive weekly notifications if new matching vendors join

## Scenario 6: Vendor Comparison Tool
**Given** I have identified multiple potential vendors
**When** I select 2-5 vendors and click "Compare"
**Then** I see a side-by-side comparison of their key attributes
**And** I can compare ratings, specializations, experience, and location
**And** I can export this comparison for internal decision making

## Scenario 7: Geographic and Proximity Search
**Given** I need vendors for a project in a specific location
**When** I use the map-based search or enter a city name
**Then** results are filtered by geographic proximity
**And** I can see vendor locations on an interactive map
**And** travel distance/time is estimated for each vendor