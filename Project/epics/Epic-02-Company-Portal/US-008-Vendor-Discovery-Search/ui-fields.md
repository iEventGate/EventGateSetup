# UI Fields: Vendor Discovery and Search

## Search Interface

### Main Search Bar
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| search_query | string | No | Max 200 chars | - | Top of page | - |
| search_button | button | Action | - | - | Next to search bar | - |
| advanced_search_toggle | button | Action | - | - | Below search bar | - |

### Filter Panel
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| specializations_filter | multi-select | No | Max 10 selections | [] | Filter sidebar | - |
| location_filter | multi-select | No | Saudi cities/regions | [] | Filter sidebar | - |
| rating_filter | range | No | 0-5 stars | 0-5 | Filter sidebar | - |
| experience_filter | range | No | 0-50 years | 0-50 | Filter sidebar | - |
| verification_tier_filter | multi-select | No | [Tier1, Tier2, Tier3] | [] | Filter sidebar | - |
| project_size_filter | enum | No | [Small, Medium, Large] | All | Filter sidebar | - |
| availability_filter | boolean | No | - | false | Filter sidebar | - |

### Sort and Display Options
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| sort_by | enum | No | [Relevance, Rating, Experience, Name] | Relevance | Top of results | - |
| sort_order | enum | No | [Ascending, Descending] | Descending | Top of results | - |
| results_per_page | enum | No | [10, 25, 50, 100] | 25 | Top of results | - |
| view_type | enum | No | [List, Grid, Map] | List | Top of results | - |

## Search Results Display

### Vendor Card (List View)
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| vendor_name | string | Display | Clickable link | - | Card header | - |
| vendor_rating | number | Display | Star display | - | Card header | - |
| specializations | list | Display | Comma-separated | - | Card body | - |
| location | string | Display | City, Region | - | Card body | - |
| experience_years | number | Display | "X years experience" | - | Card body | - |
| verification_badge | enum | Display | Tier badge | - | Card corner | - |
| last_active | datetime | Display | "Active X days ago" | - | Card footer | - |
| view_profile_btn | button | Action | - | - | Card actions | - |
| invite_btn | button | Action | - | - | Card actions | - |
| compare_checkbox | checkbox | No | - | false | Card corner | - |

### Vendor Card (Grid View)
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| vendor_logo | image | Display | Default if none | - | Card top | - |
| vendor_name | string | Display | Truncated if long | - | Card center | - |
| primary_specialization | string | Display | Main category | - | Card center | - |
| rating_stars | component | Display | Star rating | - | Card bottom | - |
| location_icon | string | Display | City name | - | Card bottom | - |

## Advanced Search Form

### Detailed Criteria
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| company_size | enum | No | [1-10, 11-50, 51-200, 200+] | All | Advanced form | - |
| certifications_required | textarea | No | Max 500 chars | - | Advanced form | - |
| project_budget_range | range | No | SAR amounts | Any | Advanced form | "Valid range required" |
| availability_timeframe | daterange | No | Future dates | Any | Advanced form | "Invalid date range" |
| equipment_owned | multi-select | No | Equipment types | [] | Advanced form | - |
| languages_spoken | multi-select | No | Language list | [] | Advanced form | - |

## Vendor Profile Quick View

### Profile Modal
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| vendor_header | component | Display | Name, rating, tier | - | Modal header | - |
| contact_info | component | Display | Masked initially | - | Modal section | - |
| specializations_detail | list | Display | Full specialization list | - | Modal section | - |
| recent_projects | list | Display | Last 5 projects | - | Modal section | - |
| certifications | list | Display | Current certifications | - | Modal section | - |
| reviews_summary | component | Display | Recent client feedback | - | Modal section | - |
| invite_to_event_btn | button | Action | - | - | Modal footer | - |
| full_profile_btn | button | Action | - | - | Modal footer | - |

## Map View Interface

### Interactive Map
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| map_container | component | Display | Google Maps/Mapbox | - | Main area | "Map failed to load" |
| vendor_markers | markers | Display | Vendor locations | - | On map | - |
| search_area | polygon | Display | Current search radius | - | On map | - |
| map_controls | component | Action | Zoom, filter overlay | - | Map overlay | - |
| cluster_info | component | Display | Vendor count in clusters | - | Map markers | - |

## Comparison Tool

### Vendor Comparison Table
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| selected_vendors | array | Display | 2-5 vendors max | [] | Comparison view | "Select 2-5 vendors" |
| comparison_criteria | list | Display | Key attributes | Standard set | Table rows | - |
| rating_comparison | component | Display | Star ratings | - | Table cell | - |
| specializations_comparison | component | Display | Skill matrices | - | Table cell | - |
| export_comparison_btn | button | Action | - | - | Above table | - |
| clear_selection_btn | button | Action | - | - | Above table | - |

## Saved Searches

### Search Management
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| saved_search_name | string | Yes | Max 100 chars | - | Save dialog | "Name required" |
| search_description | textarea | No | Max 500 chars | - | Save dialog | - |
| alert_frequency | enum | No | [None, Daily, Weekly, Monthly] | None | Save dialog | - |
| saved_searches_list | list | Display | User's saved searches | - | Sidebar | - |
| load_search_btn | button | Action | - | - | Search item | - |
| delete_search_btn | button | Action | Confirmation required | - | Search item | - |

## Dynamic Behavior Rules
- Auto-complete for search terms based on vendor specializations
- Real-time filter updates without page refresh
- Infinite scroll for large result sets
- Responsive design adapting to screen size
- Keyboard shortcuts for power users (Ctrl+F for search, etc.)
- Search history preservation during session
- Quick filter buttons for common searches