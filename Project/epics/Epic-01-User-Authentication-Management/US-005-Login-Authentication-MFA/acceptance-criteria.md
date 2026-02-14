# Acceptance Criteria: Login Authentication with MFA

## Scenario 1: Successful Standard Login
**Given** I am a registered user with verified email and phone
**When** I enter correct email and password
**And** click "Login"
**Then** I am prompted for MFA verification
**And** I can choose between SMS OTP or Email OTP
**And** I remain on the MFA page until verification is complete

## Scenario 2: SMS OTP Verification Success
**Given** I have chosen SMS OTP for MFA
**When** I enter the correct 6-digit code within 5 minutes
**And** click "Verify"
**Then** I am logged into my dashboard
**And** I see a "Login successful" message
**And** my session is valid for 24 hours

## Scenario 3: Email OTP Verification Success
**Given** I have chosen Email OTP for MFA
**When** I enter the correct 6-digit code within 10 minutes
**And** click "Verify"
**Then** I am logged into my dashboard
**And** I receive a login notification email
**And** my session is established with proper security tokens

## Scenario 4: Failed Login Attempts
**Given** I enter incorrect email or password
**When** I attempt to login for the 3rd time with wrong credentials
**Then** I see "Invalid credentials" error message
**And** after 5 failed attempts, my account is locked for 15 minutes
**And** I receive an email about the account lockout

## Scenario 5: OTP Expiration and Resend
**Given** I am on the MFA verification page
**When** 5 minutes pass without entering the SMS OTP
**Then** the OTP expires and I see "Code expired" message
**And** I can click "Resend OTP" to get a new code
**And** I can resend up to 3 times within 30 minutes

## Scenario 6: Suspicious Login Detection
**Given** I am logging in from a new device or location
**When** the system detects suspicious activity
**Then** I am required to complete additional verification
**And** I receive an email alert about the new login attempt
**And** I can report unauthorized access if needed

## Scenario 7: Session Management
**Given** I am logged in with an active session
**When** 24 hours of inactivity pass
**Then** my session automatically expires
**And** I am redirected to the login page
**And** I see a "Session expired" message

## Scenario 8: Password Reset Flow
**Given** I click "Forgot Password" on the login page
**When** I enter my email address
**Then** I receive a password reset email within 2 minutes
**And** the reset link expires after 1 hour
**And** I can set a new password following security requirements