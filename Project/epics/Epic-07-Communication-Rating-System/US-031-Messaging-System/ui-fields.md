# UI Fields - US-031: Messaging System

## Message Composer Interface

### Message Form Fields

#### Subject Field
- **Field Type**: Text input
- **Label**: "Subject" (English) / "الموضوع" (Arabic)
- **Validation**: 
  - Required: Yes
  - Min Length: 3 characters
  - Max Length: 200 characters
  - Pattern: No special characters except basic punctuation
- **Error Messages**: 
  - Empty: "Subject is required" / "الموضوع مطلوب"
  - Too Long: "Subject must be 200 characters or less" / "يجب أن يكون الموضوع 200 حرف أو أقل"

#### Message Body
- **Field Type**: Rich text editor
- **Label**: "Message" (English) / "الرسالة" (Arabic)
- **Validation**:
  - Required: Yes
  - Min Length: 10 characters
  - Max Length: 5000 characters
  - HTML sanitization: Strip unsafe tags, allow basic formatting
- **Features**:
  - Text formatting (bold, italic, bullet points)
  - Emoji support
  - Arabic text direction support (RTL)
- **Error Messages**:
  - Empty: "Message content is required" / "محتوى الرسالة مطلوب"
  - Too Long: "Message exceeds 5000 characters" / "الرسالة تتجاوز 5000 حرف"

#### Recipient Field
- **Field Type**: Auto-complete dropdown
- **Label**: "To" (English) / "إلى" (Arabic)
- **Validation**:
  - Required: Yes
  - Must be verified platform user
  - Company can only message applied vendors
- **Features**:
  - Search by company/vendor name
  - Display verification status
  - Show user avatar and role

#### File Attachments
- **Field Type**: File upload (drag & drop + browse)
- **Label**: "Attachments" (English) / "المرفقات" (Arabic)
- **Validation**:
  - Max files: 5 per message
  - Max file size: 10MB per file
  - Allowed types: PDF, DOC, DOCX, XLS, XLSX, JPG, PNG, ZIP
  - Virus scanning: Required
- **Features**:
  - Progress indicator during upload
  - File preview thumbnails
  - Remove attachment option
- **Error Messages**:
  - Invalid type: "File type not supported" / "نوع الملف غير مدعوم"
  - Too large: "File exceeds 10MB limit" / "الملف يتجاوز حد 10 ميجابايت"

#### Priority Level
- **Field Type**: Radio buttons
- **Label**: "Priority" (English) / "الأولوية" (Arabic)
- **Options**:
  - Normal (default)
  - High
  - Urgent
- **Validation**: Required, defaults to Normal

#### Event Context
- **Field Type**: Read-only display
- **Label**: "Related Event" (English) / "الحدث ذات الصلة" (Arabic)
- **Content**: Event title and reference number (if message is event-related)

## Message List Interface

### Message List Item Fields

#### Sender Information
- **Display**: Avatar + Name + Role badge
- **Format**: "Company Name" or "Vendor Name (Individual/Company)"
- **Additional**: Verification status indicator

#### Subject Preview
- **Length**: Truncated to 60 characters
- **Format**: Bold if unread, normal if read

#### Message Preview
- **Length**: First 100 characters of message body
- **Format**: Strip HTML formatting, plain text only

#### Timestamp
- **Format**: 
  - Today: "HH:MM" (24-hour format)
  - This week: "Day HH:MM"
  - Older: "DD/MM/YYYY"
- **Localization**: Support both English and Arabic date formats

#### Status Indicators
- **Read Status**: Dot indicator (blue for unread, gray for read)
- **Attachment Icon**: Paper clip icon if attachments present
- **Priority Icon**: Priority level indicator (high/urgent only)

#### Action Buttons
- **Reply Button**: Quick reply without opening thread
- **Archive Button**: Move to archive folder
- **Delete Button**: Move to trash (with confirmation)

## Message Thread Interface

### Thread Header
- **Participant List**: All users in conversation
- **Event Context**: Related event information (if applicable)
- **Thread Actions**: Archive, Delete, Mark Unread

### Message Bubble Display

#### Sent Messages (Right-aligned)
- **Background**: Primary brand color (#1976d2)
- **Text Color**: White
- **Timestamp**: Below message, right-aligned
- **Status**: Read receipt indicators

#### Received Messages (Left-aligned)
- **Background**: Light gray (#f5f5f5)
- **Text Color**: Dark gray (#333)
- **Sender Name**: Above message
- **Timestamp**: Below message, left-aligned

#### Message Content
- **Text**: Rendered with proper RTL/LTR support
- **Attachments**: File cards with download buttons
- **Formatting**: Preserve basic HTML formatting

### Reply Interface
- **Quick Reply**: Expandable text area at bottom
- **Full Composer**: Button to open detailed compose view
- **File Upload**: Drag & drop zone in reply area

## Navigation and Filters

### Sidebar Navigation
- **Inbox**: Default view, all received messages
- **Sent**: All sent messages
- **Archive**: Archived conversations
- **Trash**: Deleted messages (30-day retention)

### Filter Controls
- **Read Status**: All, Read, Unread radio buttons
- **Priority**: All, Normal, High, Urgent checkboxes
- **Date Range**: Date picker for from/to dates
- **Participant Type**: Companies, Vendors, All

### Search Interface
- **Search Bar**: Full-text search across all message content
- **Search Scope**: Subject, Message Body, Sender Name
- **Search Results**: Highlighted matching terms
- **Advanced Search**: Filters by date, sender, attachments

## Mobile Responsive Design

### Breakpoints
- **Mobile**: < 768px - Stacked layout, full-width messages
- **Tablet**: 768px - 1024px - Two-column layout
- **Desktop**: > 1024px - Three-column layout with sidebar

### Touch Interactions
- **Swipe Actions**: Left swipe to reply, right swipe to archive
- **Pull to Refresh**: Update message list
- **Long Press**: Select multiple messages for bulk actions

### Mobile-Specific Features
- **Floating Action Button**: New message composer
- **Bottom Navigation**: Quick access to Inbox, Sent, Archive
- **Typing Indicators**: Show when other user is composing

## Accessibility Features

### Screen Reader Support
- **ARIA Labels**: All interactive elements properly labeled
- **Semantic HTML**: Proper heading hierarchy and structure
- **Alt Text**: All images and icons have descriptive alt text

### Keyboard Navigation
- **Tab Order**: Logical tab sequence through interface
- **Shortcuts**: 
  - 'C' for compose new message
  - 'R' for reply
  - 'A' for archive
  - '/' for search

### Visual Accessibility
- **High Contrast**: Support for high contrast mode
- **Text Scaling**: Responsive to browser text size settings
- **Color Independence**: Information not conveyed by color alone