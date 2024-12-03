import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatTooltipModule } from '@angular/material/tooltip';
import { ToastrService } from 'ngx-toastr';
import { DeviceModuleService } from '../device-module.service';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';

@Component({
  selector: 'app-live-view-player',
  templateUrl: './live-view-player.component.html',
  styleUrls: ['./live-view-player.component.scss'],
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatInputModule,
    MatFormFieldModule,
    MatTooltipModule
  ]
})
export class LiveViewPlayerComponent implements OnInit, OnDestroy {
  rtspURL: string = '';
  webRTCUrl: SafeResourceUrl | null = null;
  loading: boolean = false;
  streamActive: boolean = false;
  private streamInterval: any;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private deviceService: DeviceModuleService,
    private toastr: ToastrService,
    private sanitizer: DomSanitizer
  ) {}

  ngOnInit(): void {
    // Get RTSP URL from route parameters
    this.route.params.subscribe(params => {
      if (params['rtspURL']) {
        this.rtspURL = decodeURIComponent(params['rtspURL']);
        this.updateStream();
      }
    });
  }

  ngOnDestroy(): void {
    this.stopStream();
  }

  updateStream(): void {
    if (!this.rtspURL) {
      this.toastr.warning('Please enter an RTSP URL');
      return;
    }

    this.loading = true;
    this.streamActive = false;
    this.webRTCUrl = null;

    this.deviceService.startLiveView(this.rtspURL).subscribe(
      (response) => {
        console.log(response.data);
        this.loading = false;
        this.streamActive = true;
        // Sanitize the URL to safely use in iframe
        this.webRTCUrl = this.sanitizer.bypassSecurityTrustResourceUrl(response.data);
        this.toastr.success('Stream started successfully');
      },
      (error) => {
        console.error(error);
        this.loading = false;
        this.webRTCUrl = null;
        if (error.status === 0) {
          this.toastr.error('Server is currently offline. Please try again later.');
        } else {
          this.toastr.error('Failed to start live stream. Please try again.');
        }
      }
    );

    // Simulate stream connection (replace with actual implementation)
    // setTimeout(() => {
    //   this.loading = false;
    //   this.streamActive = true;
    //   this.startStreamCheck();
    //   this.toastr.success('Stream started successfully');
    // }, 1500);
  }

  stopStream(): void {
    if (this.streamActive) {
      this.streamActive = false;
      this.webRTCUrl = null;
      this.clearStreamCheck();
      this.toastr.info('Stream stopped');
    }
  }

  private startStreamCheck(): void {
    // Periodically check stream health (replace with actual implementation)
    this.streamInterval = setInterval(() => {
      // Add actual stream health check logic here
      console.log('Checking stream health...');
    }, 5000);
  }

  private clearStreamCheck(): void {
    if (this.streamInterval) {
      clearInterval(this.streamInterval);
      this.streamInterval = null;
    }
  }

  goBack(): void {
    this.stopStream();
    this.router.navigate(['../'], { relativeTo: this.route });
  }
}
