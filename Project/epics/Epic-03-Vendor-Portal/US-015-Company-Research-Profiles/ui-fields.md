# US-015: Company Research Profiles - UI Fields

## Company Profile Header
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| company_logo | Image Display | No | Logo format | Company logo or default avatar |
| company_name | Text Display | Yes | N/A | Official company name |
| verification_badge | Badge | Yes | Verified/Unverified | Verification status indicator |
| company_rating | Star Rating | No | 1-5 stars | Average company rating |
| total_reviews | Counter Display | No | N/A | Number of vendor reviews |
| establishment_date | Date Display | Yes | YYYY format | Company founding year |
| company_size | Badge | No | Small/Medium/Large | Company size category |

## Company Information Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| cr_number | Text Display | Yes | Masked format | Commercial registration number |
| vat_number | Text Display | Yes | Masked format | VAT registration number |
| business_category | Badge List | Yes | Multiple categories | Business activity categories |
| industry_sector | Text Display | Yes | N/A | Primary industry sector |
| company_description | Text Display | No | Rich text | Company overview and description |
| website_link | Link | No | Valid URL | Company website |
| headquarters_location | Text Display | Yes | N/A | Primary business location |
| branch_locations | List Display | No | N/A | Other office locations |

## Business Performance Metrics
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| total_events_published | Counter Display | Yes | N/A | Total events created |
| active_events | Counter Display | Yes | N/A | Currently active events |
| completed_events | Counter Display | Yes | N/A | Successfully completed events |
| average_project_value | Currency Display | No | SAR format | Average contract value |
| payment_reliability | Rating Display | No | 1-5 scale | Payment history rating |
| response_time | Time Display | No | Hours/days | Average response time |
| vendor_satisfaction | Percentage Display | No | 0-100% | Vendor satisfaction score |
| platform_member_since | Date Display | Yes | YYYY format | Platform join date |

## Recent Activity Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| recent_events_list | List Component | Yes | Max 10 items | Recently published events |
| event_title | Text Link | Yes | Clickable | Event name with link |
| event_category | Badge | Yes | Color-coded | Event category |
| event_deadline | Date Display | Yes | DD/MM/YYYY | Application deadline |
| event_status | Status Badge | Yes | Color-coded | Current event status |
| applications_received | Counter | No | N/A | Number of applications |
| view_all_events_button | Link Button | Yes | N/A | View all company events |

## Ratings and Reviews Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| overall_rating | Star Rating | Yes | 1-5 stars | Overall company rating |
| rating_breakdown | Rating Bars | Yes | Multiple criteria | Detailed rating breakdown |
| communication_rating | Star Rating | No | 1-5 stars | Communication quality |
| payment_rating | Star Rating | No | 1-5 stars | Payment timeliness |
| professionalism_rating | Star Rating | No | 1-5 stars | Professional conduct |
| project_clarity_rating | Star Rating | No | 1-5 stars | Project requirements clarity |
| reviews_list | Review List | No | Paginated | Vendor reviews and comments |
| review_text | Text Display | No | N/A | Review content |
| reviewer_name | Text Display | No | Anonymous option | Reviewer identification |
| review_date | Date Display | No | Relative time | When review was posted |
| helpful_votes | Counter | No | N/A | Review helpfulness votes |

## Financial Information (Limited)
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| payment_methods | Icon List | No | N/A | Accepted payment methods |
| payment_terms | Text Display | No | N/A | Standard payment terms |
| credit_rating | Badge | No | If available | Credit rating indicator |
| bonding_capacity | Text Display | No | If disclosed | Project bonding capacity |
| insurance_coverage | Text Display | No | If disclosed | Insurance information |

## Contact Information
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| contact_email | Email Link | No | Masked | General contact email |
| contact_phone | Phone Link | No | Masked | Primary contact number |
| business_address | Address Display | Yes | N/A | Official business address |
| procurement_contact | Text Display | No | N/A | Procurement department contact |
| social_media_links | Link List | No | Valid URLs | Company social media profiles |
| send_message_button | Primary Button | Yes | Login required | Contact company directly |

## Company Statistics Dashboard
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| event_trends_chart | Line Chart | No | 6 months data | Event publication trends |
| category_distribution | Pie Chart | No | Event categories | Event type distribution |
| vendor_engagement | Bar Chart | No | Application metrics | Vendor engagement metrics |
| success_metrics | Metric Cards | No | KPIs | Key performance indicators |
| activity_heatmap | Calendar Heatmap | No | 12 months | Activity pattern visualization |

## Similar Companies Section
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| similar_companies_list | Card List | No | Max 6 items | Companies in similar category |
| company_card | Company Card | No | N/A | Compact company information |
| similarity_score | Percentage | No | Algorithm-based | Similarity indicator |
| view_profile_link | Link | No | N/A | Link to full profile |

## Action Buttons
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| follow_company_button | Toggle Button | Yes | Login required | Follow company updates |
| save_profile_button | Icon Button | Yes | Login required | Save to favorites |
| share_profile_button | Icon Button | Yes | N/A | Share company profile |
| report_issue_button | Link Button | Yes | N/A | Report profile issues |
| view_events_button | Primary Button | Yes | N/A | View all company events |

## Mobile Responsive Features

- **Collapsible Sections**: Accordion layout for mobile
- **Swipe Navigation**: Swipe between profile sections
- **Compact Cards**: Mobile-optimized information cards
- **Touch Actions**: Touch-friendly interaction buttons
- **Quick Contact**: One-tap contact options