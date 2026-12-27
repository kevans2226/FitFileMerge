import { Component } from '@angular/core';
import { HttpClient, HttpClientModule } from '@angular/common/http';

@Component({
  selector: 'app-merge-files',
  standalone: true, 
  imports: [HttpClientModule],
  templateUrl: './merge-virtual-file.component.html',
  styleUrls: ['./merge-virtual-file.component.scss']
})
export class MergeVirtualFileComponent {

  loading = false;
  message = '';
  messageColor = '';

  singleFile?: File;
  virtualFiles: File[] = [];

  constructor(private http: HttpClient) {}

  onSingleFileSelected(event: any) {
    this.singleFile = event.target.files[0];
  }

  onVirtualFilesSelected(event: any) {
    this.virtualFiles = Array.from(event.target.files);
  }

  getMergedFileName(): string {
    const now = new Date();
    const pad = (n: number) => String(n).padStart(2, '0');

    return (
      now.getFullYear() +
      pad(now.getMonth() + 1) +
      pad(now.getDate()) +
      '-' +
      pad(now.getHours()) +
      pad(now.getMinutes()) +
      pad(now.getSeconds()) +
      '-mergedFile.fit'
    );
  }

  public onBikeFileChange(event: any) : void { 
    this.singleFile = event.target.files[0]; 
  }

  public onVirtualFilesChange(event: any) : void { 
    this.virtualFiles = Array.from(event.target.files); 
  }

  randomInt(min: number, max: number): number {
    return Math.floor(Math.random() * (max - min + 1)) + min;
  }

  public uploadFiles() : void {
    console.log("Uploading files"); 
    if (!this.singleFile || this.virtualFiles.length === 0) {
      this.message = 'Please select all required files.';
      this.messageColor = 'red';
      return;
    }

    console.log("Files selected"); 
    const formData = new FormData();
    formData.append('bikeComputerFile', this.singleFile);

    this.virtualFiles.forEach(f => formData.append('virtualFiles', f));

    this.loading = true;
    this.message = '';

    const randomNumber = this.randomInt(1000, 99999);

    this.http.post(`/api/Web/MergeVirtual?id=${randomNumber}`, formData, { responseType: 'blob' })
      .subscribe({
        next: (blob) => {
          console.log('Received blob');
          this.loading = false;

          const url = window.URL.createObjectURL(blob);
          const a = document.createElement('a');
          a.href = url;
          a.download = this.getMergedFileName();
          a.click();

          this.message = 'File merged successfully!';
          this.messageColor = 'green';
        },
        error: () => {
          console.log("Error"); 
          this.loading = false;
          this.message = 'Failed to merge files.';
          this.messageColor = 'red';
        }
      });
  }
}
