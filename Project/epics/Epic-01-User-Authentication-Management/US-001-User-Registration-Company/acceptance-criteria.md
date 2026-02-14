# Acceptance Criteria: Company Registration

## Scenario 1: Successful Company Registration
**Given** I am on the company registration page  
**When** I fill in all required fields with valid information  
**And** I accept terms and conditions  
**Then** my account is created with "Pending Verification" status  
**And** I receive a verification email  
**And** I am redirected to document upload page

## Scenario 2: Email Verification Process
**Given** I have registered as a company  
**When** I click the verification link in the email within 24 hours  
**Then** my email is verified  
**And** my account status updates to "Email Verified"  
**And** I can proceed to document upload

## Scenario 3: Duplicate Email Prevention
**Given** I am registering with an email that already exists  
**When** I submit the registration form  
**Then** I see an error message "Email already exists"  
**And** I am prompted to login or reset password  
**And** registration form is not submitted

## Scenario 4: Invalid Commercial Registration
**Given** I enter an invalid or expired Commercial Registration number  
**When** I submit the form  
**Then** I see an error "Invalid Commercial Registration number"  
**And** the form is not submitted  
**And** the CR field is highlighted in red

## Scenario 5: Expired Email Verification
**Given** I have not verified my email within 24 hours  
**When** I try to login  
**Then** I am prompted to resend verification email  
**And** I cannot access the platform until verified

## Scenario 6: Company Type Selection
**Given** I am registering as a company  
**When** I select company type (Government, Semi-Government, Private)  
**Then** appropriate verification requirements are displayed  
**And** relevant document upload fields appear dynamically