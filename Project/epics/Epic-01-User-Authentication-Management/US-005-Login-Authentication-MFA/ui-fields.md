# UI Fields: Login Authentication with MFA

## Login Form Fields

### Primary Login Form
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| email | email | Yes | Valid email format | - | Main form, Order 1 | "Valid email required" |
| password | password | Yes | Min 8 characters | - | Main form, Order 2 | "Password required" |
| remember_me | checkbox | No | - | false | Main form, Order 3 | - |
| login_button | button | Action | - | - | Main form, Order 4 | - |
| forgot_password_link | link | Action | - | - | Below form | - |

### MFA Verification Form
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| mfa_method | radio | Yes | [SMS, Email] | SMS | Top section | "Select verification method" |
| otp_code | string | Yes | Exactly 6 digits | - | Center input | "6-digit code required" |
| verify_button | button | Action | - | - | Below input | - |
| resend_otp_button | button | Action | Disabled for 60 sec after send | - | Below input | "Please wait before resending" |
| back_to_login_link | link | Action | - | - | Bottom | - |

### Password Reset Form
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| reset_email | email | Yes | Valid email format | - | Main input | "Valid email required" |
| send_reset_button | button | Action | - | - | Below input | - |
| back_to_login_link | link | Action | - | - | Bottom | - |

### New Password Form (Reset)
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| new_password | password | Yes | Min 8 chars, complexity rules | - | Form field 1 | "Password does not meet requirements" |
| confirm_password | password | Yes | Must match new_password | - | Form field 2 | "Passwords do not match" |
| update_password_button | button | Action | - | - | Below form | - |

## Security Information Display

### Login Security Status
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| failed_attempts | number | Display | Read-only | 0 | Security section | - |
| account_lockout_time | datetime | Display | If locked | - | Security section | - |
| last_successful_login | datetime | Display | Read-only | - | Security section | - |
| login_ip_address | string | Display | Read-only | Current IP | Security section | - |
| device_info | string | Display | Read-only | Browser/OS info | Security section | - |

### MFA Method Selection
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| sms_phone_display | string | Display | Masked phone number | +966******1234 | Method option 1 | - |
| email_display | string | Display | Masked email | test****@domain.com | Method option 2 | - |
| preferred_method | enum | Yes | [SMS, Email] | SMS | Selection | "Choose verification method" |

## Session Information Display

### Active Session Details
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| session_expires_at | datetime | Display | Read-only | +24 hours | Header/Dashboard | - |
| extend_session_button | button | Action | If <1 hour remaining | - | Session warning | - |
| logout_button | button | Action | - | - | Header menu | - |

## Security Notifications

### Alert Messages
| Field Name | Type | Required | Validation | Default | UI Location | Error Messages |
|------------|------|----------|------------|---------|-------------|----------------|
| security_alert_type | enum | Display | [Success, Warning, Error] | - | Top banner | - |
| alert_message | string | Display | Dynamic content | - | Alert banner | - |
| alert_actions | array | Display | Available actions | - | Alert buttons | - |

## Dynamic Behavior Rules
- Login form shows progressive validation (real-time feedback)
- OTP input auto-focuses and auto-submits when 6 digits entered
- Resend OTP button shows countdown timer (60 seconds)
- Failed login attempts show progressive security warnings
- New device/location triggers additional verification steps
- Remember Me option extends session to 30 days
- Password strength indicator updates in real-time
- Account lockout shows clear unlock timing and contact information