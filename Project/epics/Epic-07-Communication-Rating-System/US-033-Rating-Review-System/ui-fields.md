# UI Fields - US-033: Rating Review System

## Rating Submission Interface

### Overall Rating Section

#### Primary Rating Widget
- **Field Type**: Star rating component (1-5 stars)
- **Label**: "Overall Rating" (English) / "التقييم العام" (Arabic)
- **Features**:
  - Interactive star hover effects
  - Half-star precision (0.5 increments)
  - Visual feedback on selection
  - Touch-friendly for mobile (min 44px touch targets)
- **Validation**: Required
- **Display**: Large star icons (32px) with rating text labels

#### Rating Categories
- **Field Type**: Multiple star rating widgets
- **Categories**:
  1. **Quality of Work** / "جودة العمل"
     - Scale: 1-5 stars
     - Description: "Technical competence and deliverable quality"
  2. **Timeliness** / "الالتزام بالمواعيد"
     - Scale: 1-5 stars
     - Description: "Meeting deadlines and schedules"
  3. **Communication** / "التواصل"
     - Scale: 1-5 stars
     - Description: "Responsiveness and clarity of communication"
  4. **Value for Money** / "القيمة مقابل المال"
     - Scale: 1-5 stars
     - Description: "Pricing fairness and value delivered"
  5. **Professionalism** / "الاحترافية"
     - Scale: 1-5 stars
     - Description: "Professional conduct and reliability"
- **Validation**: All categories required
- **Layout**: Grid layout (2 columns on desktop, 1 on mobile)

### Review Content Section

#### Written Review
- **Field Type**: Rich text area
- **Label**: "Share Your Experience" (English) / "شارك تجربتك" (Arabic)
- **Validation**:
  - Required: Yes
  - Min Length: 50 characters
  - Max Length: 2000 characters
  - Content moderation: Automatic profanity filtering
- **Features**:
  - Character counter
  - Spell check support
  - Auto-save draft every 30 seconds
  - Template suggestions based on rating level
- **Placeholder**: "Describe your experience working with this [company/vendor]..."

#### Project Context
- **Field Type**: Dropdown + text input
- **Label**: "Project Type" (English) / "نوع المشروع" (Arabic)
- **Options**:
  - Construction / البناء
  - IT Services / خدمات تقنية المعلومات
  - Consulting / استشارات
  - Supply & Equipment / التوريد والمعدات
  - Maintenance / الصيانة
  - Other (specify) / أخرى (حدد)
- **Validation**: Required
- **Additional Field**: Custom project description if "Other" selected

#### Project Value Range
- **Field Type**: Dropdown
- **Label**: "Project Value" (English) / "قيمة المشروع" (Arabic)
- **Options**:
  - Less than 50,000 SAR / أقل من 50,000 ريال
  - 50,000 - 250,000 SAR / 50,000 - 250,000 ريال
  - 250,000 - 1,000,000 SAR / 250,000 - 1,000,000 ريال
  - 1,000,000 - 5,000,000 SAR / 1,000,000 - 5,000,000 ريال
  - Above 5,000,000 SAR / أكثر من 5,000,000 ريال
- **Validation**: Optional
- **Privacy**: Used for context, not displayed publicly

#### Project Duration
- **Field Type**: Dropdown
- **Label**: "Project Duration" (English) / "مدة المشروع" (Arabic)
- **Options**:
  - Less than 1 month / أقل من شهر
  - 1-3 months / 1-3 أشهر
  - 3-6 months / 3-6 أشهر
  - 6-12 months / 6-12 شهر
  - More than 1 year / أكثر من سنة
- **Validation**: Optional

### Privacy and Publication Settings

#### Review Visibility
- **Field Type**: Radio buttons
- **Label**: "Review Visibility" (English) / "رؤية المراجعة" (Arabic)
- **Options**:
  - Public (default) / عام
  - Anonymous / مجهول الهوية
  - Private (admin only) / خاص (المدير فقط)
- **Description**: Explanation of each visibility level

#### Recommendation Status
- **Field Type**: Radio buttons
- **Label**: "Would you recommend?" (English) / "هل توصي بـ؟" (Arabic)
- **Options**:
  - Yes, definitely / نعم، بالتأكيد
  - Yes, with reservations / نعم، مع بعض التحفظات
  - No / لا
- **Validation**: Required
- **Display**: Large, visually distinct buttons

### Attachment Section

#### Supporting Evidence
- **Field Type**: File upload (optional)
- **Label**: "Supporting Documents" (English) / "الوثائق المساعدة" (Arabic)
- **Validation**:
  - Max files: 3
  - Max size: 5MB per file
  - Allowed types: PDF, JPG, PNG, DOC, DOCX
- **Features**:
  - Drag and drop upload
  - Progress indicators
  - File preview thumbnails
- **Privacy Note**: "Files will be reviewed by administrators before publication"

## Rating Display Interface

### Profile Rating Summary

#### Overall Score Display
- **Component**: Large rating badge
- **Elements**:
  - Average star rating (prominent, 48px stars)
  - Numerical score (e.g., "4.7 out of 5")
  - Total review count (e.g., "Based on 23 reviews")
  - Rating distribution chart (horizontal bar chart)
