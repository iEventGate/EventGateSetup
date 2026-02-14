# Business Rules: Vendor Discovery and Search

## Search Functionality Rules

### BR-001: Search Scope and Visibility
- Companies can only search verified vendors (Tier 1 minimum)
- Suspended or deactivated vendor accounts excluded from search results
- Vendors can opt-out of discovery but remain in direct invitations
- Search results limited to vendors operating in Saudi Arabia
- Company's own organization excluded from search results

### BR-002: Search Result Ranking Algorithm
- **Primary factors**: Relevance to search query, vendor rating, verification tier
- **Secondary factors**: Recent activity, profile completeness, response rate
- **Boost factors**: Premium subscription vendors (+10%), recent project completions (+5%)
- **Penalty factors**: Low ratings (-20%), incomplete profiles (-10%), slow response times (-5%)
- Algorithm weights adjusted based on search context and filters applied

### BR-003: Result Limits and Performance
- Maximum 1000 search results per query (performance optimization)
- Default page size: 25 vendors per page
- Search timeout: 10 seconds maximum
- Cache frequently used searches for 15 minutes
- Complex queries (>5 filters) may take up to 5 seconds

## Filter and Criteria Rules

### BR-004: Specialization Filtering
- Vendors must have exact specialization match OR related specialization
- Related specializations defined by admin (e.g., "Event Management" includes "Catering")
- Primary specialization weighted 2x secondary specializations
- Vendors with multiple matching specializations ranked higher
- Specialization categories updated quarterly based on market demand

### BR-005: Geographic and Location Rules
- Location matching based on vendor's declared service areas
- Proximity search uses straight-line distance from project location
- Vendors serving "Nationwide" appear in all city searches
- International vendors only visible if they have Saudi operations
- Remote service providers (IT, consulting) not restricted by location

### BR-006: Rating and Quality Filters
- Only vendors with minimum 3 completed projects show rating
- Rating calculation: weighted average of last 12 months
- "New Vendor" badge for accounts <6 months old
- Verification tier prominently displayed as quality indicator
- Companies can set minimum rating threshold in preferences

## Privacy and Data Protection Rules

### BR-007: Vendor Information Disclosure
- **Public Information**: Company name, specializations, rating, general location, verification tier
- **Limited Information**: Years of experience, certifications summary, project count
- **Protected Information**: Contact details, specific client names, detailed financials
- **Premium Access**: Full profile access after invitation acceptance or mutual connection

### BR-008: Contact and Communication Rules
- Direct contact information hidden until invitation sent/accepted
- Companies can send initial message through platform messaging only
- Vendor response to invitations tracked for algorithm ranking
- Unsolicited contact attempts outside platform prohibited
- Spam/inappropriate contact results in account restrictions

## Invitation and Interaction Rules

### BR-009: Event Invitation Limits
- Maximum 50 vendor invitations per event
- Companies can invite same vendor to maximum 3 events simultaneously
- Invitation includes event overview but not full tender documents
- Vendors have 7 days to respond to invitations
- Declined invitations don't count against vendor in future searches

### BR-010: Saved Search and Alert Rules
- Maximum 10 saved searches per company account
- Alert notifications sent maximum once per week
- Saved searches automatically expire after 6 months of inactivity
- Alert emails include maximum 5 new vendor matches
- Companies can pause/resume alerts without deleting saved searches

## Quality Control and Fraud Prevention

### BR-011: Search Abuse Prevention
- Maximum 100 searches per company per day
- Rapid-fire searching (>10 searches/minute) triggers rate limiting
- Bulk vendor contact attempts flagged for review
- Competitor intelligence gathering monitored and restricted
- API access for search limited to verified business integrations

### BR-012: Data Quality Maintenance
- Search index rebuilt nightly with updated vendor information
- Inactive vendors (no login >90 days) ranked lower in results
- Profile completeness score affects search ranking
- Outdated certifications or expired licenses noted in results
- Regular audit of vendor profile accuracy

## Advanced Search Features Rules

### BR-013: Comparison Tool Rules
- Maximum 5 vendors per comparison
- Comparison data snapshot taken at time of comparison (not real-time)
- Comparison reports exportable in PDF format only
- Comparison history saved for 30 days
- Side-by-side view optimized for key decision factors

### BR-014: Map-Based Search Rules
- Map search radius: 10km to 500km adjustable
- Vendor clustering for performance when >20 vendors in view
- Real-time traffic data integration for distance calculations
- Mobile map interface optimized for touch interaction
- Offline map capability for cached search results

## Business Intelligence and Analytics

### BR-015: Search Analytics Rules
- Company search patterns analyzed for platform improvement
- Popular search terms used for specialization category updates
- Vendor discovery success rates tracked for algorithm optimization
- Search-to-invitation and invitation-to-award conversion measured
- Anonymous usage data shared with vendors for market insights

## Edge Cases and Special Handling

### EC-001: High-Volume Search Scenarios
- Enterprise clients get dedicated search infrastructure
- Bulk search operations processed during off-peak hours
- Large result sets (>500 vendors) paginated with performance warnings
- Complex queries may be queued during high-traffic periods

### EC-002: Specialized Industry Requirements
- Government entities may have restricted vendor pools
- Regulated industries (healthcare, security) get enhanced verification filtering
- International projects include additional vendor qualification filters
- Emergency/urgent projects get expedited search processing

### EC-003: Vendor Shortage Scenarios
- If <5 vendors match criteria: suggest related specializations
- No results trigger: expand geographic radius automatically
- Suggest premium vendor invitation for critical searches
- Provide market intelligence on vendor availability trends