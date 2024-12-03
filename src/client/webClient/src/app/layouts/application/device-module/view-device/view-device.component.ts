import { Component, OnInit } from '@angular/core';
import { DeviceModuleService } from '../device-module.service';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { EnumService } from '../../../../shared/Enums/enum.service';
import { DeviceType, DeviceTypeDescriptions } from '../../../../shared/Enums/enum';
import { ToastrService } from 'ngx-toastr';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { FormsModule } from '@angular/forms';
import { MatTooltipModule } from '@angular/material/tooltip';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-view-device',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatIconModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatFormFieldModule,
    MatInputModule,
    FormsModule,
    MatTooltipModule,
    RouterModule
  ],
  templateUrl: './view-device.component.html',
  styleUrls: ['./view-device.component.scss'],
})
export class ViewDeviceComponent implements OnInit {
  devices: any[] = [];
  deviceTypeDescriptions = DeviceTypeDescriptions;
  DeviceType = DeviceType;
  loading: boolean = false;
  displayedColumns: string[] = ['id', 'name', 'address', 'httpPort', 'rtspPort', 'type', 'username', 'password', 'actions'];

  constructor(
    private deviceModuleService: DeviceModuleService,
    private router: Router,
    private enumService: EnumService,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    this.loadDevices();
  }

  loadDevices(): void {
    this.loading = true;
    this.deviceModuleService.getDevices().subscribe(
      (response) => {
        this.devices = response.data;
        this.devices.sort((a, b) => a.id - b.id);
        this.loading = false;
      },
      (error) => {
        console.error(error);
        this.loading = false;
        if (error.status === 0) {
          this.toastr.error('Server is currently offline. Please try again later.');
        } else {
          this.toastr.error('Failed to load devices. Please try again.');
        }
      }
    );
  }

  showComponents(id: number): void {
    this.router.navigate(['/deviceManagement/viewComponents', id]);
  }

  deleteDevice(id: number): void {
    Swal.fire({
      title: 'Are you sure?',
      text: 'This action cannot be undone!',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, delete it!',
      cancelButtonText: 'Cancel',
      confirmButtonColor: '#ef4444',
      cancelButtonColor: '#64748b',
    }).then((result) => {
      if (result.isConfirmed) {
        this.deviceModuleService.deleteDevie(id).subscribe(
          () => {
            this.toastr.success('Device deleted successfully');
            this.loadDevices();
          },
          (error) => {
            console.error(error);
            this.toastr.error('Failed to delete device. Please try again.');
          }
        );
      }
    });
  }

  getDescription(enumType: any, value: number): string {
    return this.enumService.getDescription(enumType, value);
  }

  applyFilter(event: Event): void {
    const filterValue = (event.target as HTMLInputElement).value;
    // Implement filtering logic here if needed
  }
}
