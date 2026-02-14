# Acceptance Criteria: User Profile Management

## Scenario 1: Basic Profile Information Update
**Given** I am a verified user on my profile page
**When** I update non-critical information (phone, address, description)
**And** I click "Save Changes"
**Then** changes are saved immediately
**And** I see a success message "Profile updated successfully"
**And** changes are reflected across the platform instantly

## Scenario 2: Critical Information Change (Requires Verification)
**Given** I want to change critical information (company name, CR number)
**When** I update the field and submit
**Then** I see a warning "This change requires verification"
**And** my account status shows "Update Pending Verification"
**And** admin receives notification for review
**And** I can continue using the platform with previous information

## Scenario 3: Document Upload and Replacement
**Given** I need to update expired or incorrect documents
**When** I upload a new version of a document
**Then** the old document is marked as "superseded"
**And** verification workflow is triggered automatically
**And** I can track the verification status in real-time

## Scenario 4: Verification Tier Upgrade Request
**Given** I want to upgrade from Tier 1 to Tier 2 verification
**When** I select "Upgrade Verification" and upload additional documents
**Then** upgrade request is submitted to admin queue
**And** I receive email confirmation with expected timeline
**And** current tier privileges remain active during review

## Scenario 5: Profile Completion Tracking
**Given** I have an incomplete profile
**When** I access my dashboard
**Then** I see a progress bar showing completion percentage
**And** I see specific next steps to improve my profile
**And** completion benefits are clearly explained

## Scenario 6: Account Deactivation Request
**Given** I no longer want to use the platform
**When** I select "Deactivate Account"
**Then** I see a confirmation dialog with consequences
**And** I must confirm deactivation via email link
**And** my account is deactivated (not deleted) for 90 days
**And** I can reactivate within 90 days via login