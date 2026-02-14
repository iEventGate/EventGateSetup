import { mapEnumToOptions } from '@abp/ng.core';

export enum CompanyType {
  Government = 1,
  SemiGovernment = 2,
  Private = 3,
}

export const companyTypeOptions = mapEnumToOptions(CompanyType);
