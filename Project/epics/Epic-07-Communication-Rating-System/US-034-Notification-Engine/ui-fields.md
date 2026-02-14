# UI Fields - US-034: Notification Engine

## Notification Preferences Interface

### Notification Categories Section

#### Message Notifications
- **Field Type**: Checkbox group with channel options
- **Label**: "Messages & Communication" (English) / "الرسائل والتواصل" (Arabic)
- **Channels Available**:
  - In-app notifications ✓ (default enabled)
  - Email notifications ✓ (default enabled)
  - Push notifications ✓ (default enabled)
  - SMS notifications ✗ (default disabled)
- **Sub-options**:
  - New message received
  - Message thread updates
  - Direct mentions
  - File attachments received

#### Event & Tender Notifications
- **Field Type**: Checkbox group with channel options
- **Label**: "Events & Tenders" (English) / "الأحداث والمناقصات" (Arabic)
- **Channels Available**:
  - In-app notifications ✓
  - Email notifications ✓
  - Push notifications ✓
  - SMS notifications (critical only) ✓
- **Sub-options**:
  - New events matching criteria
  - Event application deadlines
  - Event updates and amendments
  - Application status changes
  - Contract award notifications

#### Rating & Review Notifications
- **Field Type**: Checkbox group with channel options
- **Label**: "Ratings & Reviews" (English) / "التقييمات والمراجعات" (Arabic)
- **Channels Available**:
  - In-app notifications ✓
  - Email notifications ✓
  - Push notifications ✓
  - SMS notifications ✗
- **Sub-options**:
  - New reviews received
  - Review responses
  - Review helpful votes
  - Rating summary updates

#### Payment & Financial Notifications
- **Field Type**: Checkbox group with channel options
- **Label**: "Payments & Finance" (English) / "المدفوعات والمالية" (Arabic)
- **Channels Available**:
  - In-app notifications ✓ (required, cannot disable)
  - Email notifications ✓ (required)
  - Push notifications ✓
  - SMS notifications ✓
- **Sub-options**:
  - Payment received/sent
  - Invoice generated
  - Payment deadlines
  - Subscription renewals
  - Wallet updates

#### System & Account Notifications
- **Field Type**: Checkbox group with channel options
- **Label**: "System & Account" (English) / "النظام والحساب" (Arabic)
- **Channels Available**:
  - In-app notifications ✓ (required)
  - Email notifications ✓ (required)
  - Push notifications ✓
  - SMS notifications (security only) ✓
- **Sub-options**:
  - Account verification updates
  - Security alerts
  - System maintenance notices
  - Policy updates
  - Platform announcements

### Email Preferences Section

#### Email Delivery Frequency
- **Field Type**: Radio button group
- **Label**: "Email Frequency" (English) / "تكرار الإيميل" (Arabic)
- **Options**:
  - Immediate (as events occur) / فوري
  - Hourly digest / ملخص كل ساعة
  - Daily digest / ملخص يومي
  - Weekly digest / ملخص أسبوعي
- **Default**: Daily digest
- **Note**: Critical notifications always sent immediately

#### Digest Delivery Time
- **Field Type**: Time picker (24-hour format)
- **Label**: "Preferred Delivery Time" (English) / "وقت التسليم المفضل" (Arabic)
- **Validation**: Saudi Arabia timezone (AST)
- **Default**: 09:00 AST
- **Note**: Applies to digest emails only

#### Email Language
- **Field Type**: Radio button group
- **Label**: "Email Language" (English) / "لغة الإيميل" (Arabic)
- **Options**:
  - Arabic / العربية
  - English / الإنجليزية
  - User's profile language / لغة ملف المستخدم
- **Default**: User's profile language

### SMS Preferences Section

#### Mobile Number Verification
- **Field Type**: Phone number input with country code
- **Label**: "Mobile Number" (English) / "رقم الجوال" (Arabic)
- **Features**:
  - Country code dropdown (default: +966 Saudi Arabia)
  - Phone number formatting
  - Verification status indicator
- **Validation**:
  - Required for SMS notifications
  - Saudi mobile number format validation
  - OTP verification required

#### SMS Language
- **Field Type**: Radio button group
- **Label**: "SMS Language" (English) / "لغة الرسائل النصية" (Arabic)
- **Options**:
  - Arabic / العربية
  - English / الإنجليزية
- **Default**: Arabic

#### SMS Quiet Hours
- **Field Type**: Time range picker
- **Label**: "Do Not Disturb Hours" (English) / "ساعات عدم الإزعاج" (Arabic)
- **Features**:
  - From time picker
  - To time picker
  - Timezone display (AST)
- **Default**: 22:00 - 07:00 AST
- **Note**: Emergency notifications may override

### Push Notification Preferences

#### Device Management
- **Field Type**: Device list with toggle switches
- **Label**: "Registered Devices" (English) / "الأجهزة المسجلة" (Arabic)
- **Display**:
  - Device name/type
  - Last active timestamp
  - Enable/disable toggle per device
  - Remove device button
- **Features**: Automatic device detection and registration

#### Notification Sounds
- **Field Type**: Dropdown selection
- **Label**: "Notification Sound" (English) / "صوت الإشعار" (Arabic)
- **Options**:
  - Default system sound
  - Platform custom sound 1
  - Platform custom sound 2
  - Silent
- **Default**: Default system sound

## Notification Display Components

### In-App Notification Bell

