
export interface MockEmailDto {
  id?: string;
  from?: string;
  to?: string;
  subject?: string;
  body?: string;
  isBodyHtml?: boolean;
  sentAt?: string;
}
