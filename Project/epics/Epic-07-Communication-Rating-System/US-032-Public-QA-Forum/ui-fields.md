# UI Fields - US-032: Public QA Forum

## Question Submission Interface

### Question Form Fields

#### Question Title
- **Field Type**: Text input
- **Label**: "Question Title" (English) / "عنوان السؤال" (Arabic)
- **Validation**:
  - Required: Yes
  - Min Length: 10 characters
  - Max Length: 200 characters
  - Pattern: Alphanumeric with basic punctuation
- **Features**:
  - Character counter
  - Auto-save draft every 30 seconds
  - Similar question suggestions while typing
- **Error Messages**:
  - Empty: "Question title is required" / "عنوان السؤال مطلوب"
  - Too short: "Title must be at least 10 characters" / "العنوان يجب أن يكون 10 أحرف على الأقل"
  - Too long: "Title cannot exceed 200 characters" / "العنوان لا يمكن أن يتجاوز 200 حرف"

#### Question Content
- **Field Type**: Rich text editor
- **Label**: "Question Details" (English) / "تفاصيل السؤال" (Arabic)
- **Validation**:
  - Required: Yes
  - Min Length: 20 characters
  - Max Length: 5000 characters
  - HTML sanitization enabled
- **Features**:
  - Markdown support
  - Code block formatting
  - Bullet points and numbered lists
  - Link insertion with preview
  - Image embedding (optional)
- **Error Messages**:
  - Empty: "Question content is required" / "محتوى السؤال مطلوب"
  - Too short: "Please provide more details (min 20 characters)" / "يرجى تقديم تفاصيل أكثر (20 حرف كحد أدنى)"

#### Question Category
- **Field Type**: Dropdown select
- **Label**: "Category" (English) / "الفئة" (Arabic)
- **Options**:
  - Technical Specifications / المواصفات التقنية
  - Commercial Terms / الشروط التجارية
  - Legal Requirements / المتطلبات القانونية
  - Submission Process / عملية التقديم
  - Documentation / الوثائق
  - Timeline / الجدول الزمني
  - Evaluation Criteria / معايير التقييم
  - General Inquiry / استفسار عام
- **Validation**: Required
- **Features**: Category description tooltip

#### Priority Level
- **Field Type**: Radio buttons
- **Label**: "Priority" (English) / "الأولوية" (Arabic)
- **Options**:
  - Normal (default) / عادي
  - High / عالي
  - Urgent / عاجل
- **Validation**: Required, defaults to Normal
- **Features**: Priority level explanation tooltip

#### Attachments
- **Field Type**: File upload (drag & drop)
- **Label**: "Supporting Documents" (English) / "الوثائق المساعدة" (Arabic)
- **Validation**:
  - Max files: 3 per question
  - Max size: 5MB per file
  - Allowed types: PDF, DOC, DOCX, XLS, XLSX, JPG, PNG
- **Features**:
  - Upload progress indicator
  - File preview thumbnails
  - Remove attachment option
- **Error Messages**:
  - Invalid type: "File type not supported" / "نوع الملف غير مدعوم"
  - Too large: "File exceeds 5MB limit" / "الملف يتجاوز حد 5 ميجابايت"

#### Privacy Settings
- **Field Type**: Checkbox
- **Label**: "Post anonymously" (English) / "نشر بدون كشف الهوية" (Arabic)
- **Description**: "Your name will be hidden from public view, but visible to administrators"
- **Default**: Unchecked

#### Notification Preferences
- **Field Type**: Checkboxes
- **Label**: "Notify me when" (English) / "أعلمني عندما" (Arabic)
- **Options**:
  - Someone answers my question / يجيب أحد على سؤالي
  - My answer is selected as best / يتم اختيار إجابتي كأفضل إجابة
  - Someone votes on my content / يصوت أحد على محتواي
- **Default**: All checked

## Question Display Interface

### Question Card Layout

#### Question Header
- **Author Information**: 
  - Avatar (32x32px)
  - Display name or "Anonymous User"
  - User role badge (Company/Vendor)
  - Reputation score
- **Timestamp**: Relative time (e.g., "2 hours ago")
- **Question ID**: Unique reference number

#### Question Content
- **Title**: H3 heading, truncated to 2 lines on mobile
- **Category Badge**: Colored label showing question category
- **Priority Indicator**: Icon for high/urgent priority questions
- **Content Preview**: First 150 characters with "Read more" link
- **Attachment Indicator**: Icon showing number of attachments

#### Engagement Metrics
- **Vote Count**: Number with up/down arrow buttons
- **Answer Count**: Number of responses
- **View Count**: Number of times viewed
- **Last Activity**: Most recent answer/comment timestamp

#### Action Buttons
- **Answer Button**: Primary CTA for providing responses
- **Follow Button**: Subscribe to question updates
- **Share Button**: Social sharing options
- **Report Button**: Flag inappropriate content

## Answer Submission Interface

### Answer Form Fields

#### Answer Content
- **Field Type**: Rich text editor
- **Label**: "Your Answer" (English) / "إجابتك" (Arabic)
- **Validation**:
  - Required: Yes
  - Min Length: 50 characters
  - Max Length: 10000 characters
- **Features**:
  - Code highlighting for technical responses
  - Table insertion for structured data
  - Mathematical formula support
  - Reference linking

#### Supporting Materials
- **Field Type**: File upload
- **Label**: "Supporting Documents" (English) / "المواد المساعدة" (Arabic)
- **Validation**:
  - Max files: 5 per answer
  - Max size: 10MB per file
  - Same file type restrictions as questions