#### Notification Bell Icon
- **Component**: Header notification bell with badge
- **Badge Display**:
  - Unread count (up to 99, then "99+")
  - Red dot for urgent notifications
  - Color coding: Blue (info), Green (success), Red (urgent), Orange (warning)
- **Interaction**: Click to open notification dropdown

#### Notification Dropdown
- **Max Height**: 400px with scroll
- **Item Limit**: Show last 10 notifications, link to view all
- **Item Structure**:
  - Icon based on notification type
  - Title and brief description
  - Timestamp (relative, e.g., "2 minutes ago")
  - Read/unread indicator
  - Quick actions (mark as read, dismiss)

### Notification Toast/Banner

#### Toast Notification Layout
- **Position**: Top-right corner of screen
- **Auto-dismiss**: 5 seconds (user can extend by hovering)
- **Elements**:
  - Type icon (info, success, warning, error)
  - Title text (max 50 characters)
  - Description text (max 150 characters)
  - Close button
  - Action button (optional)
- **Styling**: Material Design with platform branding

#### Banner Notification Layout
- **Position**: Top of page below header
- **Persistence**: Until user dismisses or navigates
- **Use Case**: System-wide announcements, maintenance notices
- **Elements**:
  - Alert icon
  - Message text with HTML formatting support
  - Call-to-action button
  - Dismiss button

### Notification Center Interface

#### Notification List View
- **Header Section**:
  - "Notifications" title
  - Mark all as read button
  - Filter dropdown (All, Unread, Today, This Week)
- **List Item Structure**:
  - Notification icon (type-based)
  - Avatar (sender/source) - 32x32px
  - Content area with title, description, timestamp
  - Action buttons (mark read, delete)
  - Expand button for long content

#### Notification Detail View
- **Full Content Display**: Complete notification text and context
- **Metadata Section**: Timestamp, source, notification type
- **Related Actions**: Navigation buttons to relevant sections
- **Response Options**: Reply buttons where applicable

### Mobile Responsive Design

#### Mobile Notification List
- **Layout**: Single column, card-based design
- **Touch Interactions**:
  - Swipe right: Mark as read
  - Swipe left: Delete
  - Long press: Multi-select mode
- **Infinite Scroll**: Load more notifications as user scrolls
- **Pull to Refresh**: Update notification list

#### Mobile Toast Notifications
- **Position**: Top of screen, full width
- **Size**: Optimized for mobile screens
- **Touch Target**: Minimum 44px for action buttons
- **Auto-dismiss**: 3 seconds on mobile (shorter attention span)

### Email Template Preview

#### Email Template Customization
- **Field Type**: WYSIWYG editor preview
- **Features**:
  - Live preview of email templates
  - Template selection (Basic, Detailed, Minimal)
  - Color scheme options matching brand
  - Logo upload and positioning
- **Languages**: Separate templates for Arabic (RTL) and English (LTR)

#### Email Content Fields
- **Header Section**: Company logo and branding
- **Greeting**: Personalized with user name and appropriate salutation
- **Content Body**: Structured content with clear sections
- **Action Buttons**: Prominent call-to-action buttons
- **Footer**: Unsubscribe link, contact information, platform links

### Accessibility Features

#### Screen Reader Support
- **ARIA Labels**: All notification elements properly labeled
- **Semantic HTML**: Proper heading structure and landmarks
- **Live Regions**: Announcements for new notifications
- **Focus Management**: Logical tab order through notification interface

#### High Contrast Mode
- **Color Scheme**: High contrast alternative for notification UI
- **Icon Clarity**: Enhanced icons for better visibility
- **Text Contrast**: Meeting WCAG AA standards
- **Border Definition**: Clear borders for interactive elements

#### Keyboard Navigation
- **Shortcuts**:
  - 'N': Open notification center
  - 'Enter': Activate focused notification
  - 'Delete': Remove focused notification
  - 'A': Mark all as read
- **Tab Navigation**: Logical flow through notification interface
- **Focus Indicators**: Clear visual focus states

### Notification Analytics Dashboard (Admin)

#### Delivery Metrics
- **Chart Types**: Line charts for delivery rates over time
- **Metrics Display**:
  - Total notifications sent
  - Delivery success rate by channel
  - Open rates for emails
  - Click-through rates
  - Unsubscribe rates

#### User Engagement
- **Engagement Heatmap**: Visual representation of notification interaction
- **Channel Performance**: Comparison of different notification channels
- **User Preferences**: Aggregate view of user notification preferences
- **A/B Testing Results**: Performance comparison of different templates/approaches

### Error States and Fallbacks

#### Delivery Failure Handling
- **Retry Mechanism**: Visual indicator for retry attempts
- **Alternative Channels**: Automatic fallback to available channels
- **User Notification**: Inform users of delivery issues
- **Admin Alerts**: System notifications for delivery failures

#### Offline Handling
- **Queue Management**: Offline notification queuing
- **Sync Indicators**: Show when notifications are syncing
- **Cached Content**: Display cached notifications when offline
- **Background Sync**: Update when connection restored

### Integration Status Indicators

#### External Service Status
- **Status Icons**: Visual indicators for service health
- **Services Monitored**:
  - Email service (SMTP)
  - SMS gateway
  - Push notification service
  - Webhook endpoints
- **Status Colors**: Green (operational), Yellow (degraded), Red (outage)

#### Real-time Connection Status
- **WebSocket Indicator**: Connection status for real-time notifications
- **Reconnection**: Automatic reconnection with user feedback
- **Fallback Mode**: Polling mode when WebSocket unavailable
- **Data Synchronization**: Ensure no notifications are missed during disconnections