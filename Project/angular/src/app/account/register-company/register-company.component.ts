import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { CompanyAccountService } from '@proxy/companies';
import { RegisterCompanyDto } from '@proxy/companies/dtos';
import { CompanyType } from '@proxy/enums';
import { ToasterService, ThemeSharedModule } from '@abp/ng.theme.shared';
import { CoreModule } from '@abp/ng.core';
import { finalize } from 'rxjs/operators';

@Component({
  selector: 'app-register-company',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ThemeSharedModule, CoreModule],
  templateUrl: './register-company.component.html',
  styleUrls: ['./register-company.component.scss']
})
export class RegisterCompanyComponent implements OnInit {
  form: FormGroup;
  isSubmitting = false;
  currentStep = 1;
  
  companyTypes = [
    { value: CompanyType.Government, label: 'Government', labelAr: 'حكومي' },
    { value: CompanyType.SemiGovernment, label: 'Semi-Government', labelAr: 'شبه حكومي' },
    { value: CompanyType.Private, label: 'Private', labelAr: 'خاص' }
  ];

  industries = [
    'Technology',
    'Construction',
    'Healthcare',
    'Education',
    'Finance',
    'Manufacturing',
    'Retail',
    'Transportation',
    'Energy',
    'Agriculture',
    'Hospitality',
    'Real Estate',
    'Other'
  ];

  cities = [
    'Riyadh',
    'Jeddah',
    'Mecca',
    'Medina',
    'Dammam',
    'Khobar',
    'Dhahran',
    'Taif',
    'Buraidah',
    'Tabuk',
    'Khamis Mushait',
    'Hail',
    'Najran',
    'Jizan',
    'Yanbu',
    'Al Kharj'
  ];

  constructor(
    private fb: FormBuilder,
    private companyAccountService: CompanyAccountService,
    private router: Router,
    private toaster: ToasterService
  ) {}

  ngOnInit(): void {
    this.buildForm();
  }

