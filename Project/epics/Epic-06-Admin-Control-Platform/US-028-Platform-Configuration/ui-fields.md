# US-028: Platform Configuration - UI Fields

## Main Configuration Dashboard

### Configuration Overview Panel
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| total_configurations | Number Display | Min: 0 | Total config items |
| pending_changes | Number Badge | Min: 0 | Awaiting approval |
| active_features | Number Display | Min: 0 | Enabled features |
| last_backup_date | Date Display | - | Last successful backup |
| system_health_status | Status Indicator | Healthy/Warning/Critical | Overall status |

### Configuration Categories Menu
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| category_navigation | Tree Menu | - | Hierarchical structure |
| search_configurations | Text Input | Max: 100 chars | Global search |
| filter_by_status | Multi-select | Active/Inactive/Pending | Status filter |
| filter_by_environment | Dropdown | Production/Staging/Development | Environment filter |
| recent_changes | List Display | - | Last 10 changes |

## Feature Flag Management Section

### Feature Flag Controls
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| feature_name | Text Display | - | Feature identifier |
| feature_description | Text Display | - | Feature description |
| feature_status | Toggle Switch | Boolean | Enable/Disable |
| rollout_percentage | Slider | Range: 0-100% | Gradual rollout |
| target_users | Multi-select | User segments | Target audience |
| start_date | DateTime Picker | Min: current time | Feature activation |
| end_date | DateTime Picker | Min: start_date | Feature expiration |
| environment | Checkbox Group | Prod/Staging/Dev | Environment selection |

### A/B Testing Configuration
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| test_name | Text Input | Max: 100 chars | Test identifier |
| control_group_percentage | Number Input | Range: 10-90% | Control group size |
| variant_percentage | Number Input | Range: 10-90% | Variant group size |
| success_metric | Dropdown | Predefined metrics | Success criteria |
| statistical_significance | Number Input | Range: 90-99% | Confidence level |
| minimum_sample_size | Number Input | Min: 100 | Sample size |

## Business Rules Configuration

### Financial Settings
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| platform_commission_rate | Decimal Input | Range: 0-50% | Platform commission |
| payment_processing_fee | Decimal Input | Range: 0-10% | Payment gateway fee |
| subscription_fee_monthly | Currency Input | Format: SAR #,###.## | Monthly subscription |
| subscription_fee_annual | Currency Input | Format: SAR #,###.## | Annual subscription |
| minimum_transaction_amount | Currency Input | Min: SAR 1 | Minimum transaction |
| maximum_transaction_amount | Currency Input | Max: SAR 10,000,000 | Maximum transaction |
| refund_processing_time | Number Input | Range: 1-30 days | Refund timeline |

### Verification Rules
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| company_verification_sla | Number Input | Range: 1-10 days | Processing time |
| vendor_verification_sla | Number Input | Range: 1-5 days | Processing time |
| document_expiry_threshold | Number Input | Range: 30-365 days | Validity period |
| auto_approval_threshold | Number Input | Range: 70-95% | Score threshold |
| manual_review_threshold | Number Input | Range: 50-80% | Review trigger |
| escalation_threshold | Number Input | Range: 1-24 hours | Escalation time |

## Integration Configuration

### MOC API Settings
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| moc_api_endpoint | URL Input | Valid HTTPS URL | API endpoint |
| moc_api_key | Password Input | Min: 32 chars | API key |
| moc_timeout_seconds | Number Input | Range: 10-300 | Request timeout |
| moc_retry_attempts | Number Input | Range: 1-5 | Retry count |
| moc_rate_limit | Number Input | Range: 100-1000 | Requests/hour |
| moc_sync_frequency | Dropdown | Hourly/Daily/Weekly | Sync schedule |

### ZATCA Integration Settings
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| zatca_api_endpoint | URL Input | Valid HTTPS URL | ZATCA endpoint |
| zatca_certificate | File Upload | .pem/.crt files | Authentication cert |
| zatca_private_key | File Upload | .key files | Private key |
| zatca_environment | Radio Group | Production/Sandbox | Environment |
| zatca_timeout | Number Input | Range: 30-600 | Timeout seconds |
| zatca_batch_size | Number Input | Range: 1-100 | Batch processing |

### Moyasar Payment Gateway
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| moyasar_api_key | Password Input | Min: 32 chars | API key |
| moyasar_secret_key | Password Input | Min: 32 chars | Secret key |
| moyasar_webhook_url | URL Input | Valid HTTPS URL | Webhook endpoint |
| moyasar_environment | Radio Group | Live/Test | Environment mode |
| moyasar_supported_methods | Checkbox Group | Credit/Debit/STCPay/ApplePay | Payment methods |
| moyasar_currency | Dropdown | SAR/USD/EUR | Supported currencies |

## Security Configuration

### Password Policy Settings
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| minimum_password_length | Number Input | Range: 8-32 | Password length |
| require_uppercase | Checkbox | Boolean | Uppercase requirement |
| require_lowercase | Checkbox | Boolean | Lowercase requirement |
| require_numbers | Checkbox | Boolean | Number requirement |
| require_special_chars | Checkbox | Boolean | Special char requirement |
| password_expiry_days | Number Input | Range: 30-365 | Expiry period |
| password_history_count | Number Input | Range: 3-24 | History tracking |

