# Vendor Dashboard
Central workspace for vendor business development managers to discover tender opportunities, track application submissions, manage company profile, and monitor performance metrics. Provides comprehensive view of available tenders, application statuses, wallet balance, and business growth indicators.

Layout Hierarchy:
- Header (Full-width, fixed): Platform navigation and user controls
- Content Container:
  - Left Sidebar: Main navigation menu
  - Main Dashboard Area: KPI cards, tender opportunities, application tracking, and performance widgets

## Platform Header
- Saudi Government emblem (right side for RTL)
- Platform logo and name: "منصة المناقصات" / "Tender Platform"
- Global search bar with icon (placeholder: "Search tenders by category, location, budget...")
- Language toggle (AR / EN)
- Notification bell icon with unread count badge
- User account menu dropdown:
  - User avatar with vendor company name
  - Vendor profile link
  - Account settings link
  - Wallet balance display: "SAR 15,000"
  - Subscription status badge: "Premium"
  - Logout option

## Left Sidebar Navigation
- Dashboard link (current page - highlighted in Saudi Green)
- Opportunities menu group:
  - Browse Tenders link
  - Saved Searches link with count badge "(3)"
  - Recommended Tenders link with count badge "(12)"
  - Alerts & Notifications link
- Applications menu group:
  - My Applications link with count badge "(15)"
  - Draft Applications link with count badge "(2)"
  - Submitted Applications link
  - Awarded Contracts link
- Profile menu group:
  - Company Profile link
  - Portfolio & Projects link
  - Certifications & Documents link
  - Performance Metrics link
- Financial menu group:
  - Wallet & Payments link
  - Subscription Management link
  - Transaction History link
- Communications menu group:
  - Messages link with unread badge "(3)"
  - Q&A Participation link
- Support link with help icon

## Dashboard Overview - KPI Cards
- Four KPI metric cards in horizontal row:

  **Available Opportunities Card**
  - Large number: "47"
  - Label: "Matching Tenders"
  - Icon: Search document icon (Saudi Green)
  - Sub-metrics:
    - "12 New Today"
    - "23 Closing This Week"
    - "8 High Match Score"
  - Trend indicator: "+15 vs last week"

  **Active Applications Card**
  - Large number: "15"
  - Label: "Applications in Progress"
  - Icon: Document stack icon (Trust Blue)
  - Sub-metrics:
    - "2 Draft"
    - "8 Under Review"
    - "5 Shortlisted"
  - Alert badge: "3 Require Action"

  **Win Rate Card**
  - Large number: "32%"
  - Label: "Success Rate (Last 6 Months)"
  - Icon: Trophy icon (Royal Gold)
  - Sub-metrics:
    - "8 Contracts Won"
    - "25 Total Applications"
    - "SAR 12.8M Won Value"
  - Trend indicator: "+8% vs previous period"

  **Wallet & Subscription Card**
  - Large number: "SAR 15,000"
  - Label: "Available Balance"
  - Icon: Wallet icon (Success Green)
  - Sub-metrics:
    - "Premium Plan Active"
    - "Renews: Mar 15, 2026"
    - "SAR 2,500 pending payment"
  - Quick action link: "Manage Subscription"

## Quick Actions Panel
- Section heading: "Quick Actions"
- Action button grid (3 columns):
  - Browse Tenders button:
    - Icon: Search
    - Label: "Find Opportunities"
    - Badge: "47 Matching"
  - Create Application button:
    - Icon: Plus document
    - Label: "New Application"
    - Description: "Start tender proposal"
  - Update Profile button:
    - Icon: User edit
    - Label: "Update Profile"
    - Description: "Improve match score"
  - Add Funds button:
    - Icon: Wallet plus
    - Label: "Top Up Wallet"
    - Description: "Add balance"
  - View Analytics button:
    - Icon: Chart line
    - Label: "Performance Report"
    - Description: "Track metrics"
  - Messages button:
    - Icon: Message circle
    - Label: "Messages"
    - Badge: "3 Unread"

## Recommended Tender Opportunities Section
- Section heading: "Recommended for You"
- Match score explanation tooltip: "Based on your profile, certifications, and past performance"
- Filter pills (horizontal scroll):
  - "All Categories" (selected)
  - "Technology"
  - "Services"
  - "Construction"
  - "Manufacturing"
  - Location filter: "Riyadh Region"
  - Budget range filter: "SAR 500K - 5M"