  buildForm(): void {
    this.form = this.fb.group({
      // Basic Information
      email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
      password: ['', [
        Validators.required,
        Validators.minLength(8),
        Validators.maxLength(128),
        this.passwordValidator
      ]],
      confirmPassword: ['', Validators.required],
      phone: ['+966', [Validators.required, this.saudiPhoneValidator]],

      // Company Details
      companyName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(200)]],
      commercialRegistrationNumber: ['', [Validators.required, Validators.pattern(/^\d{10}$/)]],
      vatNumber: ['', [Validators.required, Validators.pattern(/^\d{15}$/)]],
      companyType: [CompanyType.Private, Validators.required],
      industry: ['', [Validators.required, Validators.maxLength(100)]],
      address: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(500)]],
      city: ['', [Validators.required, Validators.maxLength(100)]],

      // Contact Information
      contactPersonName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
      contactPersonTitle: ['', [Validators.required, Validators.maxLength(100)]],
      contactPersonPhone: ['+966', [Validators.required, this.saudiPhoneValidator]],

      // Legal Acceptance
      acceptedTerms: [false, Validators.requiredTrue],
      acceptedPrivacy: [false, Validators.requiredTrue]
    }, { validators: this.passwordMatchValidator });

    // Add async validators for CR and VAT
    this.form.get('commercialRegistrationNumber').setAsyncValidators([
      this.crValidator.bind(this)
    ]);
    this.form.get('vatNumber').setAsyncValidators([
      this.vatValidator.bind(this)
    ]);

    // Watch for company type changes to validate government email
    this.form.get('companyType').valueChanges.subscribe(() => {
      this.form.get('email').updateValueAndValidity();
    });
  }

  passwordValidator(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
    if (!value) return null;

    const hasUpperCase = /[A-Z]/.test(value);
    const hasLowerCase = /[a-z]/.test(value);
    const hasNumeric = /[0-9]/.test(value);
    const hasSpecialChar = /[@$!%*?&]/.test(value);

    const passwordValid = hasUpperCase && hasLowerCase && hasNumeric && hasSpecialChar;

    return passwordValid ? null : { passwordStrength: true };
  }

  passwordMatchValidator(group: FormGroup): ValidationErrors | null {
    const password = group.get('password')?.value;
    const confirmPassword = group.get('confirmPassword')?.value;

    return password === confirmPassword ? null : { passwordMismatch: true };
  }

  saudiPhoneValidator(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
    if (!value) return null;

    const pattern = /^\+966[1-9]\d{8}$/;
    return pattern.test(value) ? null : { invalidPhone: true };
  }

  async crValidator(control: AbstractControl): Promise<ValidationErrors | null> {
    const value = control.value;
    if (!value || value.length !== 10) return null;

    try {
      const result = await this.companyAccountService.validateCommercialRegistration(value).toPromise();
      return result.isValid ? null : { invalidCr: result.errorMessage };
    } catch {
      return null; // Don't block on validation errors
    }
  }

  async vatValidator(control: AbstractControl): Promise<ValidationErrors | null> {
    const value = control.value;
    if (!value || value.length !== 15) return null;

    try {
      const result = await this.companyAccountService.validateVatNumber(value).toPromise();
      return result.isValid ? null : { invalidVat: result.errorMessage };
    } catch {
      return null; // Don't block on validation errors
    }
  }

  normalizePhone(field: string): void {
    const control = this.form.get(field);
    let value = control.value || '';

    // Remove all non-digit characters except +
    value = value.replace(/[^\d+]/g, '');

    // Ensure it starts with +966
    if (!value.startsWith('+966')) {
      if (value.startsWith('966')) {
        value = '+' + value;
      } else if (value.startsWith('05')) {
        value = '+966' + value.substring(1);
      } else if (value.startsWith('5')) {
        value = '+966' + value;
      } else if (value.startsWith('+')) {
        value = '+966';
      } else {
        value = '+966' + value;
      }
    }

    // Limit to 13 characters (+966 + 9 digits)
    value = value.substring(0, 13);

    control.setValue(value, { emitEvent: false });
  }

  nextStep(): void {
    if (this.currentStep === 1) {
      // Validate basic information fields
      const basicFields = ['email', 'password', 'confirmPassword', 'phone'];
      const isValid = basicFields.every(field => this.form.get(field).valid);
      
      if (isValid) {
        this.currentStep = 2;
      } else {
        basicFields.forEach(field => this.form.get(field).markAsTouched());
      }
    } else if (this.currentStep === 2) {
      // Validate company details fields
      const companyFields = ['companyName', 'commercialRegistrationNumber', 'vatNumber', 
                            'companyType', 'industry', 'address', 'city'];
      const isValid = companyFields.every(field => this.form.get(field).valid);
      
      if (isValid) {
        this.currentStep = 3;
      } else {
        companyFields.forEach(field => this.form.get(field).markAsTouched());
      }
    }
  }

  previousStep(): void {
    if (this.currentStep > 1) {
      this.currentStep--;
    }
  }

  async onSubmit(): Promise<void> {
    if (this.form.invalid) {
      Object.keys(this.form.controls).forEach(key => {
        this.form.get(key).markAsTouched();
      });
      return;
    }

    this.isSubmitting = true;

    const input: RegisterCompanyDto = {
      ...this.form.value
    };

    this.companyAccountService.register(input)
      .pipe(finalize(() => this.isSubmitting = false))
      .subscribe({
        next: () => {
          this.toaster.success('::Message:RegistrationSuccessful', '::CompanyRegistration', {
            life: 10000
          });
          this.router.navigate(['/account/verification-pending'], {
            queryParams: { email: this.form.value.email }
          });
        },
        error: (error) => {
          console.error('Registration error:', error);
          
          // Handle specific error messages
          if (error.error?.error?.message) {
            this.toaster.error(error.error.error.message, 'Registration Failed');
          } else {
            this.toaster.error('An error occurred during registration. Please try again.', 'Registration Failed');
          }
        }
      });
  }

  get isGovernmentType(): boolean {
    return this.form.get('companyType')?.value === CompanyType.Government;
  }

  get passwordStrengthClass(): string {
    const password = this.form.get('password')?.value;
    if (!password) return '';

    let strength = 0;
    if (/[a-z]/.test(password)) strength++;
    if (/[A-Z]/.test(password)) strength++;
    if (/[0-9]/.test(password)) strength++;
    if (/[@$!%*?&]/.test(password)) strength++;
    if (password.length >= 8) strength++;

    if (strength < 3) return 'weak';
    if (strength < 4) return 'medium';
    return 'strong';
  }
}
