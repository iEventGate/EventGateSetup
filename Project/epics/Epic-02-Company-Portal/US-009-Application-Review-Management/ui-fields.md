# UI Fields: Application Review and Management

## Application List Interface

### Application Overview Table
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| event_filter | enum | No | User's active events | All Events | Filter bar | - |
| status_filter | multi-select | No | [New, Under Review, Shortlisted, Rejected] | [New, Under Review] | Filter bar | - |
| date_range_filter | daterange | No | Valid date range | Last 30 days | Filter bar | "Invalid date range" |
| vendor_search | string | No | Max 100 chars | - | Filter bar | - |
| sort_by | enum | No | [Date, Vendor Name, Rating, Status] | Date | Sort dropdown | - |
| sort_order | enum | No | [Newest First, Oldest First] | Newest First | Sort dropdown | - |

### Application List Items
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| vendor_name | string | Display | Clickable link | - | List item header | - |
| vendor_rating | number | Display | Star display | - | List item header | - |
| event_title | string | Display | Clickable link | - | List item subheader | - |
| application_status | enum | Display | Status badge | - | List item corner | - |
| submission_date | datetime | Display | Relative time | - | List item details | - |
| proposal_value | currency | Display | SAR format | - | List item details | - |
| review_priority | enum | Display | [High, Medium, Low] | Medium | List item indicator | - |
| quick_actions | buttons | Action | [View, Message, Shortlist] | - | List item actions | - |

## Detailed Application Review

### Application Header
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| vendor_profile_summary | component | Display | Vendor key info | - | Review header | - |
| application_timeline | component | Display | Status progression | - | Review header | - |
| event_requirements | component | Display | Original requirements | - | Review header | - |
| review_status | enum | Action | [New, Under Review, Shortlisted, Rejected] | Under Review | Status controls | - |
| assign_reviewer | enum | No | Team member list | Current user | Assignment controls | - |

### Proposal Content Sections
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| technical_proposal | component | Display | Document viewer | - | Content tab 1 | "Document failed to load" |
| financial_proposal | component | Display | Price breakdown | - | Content tab 2 | - |
| company_experience | component | Display | Portfolio/references | - | Content tab 3 | - |
| timeline_proposal | component | Display | Project schedule | - | Content tab 4 | - |
| certifications | component | Display | License documents | - | Content tab 5 | - |

### Evaluation Interface
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| technical_score | range | No | 1-10 scale | - | Evaluation panel | "Score required for shortlisting" |
| price_competitiveness | range | No | 1-10 scale | - | Evaluation panel | - |
| experience_relevance | range | No | 1-10 scale | - | Evaluation panel | - |
| overall_rating | number | Display | Auto-calculated | Calculated | Evaluation panel | - |
| evaluation_notes | textarea | No | Max 2000 chars | - | Evaluation panel | - |
| recommendation | enum | No | [Recommend, Consider, Do Not Recommend] | - | Evaluation panel | - |

## Communication Interface

### Messaging Panel
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| message_thread | component | Display | Previous messages | - | Communication tab | - |
| new_message | textarea | Yes | Max 1000 chars | - | Message compose | "Message required" |
| message_type | enum | No | [Question, Clarification, Decision] | Question | Message options | - |
| response_deadline | datetime | No | Future date | +48 hours | Message options | "Deadline must be in future" |
| send_message_btn | button | Action | - | - | Message actions | - |
| message_templates | enum | No | Predefined templates | - | Message options | - |

### Bulk Communication
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| selected_vendors | array | Display | Checkbox selection | [] | Bulk actions bar | "Select vendors first" |
| bulk_message_type | enum | Yes | [Status Update, Request, Notification] | Status Update | Bulk compose | "Select message type" |
| bulk_message_content | textarea | Yes | Max 1500 chars | - | Bulk compose | "Message content required" |
| send_to_all_btn | button | Action | Confirmation required | - | Bulk actions | - |

## Decision Making Tools

### Vendor Comparison Interface
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| comparison_vendors | array | Display | 2-6 vendors max | [] | Comparison view | "Select 2-6 vendors" |
| comparison_criteria | list | Display | Evaluation factors | Standard criteria | Comparison table | - |
| side_by_side_scores | table | Display | Score comparison | - | Comparison table | - |
| recommendation_summary | component | Display | AI-assisted insights | - | Comparison summary | - |
| export_comparison_btn | button | Action | - | - | Comparison actions | - |

### Decision Recording
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| shortlist_selection | multi-select | No | Available vendors | [] | Decision panel | - |
| rejection_reasons | multi-select | Conditional | Predefined reasons | [] | Decision panel | "Reason required for rejection" |
| decision_notes | textarea | No | Max 1000 chars | - | Decision panel | - |
| notify_vendors | boolean | No | - | true | Decision panel | - |
| finalize_decision_btn | button | Action | Confirmation required | - | Decision actions | - |

## Analytics and Reporting

### Review Performance Metrics
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| applications_reviewed | number | Display | Count | Calculated | Analytics panel | - |
| average_review_time | number | Display | Hours/days | Calculated | Analytics panel | - |
| shortlist_rate | percentage | Display | % shortlisted | Calculated | Analytics panel | - |
| vendor_satisfaction | number | Display | Feedback score | Calculated | Analytics panel | - |

### Export and Reporting
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| export_format | enum | No | [PDF, Excel, CSV] | PDF | Export options | - |
| export_scope | enum | No | [Current View, All Applications] | Current View | Export options | - |
| include_documents | boolean | No | - | false | Export options | - |
| generate_report_btn | button | Action | - | - | Export actions | - |

## Dynamic Behavior Rules
- Real-time status updates across all team members
- Auto-save of evaluation notes and scores
- Progressive loading of large document sets
- Responsive design for mobile review capabilities
- Keyboard shortcuts for efficient navigation
- Contextual help and tooltips for evaluation criteria
- Integration with calendar for deadline tracking