# Acceptance Criteria: Document Verification Workflow

## Scenario 1: Automated Document Verification Success
**Given** a user has uploaded required documents (CR, VAT certificate)  
**When** the system runs automated verification checks  
**And** all documents pass API validation (MOC, ZATCA)  
**Then** user status is automatically updated to "Auto-Verified"  
**And** user receives email notification of successful verification  
**And** user can immediately access platform features

## Scenario 2: Manual Review Required
**Given** automated verification fails or is inconclusive  
**When** the system flags the account for manual review  
**Then** admin receives notification in verification queue  
**And** user receives email "Verification in progress - 3-5 business days"  
**And** user status shows "Under Review"

## Scenario 3: Document Rejection
**Given** admin reviews documents and finds them invalid/expired  
**When** admin rejects the verification  
**And** provides specific rejection reasons  
**Then** user status updates to "Verification Failed"  
**And** user receives email with rejection details and resubmission instructions  
**And** user can upload corrected documents

## Scenario 4: Verification Approval
**Given** admin manually reviews and approves documents  
**When** admin clicks "Approve Verification"  
**Then** user status updates to "Manually Verified"  
**And** verification tier is assigned based on document quality  
**And** user receives welcome email with next steps

## Scenario 5: Document Re-submission
**Given** user's verification was rejected  
**When** user uploads new/corrected documents  
**Then** verification workflow restarts from automated checks  
**And** previous rejection reasons are cleared  
**And** admin sees resubmission flag in review queue

## Scenario 6: Verification Timeout
**Given** user hasn't uploaded required documents within 7 days  
**When** the deadline expires  
**Then** account is automatically suspended  
**And** user receives final warning email  
**And** account deletion is scheduled for +7 days