- **Layout**: Card-style component with visual prominence

#### Rating Breakdown
- **Component**: Category rating cards
- **Display**: 
  - Category name
  - Average star rating (24px stars)
  - Numerical average
  - Individual category charts
- **Layout**: Grid of smaller cards below main rating

#### Quick Stats
- **Elements**:
  - Recommendation percentage (e.g., "92% would recommend")
  - Recent rating trend (arrow indicator)
  - Response rate to reviews
  - Average project value (if disclosed)
- **Style**: Clean, icon-based display with tooltips

### Individual Review Display

#### Review Card Header
- **Reviewer Info**:
  - Avatar (40x40px) or anonymous icon
  - Name or "Anonymous Reviewer"
  - Reviewer type badge (Company/Vendor)
  - Review date (relative and absolute)
- **Rating Display**:
  - Overall star rating (20px stars)
  - Individual category ratings (collapsible section)

#### Review Content
- **Main Review Text**: 
  - Expandable content (show first 200 characters)
  - Proper text formatting preservation
  - Language direction support (RTL/LTR)
- **Project Context**:
  - Project type badge
  - Duration and value indicators (if provided)
- **Recommendation Status**:
  - Visual indicator (thumbs up/down with color)

#### Review Actions
- **Action Buttons**:
  - "Helpful" vote button with count
  - "Reply" button (for review subject only)
  - "Report" button (flag icon)
  - "Share" button (social sharing)
- **Layout**: Horizontal button bar, responsive stack on mobile

#### Response Section
- **Response Display** (if exists):
  - Response author (profile owner)
  - Response date
  - Response content (styled differently from review)
- **Response Form** (for profile owner):
  - Text area for professional response
  - Character limit (500 characters)
  - Submit/cancel buttons

### Review List Management

#### Filter Controls
- **Rating Filter**:
  - Field Type: Star rating selector
  - Options: 5 stars, 4 stars, 3 stars, 2 stars, 1 star, All
  - Visual: Clickable star groups with counts
- **Date Filter**:
  - Field Type: Dropdown
  - Options: Last month, Last 3 months, Last year, All time
- **Project Type Filter**:
  - Field Type: Multi-select dropdown
  - Options: All project categories
- **Recommendation Filter**:
  - Field Type: Toggle buttons
  - Options: Recommended, Not recommended, All

#### Sort Options
- **Sort Dropdown**:
  - Most Recent / الأحدث
  - Highest Rating / أعلى تقييم
  - Lowest Rating / أقل تقييم
  - Most Helpful / الأكثر فائدة
  - Oldest First / الأقدم أولاً

#### Display Options
- **View Toggle**: List view / Card view
- **Items per Page**: 5, 10, 20 reviews per page
- **Pagination**: Standard pagination with page numbers

### Mobile Responsive Design

#### Mobile Rating Submission
- **Touch Optimization**: 
  - Larger star icons (48px minimum)
  - Increased spacing between interactive elements
  - Thumb-friendly button sizes (minimum 44px)
- **Form Layout**:
  - Single column layout
  - Collapsible sections for categories
  - Sticky submit button at bottom
- **Input Adaptations**:
  - Native keyboard for text inputs
  - Optimized file upload for mobile
  - Touch-friendly dropdowns

#### Mobile Rating Display
- **Compact Cards**: 
  - Condensed review information
  - Expandable sections for full content
  - Swipe gestures for navigation
- **Touch Actions**:
  - Tap to expand reviews
  - Swipe for quick actions (helpful vote)
  - Long press for context menu

### Accessibility Features

#### Screen Reader Support
- **ARIA Labels**: All rating elements properly labeled
- **Semantic HTML**: Proper heading structure and landmarks
- **Alt Text**: Descriptive text for all icons and images
- **Focus Management**: Logical tab order through interface

#### Keyboard Navigation
- **Star Rating**: Arrow key navigation between stars
- **Review Navigation**: Tab through reviews logically
- **Filter Controls**: Keyboard-accessible dropdowns and buttons
- **Shortcuts**: 
  - 'R' for new review
  - 'F' for filter
  - 'S' for sort

#### Visual Accessibility
- **High Contrast**: Support for high contrast mode
- **Color Independence**: Information conveyed beyond color
- **Text Scaling**: Responsive to browser text size
- **Focus Indicators**: Clear visual focus states

### Loading and Error States

#### Loading States
- **Initial Load**: Skeleton placeholders for review cards
- **Pagination**: Loading spinner during page changes
- **Filter Changes**: Smooth transitions with loading indicators
- **Submit Review**: Progress indication during submission

#### Error Handling
- **Network Errors**: Retry mechanisms with user feedback
- **Validation Errors**: Inline error messages with clear guidance
- **Permission Errors**: Appropriate messaging for unauthorized actions
- **Empty States**: Helpful messages when no reviews exist

#### Success States
- **Review Submitted**: Confirmation message with next steps
- **Review Updated**: Success notification
- **Helpful Vote**: Visual feedback for vote registration
- **Report Submitted**: Confirmation of report receipt