- Sort dropdown: "Best Match Score"
- Tender opportunity cards grid (2-3 columns):

  **Card 1: High Match Score (92%)**
  - Match score badge: "92% Match" (Saudi Green)
  - Tender ID: TND-2026-001234
  - Tender title: "IT Infrastructure Equipment Supply"
  - Company: "National Manufacturing Co."
  - Company verification badge: "Verified" (check icon)
  - Category badges: "Technology" + "Equipment"
  - Location: "Riyadh, Saudi Arabia" with map pin icon
  - Budget: "SAR 2,500,000"
  - Closing date: "15 Feb 2026, 11:59 PM" with countdown badge "3 days left" (Alert Red)
  - Applicants count: "18 applications"
  - Key requirements preview (2-3 bullet points):
    - "ISO 9001 certification required"
    - "Minimum 5 years experience"
    - "Local delivery capability"
  - Actions:
    - Primary button: "Apply Now" (Saudi Green)
    - Secondary button: "Save" (outlined) with bookmark icon
    - Icon button: "Share" with share icon

  **Card 2: Medium Match Score (78%)**
  - Match score badge: "78% Match" (Trust Blue)
  - Tender ID: TND-2026-001228
  - Tender title: "Facility Management Services - Multi-site Contract"
  - Company: "Gulf Enterprises Group"
  - Company verification badge: "Verified"
  - Category badges: "Services" + "Facility Management"
  - Location: "Jeddah, Saudi Arabia"
  - Budget: "SAR 1,200,000 (Annual)"
  - Closing date: "12 Feb 2026, 11:59 PM" with countdown "Today" (Alert Red)
  - Applicants count: "24 applications"
  - Key requirements:
    - "24/7 operations capability"
    - "Minimum 10 staff members"
    - "Emergency response plan"
  - Actions: Apply Now / Save / Share

  **Card 3: High Match Score (88%)**
  - Match score badge: "88% Match" (Saudi Green)
  - Tender ID: TND-2026-001220
  - Tender title: "Office Furniture & Equipment Supply"
  - Company: "Modern Business Solutions"
  - Company verification badge: "Verified"
  - Category badges: "Procurement" + "Furniture"
  - Location: "Dammam, Saudi Arabia"
  - Budget: "SAR 450,000"
  - Closing date: "20 Feb 2026, 11:59 PM" with countdown "8 days left" (Success Green)
  - Applicants count: "12 applications"
  - Key requirements:
    - "Ergonomic certification"
    - "Installation included"
    - "2-year warranty minimum"
  - Actions: Apply Now / Save / Share

  **Card 4: Medium Match Score (75%)**
  - Match score badge: "75% Match" (Trust Blue)
  - Tender ID: TND-2026-001215
  - Tender title: "Construction Materials - Bulk Supply Contract"
  - Company: "Royal Construction Projects"
  - Company verification badge: "Verified"
  - Category badges: "Construction" + "Materials"
  - Location: "Riyadh, Saudi Arabia"
  - Budget: "SAR 3,800,000"
  - Closing date: "25 Feb 2026, 11:59 PM" with countdown "13 days left" (Success Green)
  - Applicants count: "9 applications"
  - Key requirements:
    - "SASO certification"
    - "Large volume capacity"
    - "Flexible delivery schedule"
  - Actions: Apply Now / Save / Share

- Pagination controls: "Showing 1-4 of 47"
- "View All Opportunities" link