#### Answer Type Classification
- **Field Type**: Radio buttons
- **Label**: "Answer Type" (English) / "نوع الإجابة" (Arabic)
- **Options**:
  - Direct Solution / حل مباشر
  - Partial Solution / حل جزئي
  - Alternative Approach / نهج بديل
  - Clarification Request / طلب توضيح
- **Default**: Direct Solution

#### Confidence Level
- **Field Type**: Range slider (1-5)
- **Label**: "Confidence in Answer" (English) / "الثقة في الإجابة" (Arabic)
- **Display**: Visual scale from "Low" to "High"
- **Default**: 3 (Medium)

## Forum Navigation Interface

### Sidebar Filters

#### Category Filter
- **Field Type**: Multi-select checkboxes
- **Categories**: Same as question submission categories
- **Features**: 
  - Question count per category
  - Select all/none options
  - Collapsible sections

#### Status Filter
- **Field Type**: Radio buttons
- **Options**:
  - All Questions / جميع الأسئلة
  - Open (no answers) / مفتوح (لا توجد إجابات)
  - Answered / مجاب عليه
  - Resolved (best answer selected) / محلول
  - Closed / مغلق

#### Time Filter
- **Field Type**: Dropdown
- **Options**:
  - Last 24 hours / آخر 24 ساعة
  - Last week / الأسبوع الماضي
  - Last month / الشهر الماضي
  - All time / جميع الأوقات

#### Sort Options
- **Field Type**: Dropdown
- **Options**:
  - Most recent / الأحدث
  - Most votes / الأكثر تصويتاً
  - Most answers / الأكثر إجابات
  - Unanswered first / غير المجاب عليها أولاً

### Search Interface

#### Search Bar
- **Field Type**: Text input with search icon
- **Placeholder**: "Search questions and answers..." / "البحث في الأسئلة والإجابات..."
- **Features**:
  - Auto-complete suggestions
  - Search history (last 5 searches)
  - Advanced search modal
- **Search Scope**: Title, content, answers, tags

#### Advanced Search Modal
- **Keyword Field**: Multiple keywords with AND/OR logic
- **Author Field**: Search by specific users
- **Date Range**: From/to date pickers
- **Score Range**: Minimum vote threshold
- **Has Best Answer**: Checkbox filter

### Question List Display

#### List View Options
- **Layout Toggle**: Card view / List view / Compact view
- **Items per Page**: 10, 25, 50 options
- **Pagination**: Previous/Next with page numbers

#### Question Item Display (List View)
- **Left Column** (Avatar + metrics):
  - User avatar (24x24px)
  - Vote score
  - Answer count
  - View count
- **Center Column** (Content):
  - Question title (linked)
  - Content preview (100 chars)
  - Tags/categories
- **Right Column** (Meta):
  - Timestamp
  - Last activity
  - Priority indicator

#### Question Item Display (Card View)
- **Card Header**: Author info + timestamp
- **Card Body**: Title + content preview
- **Card Footer**: Engagement metrics + actions
- **Card Actions**: Answer, Vote, Follow, Share

## Answer Display Interface

### Answer Layout

#### Answer Header
- **Author Section**:
  - Avatar (40x40px)
  - Name with role badge
  - Reputation score
  - Best answer indicator (if selected)
- **Meta Information**:
  - Answer timestamp
  - Last edited timestamp (if applicable)
  - Answer type classification
  - Confidence level indicator

#### Answer Content
- **Content Body**: Rendered rich text with proper formatting
- **Attachments Section**: File cards with download buttons
- **Code Blocks**: Syntax highlighted for technical content
- **Tables**: Responsive table display

#### Answer Actions
- **Vote Buttons**: Up/down arrows with count
- **Comment Button**: Add clarifications or follow-ups
- **Share Button**: Share specific answer
- **Edit Button**: For answer author only
- **Report Button**: Flag inappropriate content

#### Best Answer Indicator
- **Visual Highlight**: Green border and checkmark icon
- **Badge**: "Best Answer" / "أفضل إجابة"
- **Author Benefit**: Reputation bonus display

## Mobile Responsive Design

### Breakpoint Adaptations
- **Mobile (< 768px)**:
  - Single column layout
  - Collapsible sidebar filters
  - Simplified question cards
  - Touch-optimized buttons
- **Tablet (768px - 1024px)**:
  - Two column layout
  - Sidebar as overlay
  - Medium-sized cards
- **Desktop (> 1024px)**:
  - Three column layout
  - Fixed sidebar
  - Full feature set

### Mobile-Specific Features
- **Pull to Refresh**: Update question list
- **Infinite Scroll**: Load more questions automatically
- **Swipe Actions**: Quick vote on questions/answers
- **Floating Action Button**: Quick question submission
- **Bottom Sheet**: Answer composition interface

### Touch Interactions
- **Tap to Expand**: Question preview to full view
- **Long Press**: Quick actions menu
- **Pinch to Zoom**: Image attachments
- **Swipe Navigation**: Between questions in thread view

## Accessibility Features

### Screen Reader Support
- **ARIA Labels**: All interactive elements properly labeled
- **Heading Structure**: Logical h1-h6 hierarchy
- **Alt Text**: Descriptive text for all images and icons
- **Focus Management**: Keyboard navigation support

### Keyboard Shortcuts
- **'N'**: New question
- **'/'**: Focus search bar
- **'J/K'**: Navigate up/down questions
- **'Enter'**: Open question details
- **'R'**: Reply to question
- **'V'**: Vote on current item

### Visual Accessibility
- **High Contrast Mode**: Enhanced color scheme
- **Text Scaling**: Responsive to browser zoom
- **Color Blind Support**: Information not color-dependent only
- **Focus Indicators**: Clear visual focus states