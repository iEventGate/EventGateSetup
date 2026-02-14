import { RoutesService, eLayoutType } from '@abp/ng.core';
import { APP_INITIALIZER } from '@angular/core';

export const APP_ROUTE_PROVIDER = [
  { provide: APP_INITIALIZER, useFactory: configureRoutes, deps: [RoutesService], multi: true },
];

function configureRoutes(routesService: RoutesService) {
  return () => {
    routesService.add([
      {
        path: '/',
        name: '::Menu:Home',
        iconClass: 'fas fa-home',
        order: 1,
        layout: eLayoutType.application,
      },
      {
        path: '/dashboard',
        name: 'Dashboard',
        iconClass: 'fas fa-tachometer-alt',
        order: 2,
        layout: eLayoutType.application,
        requiredPolicy: 'EventGate.Dashboard',
      },
      {
        path: '/company',
        name: 'Company Management',
        iconClass: 'fas fa-building',
        order: 3,
        layout: eLayoutType.application,
        requiredPolicy: 'EventGate.Company',
      },
      {
        path: '/vendor',
        name: 'Vendor Management',
        iconClass: 'fas fa-store',
        order: 4,
        layout: eLayoutType.application,
        requiredPolicy: 'EventGate.Vendor',
      },
      {
        path: '/events',
        name: 'Events',
        iconClass: 'fas fa-calendar-alt',
        order: 5,
        layout: eLayoutType.application,
        requiredPolicy: 'EventGate.Events',
      },
      {
        path: '/bookings',
        name: 'Bookings',
        iconClass: 'fas fa-ticket-alt',
        order: 6,
        layout: eLayoutType.application,
        requiredPolicy: 'EventGate.Bookings',
      },
      {
        path: '/reports',
        name: 'Reports',
        iconClass: 'fas fa-chart-bar',
        order: 7,
        layout: eLayoutType.application,
        requiredPolicy: 'EventGate.Reports',
      },
    ]);
  };
}
