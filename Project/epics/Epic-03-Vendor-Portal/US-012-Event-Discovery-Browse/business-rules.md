# US-012: Event Discovery Browse - Business Rules

## Event Display Rules

### BR-012-01: Event Visibility
- Only display events with status: 'Active', 'Open for Applications'
- Hide events that have passed their application deadline
- Hide events from companies that have blocked the vendor
- Show events only if vendor meets basic qualification criteria
- Premium events may require subscription or payment to view details

### BR-012-02: Event Information Display
- **Event Title**: Display full title, truncate after 80 characters with ellipsis
- **Company Name**: Show verified company names only, mask unverified companies
- **Budget Range**: Display only if company has made budget public
- **Deadline**: Show in vendor's local timezone with clear date format
- **Location**: Display city/region, full address shown only after application

### BR-012-03: Default Sorting and Ordering
- **Default Sort**: Relevance based on vendor profile and past activity
- **Secondary Sort**: Application deadline (earliest first)
- **Tertiary Sort**: Event publication date (newest first)
- **Relevance Algorithm**: Category match (40%) + location proximity (30%) + budget range (20%) + company preference (10%)

## Search and Filter Rules

### BR-012-04: Search Functionality
- **Search Scope**: Event titles, descriptions, company names, categories, keywords
- **Search Logic**: Full-text search with stemming and fuzzy matching
- **Minimum Query Length**: 3 characters for meaningful search
- **Search Results**: Highlight matching terms in results
- **Search History**: Store last 10 searches per vendor for quick access

### BR-012-05: Filter Application Logic
- **Multiple Filters**: Applied with AND logic (all conditions must be met)
- **Category Filter**: Vendors can select multiple categories (OR logic within category)
- **Budget Filter**: Include events without specified budget if no budget filter applied
- **Location Filter**: Use approximate matching for nearby locations
- **Date Filter**: Include events with deadlines within selected range

### BR-012-06: Advanced Filter Rules
- **Budget Range**: 
  - Minimum: SAR 1,000 (platform minimum)
  - Maximum: No upper limit
  - Include events with unspecified budgets when no filter applied
- **Location Filter**: 
  - Primary: Major Saudi cities
  - Secondary: Regions and provinces
  - Include remote/online events in all location searches
- **Deadline Range**: 
  - Minimum: Current date + 1 day
  - Maximum: Current date + 1 year
  - Default: Show events with deadlines within next 90 days

## Performance and Loading Rules

### BR-012-07: Pagination and Loading
- **Default Page Size**: 20 events per page
- **Maximum Page Size**: 50 events per page
- **Loading Strategy**: Lazy loading with infinite scroll option
- **Performance Target**: Page load within 2 seconds
- **Cache Strategy**: Cache search results for 5 minutes

### BR-012-08: Real-time Updates
- **Event Status Changes**: Update display immediately via WebSocket
- **New Events**: Add to top of list with subtle animation
- **Deadline Changes**: Update countdown timers every minute
- **Application Status**: Reflect vendor's application status in real-time

## User Experience Rules

### BR-012-09: Saved Events Functionality
- **Save Limit**: Maximum 100 saved events per vendor
- **Automatic Cleanup**: Remove expired events from saved list
- **Notification**: Notify vendors when saved events are closing soon
- **Export Option**: Allow export of saved events list to CSV

### BR-012-10: Quick Preview Rules
- **Preview Content**: Show first 500 characters of description
- **Document Access**: List available documents without allowing download
- **Application Status**: Show if vendor has already applied
- **Estimated Reading Time**: Calculate and display for full event details

## Security and Access Rules

### BR-012-11: Data Privacy
- **Vendor Profile Matching**: Use vendor data for relevance but maintain privacy
- **Company Information**: Show only publicly available company information
- **Contact Details**: Hide direct company contact until after application
- **Bidding Information**: Never show other vendors' application details

### BR-012-12: Access Control
- **Verified Vendors Only**: Require vendor verification to view detailed information
- **Subscription Tiers**: Premium events may require paid subscription
- **Geographic Restrictions**: Some events limited to specific regions
- **Industry Restrictions**: Filter events based on vendor's registered industries

## Business Logic Rules

### BR-012-13: Relevance Calculation
- **Category Match**: 
  - Exact match: 100% score
  - Related category: 70% score
  - Broad category: 40% score
  - No match: 0% score
- **Location Proximity**:
  - Same city: 100% score
  - Same region: 80% score
  - Same country: 50% score
  - Remote work: 60% score
- **Budget Alignment**:
  - Within vendor's typical range: 100% score
  - 50% above typical: 80% score
  - 100% above typical: 60% score
  - Below typical: 90% score

### BR-012-14: Notification Rules
- **New Relevant Events**: Notify vendors within 1 hour of publication
- **Deadline Reminders**: Notify 7 days, 3 days, and 1 day before deadline
- **Event Updates**: Notify saved event updates within 30 minutes
- **Frequency Limit**: Maximum 5 discovery-related notifications per day

## Integration Rules

### BR-012-15: External System Integration
- **Event Data Sync**: Synchronize with event management system every 15 minutes
- **Company Verification**: Real-time check of company verification status
- **Vendor Profile**: Use latest vendor profile data for relevance matching
- **Application Status**: Sync with application management system

### BR-012-16: Analytics and Tracking
- **View Tracking**: Track event views for popularity metrics
- **Search Analytics**: Analyze search patterns for system improvement
- **Filter Usage**: Track filter usage to optimize interface
- **Conversion Metrics**: Measure discovery-to-application conversion rates

## Error Handling Rules

### BR-012-17: System Error Management
- **API Failures**: Show cached results with staleness indicator
- **Search Errors**: Provide alternative suggestions and spell checking
- **Filter Errors**: Gracefully handle invalid filter combinations
- **Network Issues**: Enable offline browsing of previously loaded events

### BR-012-18: User Error Prevention
- **Invalid Searches**: Provide suggestions for no-result searches
- **Filter Conflicts**: Prevent impossible filter combinations
- **Date Validation**: Ensure logical date ranges in filters
- **Budget Validation**: Prevent invalid budget range selections