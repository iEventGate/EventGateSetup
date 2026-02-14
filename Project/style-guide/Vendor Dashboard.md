# Company Dashboard
Main control center for procurement managers to monitor active tenders, review vendor applications, track financial performance, and access quick actions for tender management. Provides comprehensive overview of tender lifecycle, application statuses, and key performance metrics.

Layout Hierarchy:
- Header (Full-width, fixed): Platform navigation and user controls
- Content Container:
  - Left Sidebar: Main navigation menu
  - Main Dashboard Area: KPI cards, active tenders, quick actions, and data tables

## Platform Header
- Saudi Government emblem (right side for RTL)
- Platform logo and name: "منصة المناقصات" / "Tender Platform"
- Global search bar with icon (placeholder: "Search tenders, vendors, applications...")
- Language toggle (AR / EN)
- Notification bell icon with unread count badge
- User account menu dropdown:
  - User avatar with company name
  - Company profile link
  - Account settings link
  - Wallet balance display: "SAR 50,000"
  - Logout option

## Left Sidebar Navigation
- Dashboard link (current page - highlighted in Saudi Green)
- Tenders menu group:
  - My Tenders link with count badge "(12)"
  - Create New Tender link with plus icon
  - Draft Tenders link
  - Archived Tenders link
- Applications menu group:
  - Pending Reviews link with count badge "(28)"
  - Shortlisted Applications link
  - Awarded Contracts link
- Vendors menu group:
  - Vendor Discovery link
  - Saved Vendors link
  - Vendor Comparison link
- Financial menu group:
  - Wallet & Payments link
  - Financial Reports link
  - Subscription Management link
- Communications menu group:
  - Messages link with unread badge "(5)"
  - Q&A Forum link
- Support link with help icon

## Dashboard Overview - KPI Cards
- Four KPI metric cards in horizontal row:

  **Active Tenders Card**
  - Large number: "12"
  - Label: "Active Tenders"
  - Icon: Document icon (Saudi Green)
  - Sub-metrics:
    - "3 Published"
    - "6 Under Review"
    - "3 Closing Soon"
  - Trend indicator: "+2 this week" (small text)

  **Pending Applications Card**
  - Large number: "28"
  - Label: "Applications to Review"
  - Icon: Inbox icon (Warning Sand)
  - Sub-metrics:
    - "15 New Submissions"
    - "8 Under Evaluation"
    - "5 Require Action"
  - Alert badge: "Urgent" (for approaching deadlines)

  **Awarded Contracts Card**
  - Large number: "8"
  - Label: "Awarded This Quarter"
  - Icon: Handshake icon (Success Green)
  - Sub-metrics:
    - "SAR 12.5M Total Value"
    - "6 In Progress"
    - "2 Completed"
  - Trend indicator: "+33% vs last quarter"

  **Wallet Balance Card**
  - Large number: "SAR 50,000"
  - Label: "Available Balance"
  - Icon: Wallet icon (Trust Blue)
  - Sub-metrics:
    - "Last topped up: Feb 10"
    - "SAR 5,000 pending"
  - Quick action link: "Add Funds"

## Quick Actions Panel
- Section heading: "Quick Actions"
- Action button grid (3 columns):
  - Create New Tender button:
    - Icon: Plus document
    - Label: "Create Tender"
    - Description: "Launch new procurement event"
  - Review Applications button:
    - Icon: Clipboard check
    - Label: "Review Applications"
    - Badge: "28 Pending"
  - Discover Vendors button:
    - Icon: Search users
    - Label: "Find Vendors"
    - Description: "Browse verified suppliers"
  - Award Contract button:
    - Icon: Award
    - Label: "Award Contract"
    - Description: "Finalize vendor selection"
  - Generate Report button:
    - Icon: Chart bar
    - Label: "Financial Report"
    - Description: "View spending analytics"
  - Message Vendors button:
    - Icon: Message circle
    - Label: "Messages"
    - Badge: "5 Unread"