## My Applications Status Section
- Section heading: "Application Tracking"
- Status filter tabs: All (15) / Draft (2) / Submitted (8) / Under Review (8) / Shortlisted (5) / Awarded (3) / Rejected (4)
- Data table displaying application statuses:

  **Table Columns:**
  - Tender Title (clickable): "IT Infrastructure Equipment Supply"
  - Tender ID: "TND-2026-001234"
  - Company: "National Manufacturing Co."
  - Application Status badge: "Draft" (gray) / "Submitted" (Trust Blue) / "Under Review" (Warning Sand) / "Shortlisted" (Success Green) / "Awarded" (Royal Gold) / "Rejected" (Alert Red)
  - Submitted Date: "10 Feb 2026, 2:30 PM"
  - Proposed Budget: "SAR 2,350,000"
  - Evaluation Score: "85/100" (if available) or "-"
  - Last Updated: "11 Feb 2026, 10:15 AM"
  - Actions: View Application / Edit (if draft) / Withdraw / Message Company / Download Receipt

  **Table Rows (example data - 8-10 rows):**
  - Row 1: IT Infrastructure Equipment Supply | TND-001234 | National Manufacturing | Submitted | 10 Feb, 2:30 PM | SAR 2,350,000 | 85/100 | 11 Feb, 10:15 AM
  - Row 2: Facility Management Services | TND-001228 | Gulf Enterprises | Under Review | 8 Feb, 4:45 PM | SAR 1,150,000 | 92/100 | 10 Feb, 3:20 PM
  - Row 3: Office Furniture Supply | TND-001220 | Modern Business | Draft | 11 Feb, 11:20 AM | SAR 440,000 | - | 11 Feb, 11:20 AM
  - Row 4: Construction Materials | TND-001215 | Royal Construction | Shortlisted | 9 Feb, 3:00 PM | SAR 3,750,000 | 88/100 | 11 Feb, 9:45 AM
  - Row 5: Marketing Services Campaign | TND-001210 | Tech Innovations | Awarded | 5 Feb, 1:15 PM | SAR 780,000 | 94/100 | 9 Feb, 4:00 PM
  - Row 6: Transportation Fleet Leasing | TND-001205 | Logistics Masters | Under Review | 7 Feb, 10:30 AM | SAR 6,400,000 | 79/100 | 10 Feb, 2:10 PM
  - Row 7: Software Development Project | TND-001198 | Digital Solutions | Rejected | 4 Feb, 3:45 PM | SAR 920,000 | 62/100 | 6 Feb, 11:00 AM
  - Row 8: Maintenance Services Contract | TND-001190 | Green Services | Shortlisted | 3 Feb, 9:20 AM | SAR 560,000 | 87/100 | 8 Feb, 2:45 PM

- Bulk actions toolbar (when rows selected):
  - "Export Selected" button
  - "Withdraw Selected" button
- Pagination controls: "Showing 1-8 of 15"
- "View Application Archive" link

## Recent Activity & Notifications Feed
- Section heading: "Recent Activity"
- "Mark All as Read" link
- Timeline-style activity list (6-8 recent events):
  - Activity 1:
    - Icon: Star (Royal Gold)
    - Title: "Application shortlisted!"
    - Description: "Your proposal for Facility Management Services has been shortlisted (Score: 92/100)"
    - Timestamp: "1 hour ago"
    - Action button: "View Application" (small primary button)
  - Activity 2:
    - Icon: Alert triangle (Warning Sand)
    - Title: "Tender closing soon"
    - Description: "IT Infrastructure Equipment Supply closes in 3 days - application pending submission"
    - Timestamp: "3 hours ago"
    - Action link: "Complete Application"
  - Activity 3:
    - Icon: Message (Trust Blue)
    - Title: "New message from company"
    - Description: "National Manufacturing Co. sent clarification about technical requirements"
    - Timestamp: "5 hours ago"
    - Action link: "Read Message"
  - Activity 4:
    - Icon: Bell (Saudi Green)
    - Title: "New tender matches your profile"
    - Description: "Office Furniture Supply (88% match) - 8 days remaining"
    - Timestamp: "1 day ago"
    - Action link: "View Tender"
  - Activity 5:
    - Icon: Trophy (Royal Gold)
    - Title: "Contract awarded!"
    - Description: "Congratulations! Marketing Services Campaign contract awarded (SAR 780K)"
    - Timestamp: "1 day ago"
    - Action link: "View Contract Details"
  - Activity 6:
    - Icon: X circle (Alert Red)
    - Title: "Application not selected"
    - Description: "Software Development Project - feedback available from evaluator"
    - Timestamp: "2 days ago"
    - Action link: "View Feedback"
  - Activity 7:
    - Icon: Document check (Success Green)
    - Title: "Application submitted successfully"
    - Description: "IT Infrastructure Equipment Supply - Reference ID: APP-2026-00892"
    - Timestamp: "2 days ago"
    - Action link: "Download Receipt"

