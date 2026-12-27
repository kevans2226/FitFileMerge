import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivityService } from '../services/activity.service';

@Component({
  selector: 'app-upload',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './upload.component.html',
  styleUrls: ['./upload.component.css']
})
export class UploadComponent {
  selectedFile: File | null = null;
  loading = false;
  message = '';
  messageType: 'success' | 'error' | '' = '';

  constructor(private activityService: ActivityService) {}

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
    }
  }

  onUpload(): void {
    if (!this.selectedFile) {
      this.message = 'Please select a file first';
      this.messageType = 'error';
      return;
    }

    this.loading = true;
    this.activityService.uploadFitFile(this.selectedFile).subscribe({
      next: (response) => {
        this.message = 'File uploaded successfully!';
        this.messageType = 'success';
        this.selectedFile = null;
        this.loading = false;
      },
      error: (error) => {
        this.message = 'Error uploading file: ' + (error.error?.message || error.message);
        this.messageType = 'error';
        this.loading = false;
      }
    });
  }
}
