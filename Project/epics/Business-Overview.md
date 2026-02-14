# Business Overview

This document provides a concise overview of the product's business epics and key user-story highlights. It is intended to give stakeholders and developers a quick reference to the major capabilities and acceptance checkpoints.

## Epics Summary

- **Epic 01 — User Authentication Management**: Company and vendor registration flows, document verification (automated + manual), user profile management, login and MFA, email verification and duplicate-account handling.
- **Epic 02 — Company Portal**: Company dashboard, event creation & management, vendor discovery, application review, contract award and financial reporting.
- **Epic 03 — Vendor Portal**: Vendor dashboard, event discovery and browsing, application submission and tracking, vendor profiles and performance metrics.
- **Epic 04 — Event Tender Management**: Event lifecycle, document management, dynamic pricing and categories, notification broadcasting and tender-specific workflows.
- **Epic 05 — Payment & Wallet System**: Wallet management, payment gateway integration, subscription plans, refunds/credits, commission and revenue tracking.
- **Epic 06 — Admin Control Platform**: Admin dashboards and analytics, verification approvals, platform configuration, financial controls and dispute resolution.
- **Epic 07 — Communication & Rating System**: Messaging, public Q&A forum, rating & review system, notification engine and reputation features.

## Key User-Story & Acceptance Highlights

- Registration flows (company/vendor): create accounts with `Pending Verification` status, send email verification (24-hour expiry), prevent duplicate emails, and require dynamic fields based on company type.
- Document verification: automated API checks (MOC, ZATCA) with fallback to manual review, clear statuses (`Auto-Verified`, `Under Review`, `Verification Failed`), resubmission and admin queue handling.
- MFA and security: support SMS and Email OTP, session management and account lockout after repeated failed attempts, OTP expiration/resend limits, suspicious login detection.
- Event lifecycle: create draft events, publish to vendors, notify vendors, manage deadlines and extensions, support cancellation and split-awards.
- Application management: rich application form with document uploads, draft saving, submission confirmation with reference IDs, scoring and shortlisting, bulk operations for large volumes.
- Vendor discovery & matching: keyword search, advanced filters, saved searches/alerts, vendor comparison and geographic proximity search.
- Payments & finance: automated fee calculation, subscription and billing UI, wallet balance and transaction histories, refund workflows, commission tracking.
- Admin workflows: verification approval UI, analytic dashboards, platform configuration toggles, audit logs and dispute resolution flows.

## Where to find the detailed acceptance criteria

All detailed acceptance criteria and user story artifacts are in the `Business/` folder under each epic and user story. Example paths:

- `Business/Epic-01-User-Authentication-Management/`
- `Business/Epic-02-Company-Portal/`
- `Business/Epic-03-Vendor-Portal/`

Open the relevant user story folder to view `acceptance-criteria.md`, `business-rules.md`, and `ui-fields.md` for implementation-level details.

## Next steps

- Review this overview with product stakeholders and confirm priorities.
- Convert prioritized acceptance criteria into implementation tasks or backlog items.
- Create UI flows and API contracts for the highest-priority user stories.

---
Generated from existing user-story acceptance criteria files in the repository.
