import { Routes } from '@angular/router';

export const applicationRoutes: Routes = [
  {
    path: 'deviceManagement',
    data: {
      title: 'Device Management',
    },
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./device-module/device-module.component').then(
            (m) => m.DeviceModuleComponent
          ),
        children: [
          {
            path: '',
            redirectTo: 'viewDevice',
            pathMatch: 'full'
          },
          {
            path: 'addDevice',
            loadComponent: () =>
              import(
                './device-module/add-device/add-device.component'
              ).then((m) => m.AddDeviceComponent),
            data: {
              title: 'Add Device',
            },
          },
          {
            path: 'viewDevice',
            loadComponent: () =>
              import(
                './device-module/view-device/view-device.component'
              ).then((m) => m.ViewDeviceComponent),
            data: {
              title: 'View Device',
            },
          },
          {
            path: 'viewComponents/:deviceId',
            loadComponent: () =>
              import(
                './device-module/view-device-componets/view-device-componets.component'
              ).then((m) => m.ViewDeviceComponetsComponent),
            data: {
              title: 'View Device Components',
            },
          },
          {
            path: 'profiles',
            loadComponent: () =>
              import(
                './device-module/view-component-stream-profiles/view-component-stream-profiles.component'
              ).then((m) => m.ViewComponentStreamProfilesComponent),
            data: {
              title: 'Profiles',
            },
          },
          {
            path: 'liveView/:rtspURL',
            loadComponent: () =>
              import(
                './device-module/live-view-player/live-view-player.component'
              ).then((m) => m.LiveViewPlayerComponent),
            data: {
              title: 'Live View of Device Components',
            },
          },
          {
            path: '**',
            redirectTo: 'viewDevice'
          }
        ],
      },
    ],
  },
];
