# US-019: Event Categories & Types - UI Fields

## Category Management Dashboard (Admin)
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| category_tree | Tree Component | Yes | N/A | Hierarchical category structure |
| add_category_button | Primary Button | Yes | N/A | Add new main category |
| add_subcategory_button | Secondary Button | Yes | Parent selected | Add subcategory |
| category_search | Search Input | No | Text search | Search categories |
| expand_all_button | Icon Button | No | N/A | Expand all tree nodes |
| collapse_all_button | Icon Button | No | N/A | Collapse all tree nodes |
| bulk_actions_menu | Dropdown Menu | No | Categories selected | Bulk operations |

## Category Creation/Edit Form
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| category_name_en | Text Input | Yes | 3-100 characters, unique | Category name in English |
| category_name_ar | Text Input | Yes | 3-100 characters, unique | Category name in Arabic |
| parent_category | Dropdown | No | Existing categories | Parent category selection |
| category_description_en | Textarea | No | Max 500 characters | English description |
| category_description_ar | Textarea | No | Max 500 characters | Arabic description |
| category_icon | Icon Picker | No | Icon library | Category visual icon |
| category_color | Color Picker | No | Hex color | Category theme color |
| is_active | Toggle Switch | Yes | Boolean | Category status |
| requires_approval | Checkbox | No | Boolean | Require admin approval |
| min_budget_range | Currency Input | No | Positive SAR | Minimum budget range |
| max_budget_range | Currency Input | No | Positive SAR | Maximum budget range |

## Category Configuration Panel
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| required_fields_list | Multi-select | No | Field options | Required fields for category |
| optional_fields_list | Multi-select | No | Field options | Optional fields for category |
| approval_workflow | Dropdown | No | Workflow options | Approval process type |
| vendor_qualifications | Multi-select | No | Qualification types | Required vendor qualifications |
| sla_requirements | Checkbox Group | No | SLA options | Service level requirements |
| compliance_standards | Multi-select | No | Standard types | Required compliance standards |
| document_templates | File Upload | No | PDF/DOC only | Category-specific templates |

## Event Category Selection (Company)
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| primary_category | Dropdown | Yes | Available categories | Main event category |
| subcategory | Dropdown | No | Related subcategories | Event subcategory |
| secondary_categories | Multi-select | No | Max 3 categories | Additional categories |
| category_suggestions | Suggestion List | No | AI-generated | Smart category suggestions |
| confidence_score | Progress Bar | No | 0-100% | Suggestion confidence |
| accept_suggestion_button | Button | No | N/A | Accept AI suggestion |
| manual_selection_button | Button | No | N/A | Manual category selection |

## Event Type Templates
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| template_selector | Card Grid | Yes | Available templates | Event type templates |
| template_preview | Preview Panel | Yes | N/A | Template details preview |
| template_name | Text Display | Yes | N/A | Template name |
| template_description | Text Display | Yes | N/A | Template description |
| estimated_duration | Duration Display | Yes | N/A | Typical project duration |
| typical_budget_range | Range Display | Yes | SAR format | Budget range guidance |
| required_skills | Chip List | Yes | N/A | Required vendor skills |
| use_template_button | Primary Button | Yes | N/A | Apply template |
| customize_template_button | Secondary Button | Yes | N/A | Customize before use |

## Category-Specific Field Configuration
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| dynamic_field_name | Text Input | Yes | Field name rules | Custom field name |
| field_type | Dropdown | Yes | Field types | Input type (text, number, etc.) |
| field_required | Checkbox | No | Boolean | Field requirement flag |
| field_validation | Text Input | No | Regex pattern | Field validation rules |
| field_help_text | Text Input | No | Max 200 characters | Field help description |
| field_options | Text Area | No | Line-separated | Options for select fields |
| field_order | Number Input | No | 1-100 | Field display order |
| field_visibility | Checkbox Group | No | Role options | Field visibility rules |

## Vendor Category Expertise
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| expertise_categories | Multi-select Tree | Yes | Category hierarchy | Vendor expertise areas |
| experience_level | Dropdown | Yes | Experience levels | Experience in category |
| years_experience | Number Input | Yes | 0-50 years | Years of experience |
| certification_uploads | File Upload | No | PDF/Image formats | Category certifications |
| portfolio_items | File Upload | No | Portfolio formats | Category portfolio examples |
| success_rate | Percentage Display | No | Calculated | Category success rate |
| rating_score | Star Rating | No | 1-5 stars | Category rating |

## Category Analytics Dashboard
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| category_filter | Multi-select Tree | Yes | Category hierarchy | Filter by categories |
| time_period_selector | Date Range | Yes | Valid range | Analysis time period |
| metrics_cards | Metric Cards | Yes | N/A | Key performance indicators |
| event_count_chart | Bar Chart | Yes | N/A | Events by category |
| budget_distribution | Pie Chart | Yes | N/A | Budget distribution |
| vendor_participation | Line Chart | Yes | N/A | Vendor participation trends |
| success_rate_chart | Gauge Chart | Yes | N/A | Category success rates |
| export_analytics_button | Button | No | N/A | Export analytics data |

## Cross-Category Event Configuration
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| multi_category_selector | Category Matrix | Yes | Min 2 categories | Multiple category selection |
| category_weight | Slider | Yes | 1-100% total | Category importance weight |
| category_budget_split | Budget Allocator | Yes | Total budget | Budget per category |
| category_requirements | Tab Panel | Yes | N/A | Requirements per category |
| vendor_matching_mode | Radio Buttons | Yes | Matching options | Vendor matching strategy |
| evaluation_criteria | Criteria Matrix | Yes | Category-specific | Evaluation per category |

## Template Builder (Admin)
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| template_name | Text Input | Yes | Unique name | Template identifier |
| template_category | Dropdown | Yes | Existing categories | Associated category |
| template_description | Textarea | Yes | Max 500 characters | Template description |
| field_library | Field Panel | Yes | N/A | Available fields library |
| template_designer | Drag & Drop | Yes | N/A | Template layout designer |
| preview_mode | Toggle | No | N/A | Template preview mode |
| save_template_button | Primary Button | Yes | N/A | Save template |
| test_template_button | Secondary Button | No | N/A | Test template functionality |

## Category Performance Monitoring
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| performance_dashboard | Dashboard Grid | Yes | N/A | Category performance overview |
| category_ranking | Ranking List | Yes | N/A | Categories by performance |
| trend_indicators | Trend Icons | Yes | N/A | Performance trend indicators |
| alert_notifications | Alert Panel | No | N/A | Category performance alerts |
| benchmark_comparison | Comparison Chart | No | N/A | Category benchmarking |
| improvement_suggestions | Suggestion List | No | N/A | Performance improvement tips |

## Search and Discovery
| Field Name | Type | Required | Validation Rules | Description |
|------------|------|----------|------------------|-------------|
| category_search_bar | Search Input | Yes | Text/filters | Category search |
| search_filters | Filter Panel | No | N/A | Advanced search filters |
| search_results | Results Grid | Yes | N/A | Category search results |
| category_tags | Tag Cloud | No | N/A | Popular category tags |
| recent_categories | Quick Access | No | N/A | Recently used categories |
| favorite_categories | Favorites List | No | N/A | User favorite categories |

## Mobile Responsive Features

- **Collapsible Category Tree**: Mobile-optimized hierarchy navigation
- **Swipe Actions**: Swipe to edit/delete categories
- **Touch-Friendly Cards**: Large tap targets for category selection
- **Simplified Forms**: Mobile-optimized form layouts
- **Quick Actions**: Mobile-specific quick action buttons
- **Offline Support**: Cache popular categories for offline access