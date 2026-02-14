import type { CompanyDto, CrValidationResultDto, RegisterCompanyDto, ResendVerificationEmailDto, VatValidationResultDto, VerifyEmailDto } from './dtos/models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable, inject } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class CompanyAccountService {
  private restService = inject(RestService);
  apiName = 'Default';
  

  register = (input: RegisterCompanyDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, CompanyDto>({
      method: 'POST',
      url: '/api/app/company-account/register',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  resendVerificationEmail = (input: ResendVerificationEmailDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/company-account/resend-verification-email',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  validateCommercialRegistration = (crNumber: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, CrValidationResultDto>({
      method: 'POST',
      url: '/api/app/company-account/validate-commercial-registration',
      params: { crNumber },
    },
    { apiName: this.apiName,...config });
  

  validateVatNumber = (vatNumber: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, VatValidationResultDto>({
      method: 'POST',
      url: '/api/app/company-account/validate-vat-number',
      params: { vatNumber },
    },
    { apiName: this.apiName,...config });
  

  verifyEmail = (input: VerifyEmailDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/company-account/verify-email',
      body: input,
    },
    { apiName: this.apiName,...config });
}