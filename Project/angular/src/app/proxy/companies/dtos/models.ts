import type { EntityDto } from '@abp/ng.core';
import type { CompanyType } from '../../enums/company-type.enum';
import type { CompanyVerificationStatus } from '../../enums/company-verification-status.enum';

export interface CompanyDto extends EntityDto<string> {
  identityUserId?: string;
  companyName?: string;
  commercialRegistrationNumber?: string;
  vatNumber?: string;
  companyType?: CompanyType;
  industry?: string;
  address?: string;
  city?: string;
  contactPersonName?: string;
  contactPersonTitle?: string;
  contactPersonPhone?: string;
  verificationStatus?: CompanyVerificationStatus;
  isActive?: boolean;
  creationTime?: string;
}

export interface CrValidationResultDto {
  isValid?: boolean;
  companyName?: string;
  errorMessage?: string;
  details?: string;
}

export interface RegisterCompanyDto {
  email: string;
  password: string;
  phone: string;
  companyName: string;
  commercialRegistrationNumber: string;
  vatNumber: string;
  companyType: CompanyType;
  industry: string;
  address: string;
  city: string;
  contactPersonName: string;
  contactPersonTitle: string;
  contactPersonPhone: string;
  acceptedTerms?: boolean;
  acceptedPrivacy?: boolean;
}

export interface ResendVerificationEmailDto {
  email: string;
}

export interface VatValidationResultDto {
  isValid?: boolean;
  companyName?: string;
  errorMessage?: string;
  details?: string;
}

export interface VerifyEmailDto {
  token: string;
  userId: string;
}
