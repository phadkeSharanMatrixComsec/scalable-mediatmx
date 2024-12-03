import { Routes } from '@angular/router';
import { applicationRoutes } from './layouts/application/application.routes';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'deviceManagement',
    pathMatch: 'full',
  },
  ...applicationRoutes,
  {
    path: '**',
    redirectTo: 'deviceManagement'
  }
];
