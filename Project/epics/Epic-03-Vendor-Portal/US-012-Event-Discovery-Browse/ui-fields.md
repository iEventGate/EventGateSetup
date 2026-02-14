# US-012: Event Discovery Browse - UI Fields

## Page Header Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| page_title | Text Display | Yes | N/A | "Discover Events & Tenders" |
| breadcrumb_navigation | Navigation | Yes | N/A | Home > Vendor Portal > Events |
| results_count | Text Display | Yes | Numeric | "Showing X of Y events" |
| view_toggle | Radio Buttons | Yes | Grid/List view | Switch between grid and list view |

## Search and Filter Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| search_input | Text Input | No | Max 100 chars | Keyword search field |
| search_button | Button | Yes | N/A | Execute search functionality |
| clear_search_button | Button | No | N/A | Clear current search terms |
| advanced_filters_toggle | Button | Yes | N/A | Show/hide advanced filter panel |

## Basic Filters Bar
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| category_filter | Multi-select Dropdown | No | Predefined categories | Event category selection |
| status_filter | Single-select Dropdown | No | Active, Upcoming, Closing Soon | Event status filter |
| sort_dropdown | Single-select Dropdown | Yes | Default: Relevance | Sorting criteria selector |
| filter_tags | Tag Display | No | N/A | Show active filters as removable tags |

## Advanced Filters Panel
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| budget_range_min | Currency Input | No | Min 0, SAR format | Minimum budget filter |
| budget_range_max | Currency Input | No | Must be > min | Maximum budget filter |
| location_filter | Multi-select Dropdown | No | Saudi regions/cities | Geographic location filter |
| deadline_from | Date Picker | No | Future date only | Earliest deadline date |
| deadline_to | Date Picker | No | Must be > from date | Latest deadline date |
| company_size_filter | Multi-select Dropdown | No | Small, Medium, Large, Enterprise | Target company size |
| apply_filters_button | Primary Button | Yes | N/A | Apply selected filters |
| reset_filters_button | Secondary Button | Yes | N/A | Clear all advanced filters |

## Event Cards (Grid View)
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| event_image | Image | No | JPG/PNG, max 500KB | Event or company logo |
| event_title | Text Link | Yes | Max 80 chars | Clickable event name |
| company_name | Text | Yes | Max 50 chars | Publishing company name |
| event_category | Badge | Yes | Predefined categories | Category classification |
| budget_range | Currency Display | No | SAR format | Budget information if available |
| deadline_date | Date Display | Yes | DD/MM/YYYY format | Application deadline |
| location_text | Text | No | Max 30 chars | Event location |
| urgency_indicator | Color Badge | No | Based on deadline | Visual urgency indicator |
| save_button | Icon Button | Yes | Toggle state | Bookmark event functionality |
| quick_view_button | Button | Yes | N/A | Open preview modal |
| apply_button | Primary Button | Yes | N/A | Direct application link |

## Event List (List View)
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| event_row | Table Row | Yes | N/A | Compact event information row |
| event_title_link | Text Link | Yes | Max 80 chars | Clickable event title |
| company_name_text | Text | Yes | Max 50 chars | Company information |
| category_badge | Small Badge | Yes | Color-coded | Event category |
| budget_display | Currency | No | SAR format | Budget range |
| deadline_display | Date | Yes | DD/MM/YYYY | Application deadline |
| status_indicator | Status Icon | Yes | Color-coded | Event status |
| actions_dropdown | Dropdown Menu | Yes | N/A | Save, View, Apply options |

## Pagination Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| items_per_page | Dropdown | Yes | 10, 20, 50 options | Results per page selector |
| page_navigation | Pagination | Yes | Standard pagination | Previous/Next page controls |
| page_numbers | Number Links | Yes | Max 10 visible | Direct page navigation |
| total_results | Text Display | Yes | N/A | Total number of results |

## Quick Preview Modal
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| modal_overlay | Overlay | Yes | N/A | Background overlay |
| modal_header | Text | Yes | Max 100 chars | Event title and company |
| close_button | Icon Button | Yes | N/A | Close modal functionality |
| event_description | Rich Text Display | Yes | HTML formatted | Full event description |
| requirements_list | Bullet List | No | N/A | Event requirements |
| timeline_display | Timeline | No | Date format | Key event dates |
| budget_info | Currency Display | No | SAR format | Detailed budget information |
| location_info | Text | No | N/A | Detailed location information |
| documents_list | File List | No | N/A | Required/available documents |
| save_event_button | Secondary Button | Yes | N/A | Save to favorites |
| view_full_details_button | Primary Button | Yes | N/A | Navigate to full event page |
| apply_now_button | Primary Button | Yes | N/A | Direct application submission |

## Empty States
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| no_results_message | Text Display | Yes | N/A | "No events match your criteria" |
| no_results_icon | Icon | Yes | N/A | Visual indicator for empty state |
| clear_filters_suggestion | Link Button | Yes | N/A | Suggest clearing filters |
| browse_all_events_button | Button | Yes | N/A | Return to all events view |

## Loading States
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| loading_skeleton | Component | Yes | N/A | Skeleton loading for event cards |
| search_spinner | Spinner | Yes | N/A | Loading indicator for search |
| filter_loading | Spinner | Yes | N/A | Loading state for filter application |

## Responsive Breakpoints

- **Desktop (1200px+)**: 4-column grid layout
- **Tablet (768px-1199px)**: 2-column grid layout
- **Mobile (320px-767px)**: Single column card stack
- **Filter Panel**: Converts to drawer on mobile devices