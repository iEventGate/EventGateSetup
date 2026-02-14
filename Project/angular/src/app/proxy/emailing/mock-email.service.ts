import type { MockEmailDto } from './dtos/models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable, inject } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class MockEmailService {
  private restService = inject(RestService);
  apiName = 'Default';
  

  clearAllEmails = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/mock-email/clear-all-emails',
    },
    { apiName: this.apiName,...config });
  

  getAllEmails = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, MockEmailDto[]>({
      method: 'GET',
      url: '/api/app/mock-email/emails',
    },
    { apiName: this.apiName,...config });
  

  getEmailById = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, MockEmailDto>({
      method: 'GET',
      url: `/api/app/mock-email/${id}/email-by-id`,
    },
    { apiName: this.apiName,...config });
  

  getEmailCount = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, number>({
      method: 'GET',
      url: '/api/app/mock-email/email-count',
    },
    { apiName: this.apiName,...config });
}