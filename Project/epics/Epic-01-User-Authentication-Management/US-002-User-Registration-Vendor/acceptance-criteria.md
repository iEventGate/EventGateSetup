# Acceptance Criteria: Vendor Registration

## Scenario 1: Successful Vendor Registration
**Given** I am on the vendor registration page  
**When** I fill in all required fields with valid information  
**And** I select at least one specialization area  
**And** I accept terms and conditions  
**Then** my vendor account is created with "Pending Verification" status  
**And** I receive a verification email  
**And** I am redirected to document upload page

## Scenario 2: Multiple Specialization Selection
**Given** I am registering as a vendor  
**When** I select multiple specialization areas (e.g., Catering + Event Management)  
**Then** all selected specializations are saved to my profile  
**And** I can receive notifications for events in any of my specialization areas  
**And** specialization-specific license requirements are shown

## Scenario 3: Invalid Business License
**Given** I select a specialization that requires specific licensing  
**When** I proceed without uploading the required license  
**Then** I see a warning "Required license missing for selected specialization"  
**And** I cannot complete registration until license is provided  
**And** specific license requirements are displayed

## Scenario 4: Vendor Profile Completion
**Given** I have completed basic registration  
**When** I access my dashboard for the first time  
**Then** I see a profile completion checklist  
**And** my profile shows completion percentage  
**And** I am guided to upload certifications and portfolio

## Scenario 5: Business Size Classification
**Given** I am registering as a vendor  
**When** I specify my business size (Small, Medium, Large Enterprise)  
**Then** appropriate verification requirements are displayed  
**And** relevant subscription plans are suggested  
**And** size-appropriate event recommendations will be provided

## Scenario 6: Existing Email Prevention
**Given** I try to register with an email already used by a company  
**When** I submit the registration form  
**Then** I see an error "Email already registered as Company account"  
**And** I am prompted to use a different email address  
**And** I am given option to contact support if this is an error