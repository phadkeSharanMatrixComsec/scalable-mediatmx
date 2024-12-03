import { Component } from '@angular/core';
import { CommonModule, NgStyle } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DeviceModuleService } from '../device-module.service';
import { ToastrService } from 'ngx-toastr';
// Angular Material modules
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatDividerModule } from '@angular/material/divider';
import { MatCardModule } from '@angular/material/card';

interface DeviceForm {
  Name: string;
  Address: string;
  HttpPort: number;
  RtspPort: number;
  UserName: string;
  Password: string;
  Type: number;
}

@Component({
  selector: 'app-add-device',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    NgStyle,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatSelectModule,
    MatDividerModule,
    MatCardModule,
  ],
  templateUrl: './add-device.component.html',
  styleUrls: ['./add-device.component.scss'],
})
export class AddDeviceComponent {
  customStylesValidated = false;
  hidePassword = true;
  deviceTypes = [
    { value: 1, description: 'IP Camera' },
    { value: 2, description: 'NVR' }
  ];
  
  deviceForm: DeviceForm = {
    Name: '',
    Address: '',
    HttpPort: 80,
    RtspPort: 554,
    UserName: '',
    Password: '',
    Type: 1,
  };

  constructor(
    private deviceModuleService: DeviceModuleService,
    private router: Router,
    private toastr: ToastrService
  ) {}

  onSubmit(): void {
    if (this.validateForm()) {
      this.deviceModuleService.addDevice(this.deviceForm).subscribe(
        (response) => {
          if (response.data) {
            this.toastr.success('Device added successfully');
            this.router.navigate(['/deviceManagement/viewDevice']);
          } else {
            this.toastr.error('Failed to add device');
          }
        },
        (error) => {
          console.error(error);
          if (error.status === 0) {
            this.toastr.error('Server is currently offline. Please try again later.');
          } else {
            this.toastr.error(error.error.message || 'Failed to add device');
          }
        }
      );
    }
  }

  validateForm(): boolean {
    if (!this.deviceForm.Name || !this.deviceForm.Address || 
        !this.deviceForm.HttpPort || !this.deviceForm.RtspPort || 
        !this.deviceForm.UserName || !this.deviceForm.Password || 
        !this.deviceForm.Type) {
      this.toastr.error('Please fill in all required fields');
      return false;
    }
    return true;
  }

  goBack(): void {
    this.router.navigate(['/deviceManagement']);
  }
}
