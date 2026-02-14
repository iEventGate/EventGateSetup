# US-026: Admin Dashboard Analytics - UI Fields

## Main Dashboard Overview

### Key Performance Indicators (KPIs) Cards
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| total_active_users | Number Display | Min: 0 | Real-time count |
| active_events_count | Number Display | Min: 0 | Current active events |
| daily_transaction_volume | Currency (SAR) | Format: SAR #,###.## | Today's total |
| system_health_status | Status Indicator | Values: Healthy/Warning/Critical | Color-coded |
| pending_approvals | Number Badge | Min: 0 | Clickable counter |
| platform_uptime | Percentage | Format: ##.##% | Last 30 days |

### Date Range Selector
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| date_range_start | Date Picker | Max: today | ISO format |
| date_range_end | Date Picker | Max: today, Min: start_date | ISO format |
| predefined_ranges | Dropdown | Values: Today/Week/Month/Quarter/Year | Quick select |

## User Activity Analytics Section

### User Metrics Display
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| new_registrations_chart | Line Chart | - | Interactive visualization |
| user_login_frequency | Bar Chart | - | Hourly/Daily breakdown |
| geographic_distribution | Map Component | - | Interactive world map |
| user_engagement_score | Progress Bar | Range: 0-100 | Algorithm-based |
| active_vs_inactive_ratio | Pie Chart | - | Percentage display |

### User Filters
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| user_type_filter | Multi-select | Options: Company/Vendor/All | Default: All |
| region_filter | Dropdown | Saudi regions + International | Optional |
| registration_period | Date Range | - | Filter by join date |

## Financial Analytics Section

### Revenue Metrics
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| total_revenue_display | Currency (SAR) | Format: SAR #,###,###.## | Large format |
| revenue_by_method_chart | Stacked Bar | - | Credit/Bank/Wallet |
| commission_earnings | Currency (SAR) | Format: SAR #,###.## | Platform earnings |
| subscription_revenue | Currency (SAR) | Format: SAR #,###.## | Monthly recurring |
| refunds_chargebacks | Currency (SAR) | Format: SAR #,###.## | Negative impact |

### Financial Filters
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| payment_method_filter | Checkbox Group | Moyasar/Bank/Wallet | Multiple selection |
| currency_display | Radio Button | SAR/USD | Default: SAR |
| financial_period | Date Range | Max: current date | Custom range |

## Event Analytics Section

### Event Performance Metrics
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| events_created_trend | Area Chart | - | Time-series data |
| completion_rate_gauge | Gauge Chart | Range: 0-100% | Success rate |
| avg_event_duration | Number Display | Format: ## days | Statistical average |
| popular_categories | Horizontal Bar | - | Top 10 categories |
| events_by_region | Choropleth Map | - | Saudi Arabia regions |

## System Performance Monitoring

### Technical Metrics
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| api_response_time | Line Chart | Unit: milliseconds | Real-time |
| database_performance | Multiple Metrics | - | CPU/Memory/Disk |
| error_rate_display | Percentage | Format: #.##% | Last 24h |
| server_resources | Progress Bars | Range: 0-100% | CPU/RAM/Storage |
| integration_health | Status Grid | Healthy/Warning/Error | External APIs |

### Performance Alerts
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| alert_threshold_cpu | Number Input | Range: 1-100% | Default: 80% |
| alert_threshold_memory | Number Input | Range: 1-100% | Default: 85% |
| alert_threshold_response | Number Input | Range: 100-10000ms | Default: 2000ms |

## Compliance and Audit Section

### Audit Reports
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| report_type_selector | Dropdown | SAMA/ZATCA/Internal/Custom | Required |
| report_date_range | Date Range Picker | Max: today | Required |
| report_format | Radio Group | PDF/Excel/CSV | Default: PDF |
| include_charts | Checkbox | Boolean | Default: true |
| auto_schedule | Checkbox | Boolean | Optional feature |

### Compliance Status
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| sama_compliance_status | Status Badge | Compliant/Warning/Non-compliant | Color-coded |
| zatca_integration_health | Status Indicator | Active/Inactive/Error | Real-time |
| audit_trail_count | Number Display | Min: 0 | Total entries |
| failed_transactions | Number Badge | Min: 0 | Requires attention |

## Export and Reporting

### Export Configuration
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| export_data_selection | Checkbox Tree | Hierarchical selection | Multi-level |
| export_format | Dropdown | CSV/Excel/PDF/JSON | Default: Excel |
| include_visualizations | Checkbox | Boolean | PDF only |
| email_notification | Email Input | Valid email format | Optional |
| export_password | Password Input | Min: 8 chars | Optional security |

## Dashboard Customization

### Layout Settings
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| widget_layout | Drag-Drop Grid | - | Resizable widgets |
| visible_widgets | Checkbox List | All available widgets | Show/hide |
| refresh_interval | Dropdown | 30s/1m/5m/15m/Manual | Auto-refresh |
| theme_selection | Radio Group | Light/Dark/Auto | Default: Light |
| language_preference | Dropdown | Arabic/English | Default: Arabic |

### Personal Preferences
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| default_date_range | Dropdown | Last 7/30/90 days | User preference |
| number_format | Dropdown | 1,234.56 / 1 234,56 | Localization |
| timezone_setting | Dropdown | Riyadh/UTC | Default: Riyadh |
| notification_preferences | Checkbox Group | Email/SMS/Push | Multiple |

## Responsive Design Specifications

### Mobile Breakpoints
- **Mobile (320-768px)**: Stacked cards, simplified charts
- **Tablet (768-1024px)**: 2-column grid, condensed navigation
- **Desktop (1024px+)**: Full grid layout, all features visible

### Touch Optimizations
- Minimum touch target: 44px
- Gesture support for chart interactions
- Swipe navigation between dashboard sections
- Pull-to-refresh on mobile devices