import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { Location } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-device-module',
  standalone: true,
  imports: [
    RouterModule,
    CommonModule,
    MatIconModule
  ],
  templateUrl: './device-module.component.html',
  styleUrl: './device-module.component.scss'
})
export class DeviceModuleComponent {

  constructor( private location: Location, private router: Router) {
     this.router.navigate(['deviceManagement/viewDevice']);
  }

  goBack(): void {
    this.location.back();
  }

}
