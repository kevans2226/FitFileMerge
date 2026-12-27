import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FitFileService } from '../services/fit-file.service';

@Component({
  selector: 'app-fix-wahoo',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './fix-wahoo.component.html',
  styleUrls: ['./fix-wahoo.component.css']
})
export class FixWahooComponent {
  selectedFile: File | null = null;
  loading = false;
  message = '';
  messageType: 'success' | 'error' | '' = '';

  constructor(private fitFileService: FitFileService) {}

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
    }
  }

  onFix(): void {
    if (!this.selectedFile) {
      this.message = 'Please select a FIT file first';
      this.messageType = 'error';
      return;
    }

    this.loading = true;
    this.fitFileService.fixWahoo(this.selectedFile).subscribe({
      next: (blob) => {
        const filename = this.selectedFile!.name.replace('.fit', '') + '-fixed.fit';
        this.fitFileService.downloadFile(blob, filename);
        this.message = 'File fixed and downloaded successfully!';
        this.messageType = 'success';
        this.selectedFile = null;
        this.loading = false;
      },
      error: (error) => {
        this.message = 'Error fixing file: ' + (error.error?.message || error.message);
        this.messageType = 'error';
        this.loading = false;
      }
    });
  }
}
