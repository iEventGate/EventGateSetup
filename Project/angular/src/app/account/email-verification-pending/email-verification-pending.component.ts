import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { CompanyAccountService } from '@proxy/companies';
import { ToasterService, ThemeSharedModule } from '@abp/ng.theme.shared';
import { CoreModule } from '@abp/ng.core';
import { finalize } from 'rxjs/operators';

@Component({
  selector: 'app-email-verification-pending',
  standalone: true,
  imports: [CommonModule, RouterModule, ThemeSharedModule, CoreModule],
  templateUrl: './email-verification-pending.component.html',
  styleUrls: ['./email-verification-pending.component.scss']
})
export class EmailVerificationPendingComponent implements OnInit {
  email: string;
  isResending = false;
  resendAttempts = 0;
  maxResendAttempts = 3;
  canResend = false;
  resendCooldown = 60; // seconds
  cooldownTimer: number;
  private timerInterval: any;

  expiryTime = new Date(Date.now() + 24 * 60 * 60 * 1000); // 24 hours from now

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private companyAccountService: CompanyAccountService,
    private toaster: ToasterService
  ) {}

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      this.email = params['email'];
      
      if (!this.email) {
        this.router.navigate(['/account/login']);
      }
    });

    // Enable resend after initial cooldown
    this.startCooldownTimer();
  }

  ngOnDestroy(): void {
    if (this.timerInterval) {
      clearInterval(this.timerInterval);
    }
  }

  startCooldownTimer(): void {
    this.canResend = false;
    this.cooldownTimer = this.resendCooldown;

    this.timerInterval = setInterval(() => {
      this.cooldownTimer--;
      
      if (this.cooldownTimer <= 0) {
        this.canResend = true;
        clearInterval(this.timerInterval);
      }
    }, 1000);
  }

  resendVerificationEmail(): void {
    if (!this.canResend || this.resendAttempts >= this.maxResendAttempts || this.isResending) {
      return;
    }

    this.isResending = true;

    this.companyAccountService.resendVerificationEmail({
      email: this.email
    })
    .pipe(finalize(() => this.isResending = false))
    .subscribe({
      next: () => {
        this.resendAttempts++;
        this.toaster.success('::Message:VerificationEmailSent', 'Success');
        
        if (this.resendAttempts < this.maxResendAttempts) {
          this.startCooldownTimer();
        } else {
          this.canResend = false;
          this.toaster.warn('Maximum resend attempts reached. Please contact support if you need further assistance.', 'Warning');
        }
      },
      error: (error) => {
        console.error('Resend error:', error);
        
        if (error.error?.error?.message) {
          this.toaster.error(error.error.error.message, 'Error');
        } else {
          this.toaster.error('Failed to resend verification email. Please try again later.', 'Error');
        }
      }
    });
  }

  get remainingAttempts(): number {
    return this.maxResendAttempts - this.resendAttempts;
  }

  get timeRemaining(): string {
    const now = new Date();
    const diff = this.expiryTime.getTime() - now.getTime();
    
    const hours = Math.floor(diff / (1000 * 60 * 60));
    const minutes = Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60));
    
    return `${hours}h ${minutes}m`;
  }
}
