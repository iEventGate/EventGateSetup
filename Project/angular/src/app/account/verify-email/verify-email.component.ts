import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { CompanyAccountService } from '@proxy/companies';
import { ToasterService } from '@abp/ng.theme.shared';
import { finalize } from 'rxjs/operators';

@Component({
  selector: 'app-verify-email',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './verify-email.component.html',
  styleUrls: ['./verify-email.component.scss']
})
export class VerifyEmailComponent implements OnInit {
  isVerifying = true;
  isSuccess = false;
  errorMessage: string;
  redirectCountdown = 5;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private companyAccountService: CompanyAccountService,
    private toaster: ToasterService
  ) {}

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      const userId = params['userId'];
      const token = params['token'];

      if (!userId || !token) {
        this.isVerifying = false;
        this.errorMessage = 'Invalid verification link. Please check your email for the correct link.';
        return;
      }

      this.verifyEmail(userId, token);
    });
  }

  verifyEmail(userId: string, token: string): void {
    this.companyAccountService.verifyEmail({
      userId: userId,
      token: decodeURIComponent(token)
    })
    .pipe(finalize(() => this.isVerifying = false))
    .subscribe({
      next: () => {
        this.isSuccess = true;
        this.toaster.success('::Message:EmailVerifiedSuccessfully', 'Success');
        this.startRedirectCountdown();
      },
      error: (error) => {
        console.error('Verification error:', error);
        
        if (error.error?.error?.code === 'EventGate:ExpiredVerificationToken') {
          this.errorMessage = 'This verification link has expired. Please request a new verification email.';
        } else if (error.error?.error?.message) {
          this.errorMessage = error.error.error.message;
        } else {
          this.errorMessage = 'Email verification failed. Please try again or contact support.';
        }
      }
    });
  }

  startRedirectCountdown(): void {
    const interval = setInterval(() => {
      this.redirectCountdown--;
      
      if (this.redirectCountdown <= 0) {
        clearInterval(interval);
        this.redirectToLogin();
      }
    }, 1000);
  }

  redirectToLogin(): void {
    this.router.navigate(['/account/login']);
  }
}
