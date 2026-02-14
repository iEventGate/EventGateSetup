import { mapEnumToOptions } from '@abp/ng.core';

export enum CompanyVerificationStatus {
  PendingVerification = 1,
  EmailVerified = 2,
  DocumentVerified = 3,
  Rejected = 4,
}

export const companyVerificationStatusOptions = mapEnumToOptions(CompanyVerificationStatus);