## Vendor Performance Metrics Widget
- Section heading: "Your Performance"
- Date range selector: "Last 6 Months" dropdown
- Performance score card:
  - Overall score: "4.6 / 5.0" (large display)
  - Star rating visualization: ★★★★★
  - Based on: "8 completed contracts"
  - Ranking badge: "Top 15% of Vendors"
- Detailed metrics grid (2x2):
  - On-Time Delivery metric:
    - Score: "95%"
    - Visual: Progress bar
    - Comparison: "+5% improvement"
  - Quality Rating metric:
    - Score: "4.8 / 5.0"
    - Visual: Stars
    - Comparison: "Excellent"
  - Communication Rating metric:
    - Score: "4.5 / 5.0"
    - Visual: Stars
    - Comparison: "Very Good"
  - Client Satisfaction metric:
    - Score: "92%"
    - Visual: Progress bar
    - Comparison: "Above average"
- "View Detailed Analytics" link
- "Request Performance Certificate" button (outlined)

## Financial Summary Widget
- Section heading: "Financial Overview"
- Date range: "Last 30 Days"
- Financial cards (3 columns):
  - Revenue Earned card:
    - Amount: "SAR 780,000"
    - Label: "Contract Value Won"
    - Sub-text: "From 1 awarded contract"
    - Icon: Money stack (Success Green)
  - Platform Fees card:
    - Amount: "SAR 39,000"
    - Label: "Commission Paid (5%)"
    - Sub-text: "Based on contract value"
    - Icon: Receipt (Trust Blue)
  - Net Earnings card:
    - Amount: "SAR 741,000"
    - Label: "Net After Commission"
    - Sub-text: "Pending payment"
    - Icon: Wallet (Royal Gold)
- Wallet transaction summary:
  - Current balance: "SAR 15,000"
  - Subscription cost: "SAR 2,500/month (Premium)"
  - Next billing date: "Mar 15, 2026"
  - Recent transactions link: "View Transaction History"
- "Download Financial Statement" link

## Upcoming Deadlines Widget
- Section heading: "Tender Deadlines"
- Priority indicator: "2 Urgent Deadlines"
- Deadline list (5-6 items sorted by urgency):
  - Deadline 1:
    - Date badge: "Today" (Alert Red)
    - Time: "11:59 PM"
    - Tender: "Facility Management Services"
    - Status: "Draft application - not submitted"
    - Urgency: "Critical"
    - Action button: "Complete Now" (small alert button)
  - Deadline 2:
    - Date badge: "3 days" (Warning Sand)
    - Time: "11:59 PM"
    - Tender: "IT Infrastructure Equipment Supply"
    - Status: "Application in draft"
    - Urgency: "High"
    - Action link: "Finish Application"
  - Deadline 3:
    - Date badge: "8 days" (Success Green)
    - Time: "11:59 PM"
    - Tender: "Office Furniture Supply"
    - Status: "Opportunity to apply (88% match)"
    - Urgency: "Medium"
    - Action link: "Apply"
  - Deadline 4:
    - Date badge: "13 days" (Success Green)
    - Time: "11:59 PM"
    - Tender: "Construction Materials"
    - Status: "Shortlisted - awaiting decision"
    - Urgency: "Low"
    - Action link: "View Status"
  - Deadline 5:
    - Date badge: "15 days" (Success Green)
    - Time: "11:59 PM"
    - Tender: "Security Services Contract"
    - Status: "Opportunity to apply (72% match)"
    - Urgency: "Low"
    - Action link: "View Tender"
- "View All Deadlines" link

## Profile Completion Prompt (if profile incomplete)
- Alert banner style (dismissible)
- Icon: Info circle (Warning Sand)
- Heading: "Complete Your Profile to Improve Match Score"
- Description: "Your profile is 65% complete. Add certifications, past projects, and service areas to increase visibility."
- Progress bar: 65% filled
- Missing items list:
  - "Upload ISO certifications"
  - "Add 3 more completed projects"
  - "Update service coverage areas"
- Action button: "Complete Profile Now" (primary)
- Dismiss button: "X" (top right)
