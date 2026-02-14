# System Location: Vendor Discovery and Search

## Module Assignment
**Primary Module**: Search and Discovery Service
**Secondary Modules**: Vendor Profile Service, Geo-location Service, Analytics Service

## Technical Implementation

### Frontend Components
- **Location**: `/src/components/company/vendor-search/`
- **Main Components**:
  - `VendorSearchPage.tsx` - Main search interface
  - `SearchFilters.tsx` - Advanced filtering controls
  - `SearchResults.tsx` - Results display and pagination
  - `VendorCard.tsx` - Individual vendor display
  - `VendorComparison.tsx` - Side-by-side vendor comparison
  - `MapView.tsx` - Geographic vendor search
  - `SavedSearches.tsx` - Saved search management
  - `InvitationManager.tsx` - Bulk vendor invitation

### Backend Services
- **Search API**: `/api/search/vendors/`
  - `GET /search` - Main vendor search endpoint
  - `POST /advanced-search` - Complex multi-criteria search
  - `GET /suggestions` - Auto-complete and suggestions
  - `GET /filters/options` - Available filter values
  - `POST /compare` - Vendor comparison data
  - `GET /map-search` - Geographic search results
  - `POST /save-search` - Save search criteria
  - `POST /invite-vendors` - Bulk vendor invitations

### Search Engine Implementation
- **Primary Engine**: Elasticsearch with custom analyzers
- **Index Structure**: 
  ```json
  {
    "vendor_id": "uuid",
    "business_name": "text",
    "specializations": ["keyword"],
    "location": {"lat": 0, "lon": 0},
    "rating": "float",
    "verification_tier": "keyword",
    "experience_years": "integer",
    "last_active": "date",
    "profile_completeness": "float"
  }
  ```
- **Custom Scoring**: Combination of relevance, rating, activity, and tier
- **Faceted Search**: Real-time filter counts and aggregations

### Database Schema
```sql
-- Search and Discovery Tables:
vendor_search_index (
  vendor_id, searchable_text, specializations_array,
  location_point, rating_score, verification_tier,
  last_indexed, profile_completeness_score
)

saved_searches (
  id, company_id, search_name, search_criteria_json,
  alert_enabled, alert_frequency, created_at, last_used
)

search_analytics (
  id, company_id, search_query, filters_applied,
  results_count, clicked_vendors, created_at
)

vendor_invitations (
  id, company_id, vendor_id, event_id, invitation_message,
  status, sent_at, responded_at, response_type
)
```

### Geographic Services Integration
- **Mapping Service**: Google Maps API for location services
- **Geocoding**: Address to coordinates conversion
- **Distance Calculation**: Haversine formula for proximity
- **Radius Search**: PostGIS for complex geographic queries
- **Location Clustering**: Dynamic clustering for map performance

### Caching Strategy
- **Search Results**: Redis cache with 15-minute TTL
- **Filter Options**: Cached daily with manual refresh capability
- **Vendor Profiles**: Fragment caching for frequently accessed vendors
- **Geographic Data**: Static location data cached indefinitely
- **Search Suggestions**: Pre-computed popular searches

### Performance Optimization
- **Search Indexing**: Real-time updates with 30-second delay
- **Query Optimization**: Query analysis and slow query monitoring
- **Result Pagination**: Efficient deep pagination using search_after
- **Lazy Loading**: Progressive loading of vendor details
- **CDN Integration**: Static assets and images served via CDN

### Security and Access Control
- **Rate Limiting**: 100 searches per company per hour
- **Data Filtering**: Company-specific vendor visibility rules
- **Search Logging**: Anonymous search analytics for improvement
- **PII Protection**: Sensitive vendor data filtered from search results

### Real-time Features
- **Live Search**: Debounced search-as-you-type functionality
- **Filter Updates**: Real-time result count updates
- **Vendor Status**: Live availability and status indicators
- **New Vendor Alerts**: WebSocket notifications for saved search matches

### Integration Points
- **Vendor Profiles**: Real-time profile data synchronization
- **Rating System**: Live rating updates from completed projects
- **Event Management**: Integration with event invitation workflow
- **Analytics**: Search behavior data for business intelligence

### Mobile and Responsive Design
- **Progressive Loading**: Optimized for mobile data usage
- **Touch Interface**: Mobile-optimized filter controls
- **Map Interaction**: Touch-friendly map interface
- **Offline Capability**: Cached recent search results

### Analytics and Monitoring
- **Search Performance**: Query response times and success rates
- **User Behavior**: Search patterns and conversion metrics
- **Vendor Discovery**: Success rates and invitation outcomes
- **System Health**: Search engine cluster monitoring

### Third-Party Integrations
- **Mapping Services**: Google Maps, Mapbox for geographic features
- **Analytics Tools**: Custom business intelligence integration
- **Communication**: Email and SMS services for invitations
- **Export Services**: PDF generation for comparison reports

### Error Handling and Resilience
- **Search Failover**: Backup search methods if primary fails
- **Partial Results**: Graceful degradation with limited data
- **Timeout Handling**: Progressive timeout with partial results
- **Error Recovery**: Automatic retry with exponential backoff

## Integration Dependencies
- **Epic-01**: Vendor profile data and verification status
- **Epic-02 US-007**: Event management for invitations
- **Epic-03**: Vendor response tracking and communication
- **Epic-07**: Messaging system for vendor invitations

## Scalability Considerations
- **Horizontal Scaling**: Multiple search service instances
- **Search Cluster**: Elasticsearch cluster with replica shards
- **Database Optimization**: Read replicas for search queries
- **Content Delivery**: Global CDN for search interface assets

## Future Enhancements
- **AI-Powered Matching**: Machine learning for vendor recommendations
- **Predictive Search**: Search suggestions based on company history
- **Advanced Analytics**: Vendor market intelligence and trends
- **Integration APIs**: Third-party procurement system integration