## Active Tenders Section
- Section heading: "My Active Tenders"
- View toggle buttons: Grid View / List View (List selected)
- Filter dropdown: "All Statuses" with options (Published, Under Review, Closing Soon)
- Sort dropdown: "Most Recent"
- Data table displaying active tenders:

  **Table Columns:**
  - Tender ID (clickable): "TND-2026-001234"
  - Tender Title: "IT Infrastructure Equipment Supply"
  - Category badge: "Technology"
  - Status badge: "Published" (Saudi Green) / "Under Review" (Warning Sand) / "Closing Soon" (Alert Red)
  - Applications count: "18 Applications" (clickable)
  - Closing Date: "15 Feb 2026, 11:59 PM" with countdown "3 days left"
  - Budget: "SAR 2,500,000"
  - Actions dropdown: View Details / Edit / Extend Deadline / Close Early / Cancel

  **Table Rows (example data - 8-10 rows):**
  - Row 1: TND-2026-001234 | IT Infrastructure Equipment Supply | Technology | Published | 18 Applications | 15 Feb 2026 (3 days) | SAR 2,500,000
  - Row 2: TND-2026-001228 | Facility Management Services | Services | Under Review | 24 Applications | 12 Feb 2026 (Today) | SAR 1,200,000
  - Row 3: TND-2026-001225 | Raw Materials Procurement | Manufacturing | Closing Soon | 31 Applications | 11 Feb 2026 (Closed) | SAR 5,000,000
  - Row 4: TND-2026-001220 | Office Furniture Supply | Procurement | Published | 12 Applications | 20 Feb 2026 (8 days) | SAR 450,000
  - Row 5: TND-2026-001215 | Construction Materials | Construction | Published | 9 Applications | 25 Feb 2026 (13 days) | SAR 3,800,000
  - Row 6: TND-2026-001210 | Marketing Services | Services | Under Review | 15 Applications | 14 Feb 2026 (2 days) | SAR 800,000
  - Row 7: TND-2026-001205 | Transportation Fleet | Logistics | Under Review | 21 Applications | 18 Feb 2026 (6 days) | SAR 6,500,000
  - Row 8: TND-2026-001198 | Software Licenses | Technology | Closing Soon | 7 Applications | 13 Feb 2026 (1 day) | SAR 950,000

- Pagination controls: "Showing 1-8 of 12" with Previous / Next buttons
- "View All Tenders" link

## Pending Applications Section
- Section heading: "Applications Requiring Review"
- Priority badge: "High Priority - 15 New Submissions"
- Filter tabs: All Applications / New / Under Evaluation / Shortlisted / Rejected
- Data table displaying pending applications:

  **Table Columns:**
  - Vendor Name (clickable): "Al-Rashid Trading Co."
  - Vendor Rating: 4.5 stars with "(23 reviews)"
  - Tender: "IT Infrastructure Equipment Supply" (TND-2026-001234)
  - Application Status badge: "New" (Trust Blue) / "Under Evaluation" (Warning Sand) / "Shortlisted" (Success Green)
  - Submitted Date: "10 Feb 2026, 2:30 PM" with age "2 days ago"
  - Proposed Budget: "SAR 2,350,000"
  - Evaluation Score: "85/100" (if scored) or "Not Scored"
  - Actions: View Application / Score / Shortlist / Reject / Message Vendor

  **Table Rows (example data - 6-8 rows):**
  - Row 1: Al-Rashid Trading Co. | ★★★★★ 4.5 (23) | IT Infrastructure (TND-001234) | New | 10 Feb, 2:30 PM (2 days) | SAR 2,350,000 | Not Scored
  - Row 2: Advanced Solutions Ltd. | ★★★★☆ 4.2 (18) | IT Infrastructure (TND-001234) | Under Evaluation | 10 Feb, 10:15 AM (2 days) | SAR 2,480,000 | 85/100
  - Row 3: Premium Suppliers | ★★★★★ 4.8 (31) | Facility Management (TND-001228) | Shortlisted | 8 Feb, 4:45 PM (4 days) | SAR 1,150,000 | 92/100
  - Row 4: Gulf Tech Systems | ★★★★☆ 4.3 (15) | IT Infrastructure (TND-001234) | New | 11 Feb, 11:20 AM (1 day) | SAR 2,290,000 | Not Scored
  - Row 5: National Services Co. | ★★★★★ 4.6 (28) | Facility Management (TND-001228) | Under Evaluation | 9 Feb, 3:00 PM (3 days) | SAR 1,180,000 | 88/100
  - Row 6: Modern Equipment | ★★★★☆ 4.1 (12) | Office Furniture (TND-001220) | New | 11 Feb, 9:45 AM (1 day) | SAR 440,000 | Not Scored

