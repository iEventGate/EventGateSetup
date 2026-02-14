import { Routes } from '@angular/router';

export const appRoutes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadChildren: () => import('./home/home.routes').then(m => m.homeRoutes),
  },
  {
    path: 'dashboard',
    loadChildren: () => import('./home/dashboard.routes').then(m => m.dashboardRoutes),
  },
  {
    path: 'account',
    loadChildren: () => import('./account/account.routes').then(m => m.accountRoutes),
  },
  {
    path: 'dev-tools/mock-emails',
    loadComponent: () => import('./dev-tools/mock-emails/mock-emails.component').then(m => m.MockEmailsComponent),
  },
  {
    path: 'account',
    loadChildren: () => import('@abp/ng.account').then(m => m.createRoutes()),
  },
  {
    path: 'identity',
    loadChildren: () => import('@abp/ng.identity').then(m => m.createRoutes()),
  },
  {
    path: 'tenant-management',
    loadChildren: () =>
      import('@abp/ng.tenant-management').then(m => m.createRoutes()),
  },
  {
    path: 'setting-management',
    loadChildren: () =>
      import('@abp/ng.setting-management').then(m => m.createRoutes()),
  },
];
