import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

export const environment = {
  production: false,
  application: {
    baseUrl,
    name: 'EventGate',
    logoUrl: '',
  },
  oAuthConfig: {
    issuer: 'https://localhost:44361/',
    redirectUri: baseUrl,
    clientId: 'EventGate_App',
    responseType: 'code',
    scope: 'offline_access EventGate',
    requireHttps: true,
  },
  apis: {
    default: {
      url: 'https://localhost:44361',
      rootNamespace: 'EventGate',
    },
  },
} as Environment;
