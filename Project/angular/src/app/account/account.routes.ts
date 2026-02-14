import { Routes } from '@angular/router';
import { RegisterCompanyComponent } from './register-company/register-company.component';
import { EmailVerificationPendingComponent } from './email-verification-pending/email-verification-pending.component';
import { VerifyEmailComponent } from './verify-email/verify-email.component';

export const accountRoutes: Routes = [
  {
    path: 'register-company',
    component: RegisterCompanyComponent,
  },
  {
    path: 'verification-pending',
    component: EmailVerificationPendingComponent,
  },
  {
    path: 'verify-email',
    component: VerifyEmailComponent,
  },
];