### Session Management
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| session_timeout_minutes | Number Input | Range: 15-480 | Session timeout |
| admin_session_timeout | Number Input | Range: 15-240 | Admin timeout |
| max_concurrent_sessions | Number Input | Range: 1-10 | Session limit |
| session_refresh_threshold | Number Input | Range: 5-60 | Refresh timing |
| force_logout_on_password_change | Checkbox | Boolean | Security option |

### MFA Configuration
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| mfa_required_for_admin | Checkbox | Boolean | Admin MFA |
| mfa_required_for_vendors | Checkbox | Boolean | Vendor MFA |
| mfa_required_for_companies | Checkbox | Boolean | Company MFA |
| mfa_methods_allowed | Checkbox Group | SMS/Email/Authenticator | MFA methods |
| mfa_backup_codes_count | Number Input | Range: 5-10 | Backup codes |
| mfa_token_validity_minutes | Number Input | Range: 5-30 | Token lifetime |

## Notification Configuration

### Email Settings
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| smtp_server | Text Input | Valid FQDN | SMTP server |
| smtp_port | Number Input | Range: 25-587 | SMTP port |
| smtp_username | Text Input | Valid email | SMTP username |
| smtp_password | Password Input | Min: 8 chars | SMTP password |
| smtp_encryption | Dropdown | None/TLS/SSL | Encryption type |
| from_email_address | Email Input | Valid email | Sender address |
| from_display_name | Text Input | Max: 100 chars | Display name |

### SMS Gateway Settings
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| sms_provider | Dropdown | STC/Mobily/Zain/Unifonic | SMS provider |
| sms_api_endpoint | URL Input | Valid HTTPS URL | Provider API |
| sms_api_key | Password Input | Min: 16 chars | API key |
| sms_sender_name | Text Input | Max: 11 chars | Sender ID |
| sms_unicode_support | Checkbox | Boolean | Arabic support |
| sms_rate_limit | Number Input | Range: 100-1000 | SMS/hour limit |

### Notification Templates
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| template_name | Text Display | - | Template identifier |
| template_subject | Text Input | Max: 200 chars | Email subject |
| template_content_ar | Rich Text Editor | Max: 5000 chars | Arabic content |
| template_content_en | Rich Text Editor | Max: 5000 chars | English content |
| template_variables | Tag Input | Predefined variables | Dynamic content |
| template_preview | Preview Panel | - | Template preview |

## Localization Settings

### Language Configuration
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| default_language | Dropdown | Arabic/English | Default language |
| supported_languages | Checkbox Group | Languages available | Multi-language |
| rtl_support_enabled | Checkbox | Boolean | RTL layout |
| date_format | Dropdown | DD/MM/YYYY/MM/DD/YYYY | Date format |
| time_format | Radio Group | 12-hour/24-hour | Time format |
| number_format | Dropdown | 1,234.56/1 234,56 | Number format |

### Regional Settings
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| default_timezone | Dropdown | Timezone list | Default timezone |
| business_hours_start | Time Picker | Format: HH:MM | Start time |
| business_hours_end | Time Picker | Format: HH:MM | End time |
| business_days | Checkbox Group | Sun-Sat | Working days |
| holiday_calendar | Calendar Widget | - | National holidays |
| weekend_days | Checkbox Group | Fri/Sat/Sun | Weekend days |

## Performance Configuration

### Caching Settings
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| redis_cache_enabled | Checkbox | Boolean | Enable Redis |
| cache_default_ttl | Number Input | Range: 300-3600 seconds | Default TTL |
| cache_max_memory | Number Input | Range: 512-8192 MB | Memory limit |
| cache_eviction_policy | Dropdown | LRU/LFU/Random | Eviction strategy |
| page_cache_enabled | Checkbox | Boolean | Page caching |
| api_cache_enabled | Checkbox | Boolean | API response caching |

### Database Configuration
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| connection_pool_size | Number Input | Range: 10-100 | Pool size |
| connection_timeout | Number Input | Range: 5-60 seconds | Timeout |
| query_timeout | Number Input | Range: 30-300 seconds | Query timeout |
| slow_query_threshold | Number Input | Range: 1-10 seconds | Slow query limit |
| backup_retention_days | Number Input | Range: 7-365 | Backup retention |

## Configuration Management

### Approval Workflow
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| change_request_title | Text Input | Max: 200 chars | Change title |
| change_description | Textarea | Max: 1000 chars | Change details |
| business_justification | Textarea | Max: 500 chars | Justification |
| impact_assessment | Dropdown | Low/Medium/High | Impact level |
| rollback_plan | Textarea | Max: 500 chars | Rollback procedure |
| approver_selection | Multi-select | Admin users | Approvers |
| implementation_date | DateTime Picker | Min: current time | Scheduled time |

### Environment Management
| Field Name | Type | Validation | Notes |
|------------|------|------------|-------|
| source_environment | Dropdown | Environments list | Source env |
| target_environment | Dropdown | Environments list | Target env |
| config_sections | Checkbox Tree | Configuration sections | What to sync |
| include_secrets | Checkbox | Boolean | Include secrets |
| dry_run_mode | Checkbox | Boolean | Test mode |
| backup_before_sync | Checkbox | Boolean | Create backup |

## Responsive Design

### Mobile Breakpoints
- **Mobile (320-768px)**: Single column layout, collapsible sections
- **Tablet (768-1024px)**: Two-column layout, condensed forms
- **Desktop (1024px+)**: Full dashboard with all panels

### Touch Optimizations
- Large touch targets for toggle switches
- Swipe gestures for section navigation
- Pull-to-refresh for configuration status
- Touch-friendly form controls