- Bulk actions toolbar (appears when rows selected):
  - Checkbox: "Select All"
  - "Shortlist Selected" button
  - "Reject Selected" button
  - "Export Selection" button
- Pagination controls: "Showing 1-6 of 28"
- "View All Applications" link

## Recent Activity Feed
- Section heading: "Recent Activity"
- Timeline-style activity list (5-7 recent events):
  - Activity 1:
    - Icon: Document check (Success Green)
    - Title: "New application received"
    - Description: "Al-Rashid Trading Co. submitted proposal for TND-2026-001234"
    - Timestamp: "2 hours ago"
    - Action link: "Review Application"
  - Activity 2:
    - Icon: Clock (Warning Sand)
    - Title: "Tender closing soon"
    - Description: "IT Infrastructure Equipment Supply closes in 3 days"
    - Timestamp: "5 hours ago"
    - Action link: "View Tender"
  - Activity 3:
    - Icon: Award (Success Green)
    - Title: "Contract awarded"
    - Description: "Premium Suppliers awarded for Facility Management tender"
    - Timestamp: "1 day ago"
    - Action link: "View Contract"
  - Activity 4:
    - Icon: Message (Trust Blue)
    - Title: "New message from vendor"
    - Description: "Gulf Tech Systems sent clarification question"
    - Timestamp: "1 day ago"
    - Action link: "Reply"
  - Activity 5:
    - Icon: User check (Success Green)
    - Title: "Vendor verified"
    - Description: "Modern Equipment completed verification process"
    - Timestamp: "2 days ago"

## Performance Analytics Widget
- Section heading: "Procurement Performance"
- Date range selector: "Last 30 Days" dropdown
- Metrics grid (2x2):
  - Average Time to Award metric:
    - Value: "18 days"
    - Comparison: "-3 days vs previous period" (Success Green)
  - Cost Savings metric:
    - Value: "12.5%"
    - Comparison: "Below budget average"
  - Vendor Satisfaction metric:
    - Value: "4.6/5.0"
    - Stars visualization
  - Tender Completion Rate metric:
    - Value: "94%"
    - Progress bar visualization
- "View Detailed Analytics" link

## Upcoming Deadlines Widget
- Section heading: "Upcoming Deadlines"
- Priority indicator: "3 Critical Deadlines"
- Deadline list (5-6 items):
  - Deadline 1:
    - Date badge: "Today"
    - Time: "11:59 PM"
    - Title: "Facility Management Services - Application Review"
    - Status: "28 applications pending"
    - Priority: "High" (Alert Red)
  - Deadline 2:
    - Date badge: "Tomorrow"
    - Time: "11:59 PM"
    - Title: "Software Licenses - Tender Closing"
    - Status: "7 applications received"
    - Priority: "Medium" (Warning Sand)
  - Deadline 3:
    - Date badge: "3 days"
    - Time: "11:59 PM"
    - Title: "IT Infrastructure - Tender Closing"
    - Status: "18 applications received"
    - Priority: "High" (Alert Red)
  - Deadline 4:
    - Date badge: "6 days"
    - Time: "11:59 PM"
    - Title: "Transportation Fleet - Application Review"
    - Status: "21 applications pending"
    - Priority: "Medium" (Warning Sand)
  - Deadline 5:
    - Date badge: "8 days"
    - Time: "11:59 PM"
    - Title: "Office Furniture - Tender Closing"
    - Status: "12 applications received"
    - Priority: "Low" (Success Green)
- "View All Deadlines" link
