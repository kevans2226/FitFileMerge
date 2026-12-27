import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class FitFileService {
  private apiUrl = '/api/fit';

  constructor(private http: HttpClient) {}

  fixWahoo(file: File): Observable<Blob> {
    const formData = new FormData();
    formData.append('f', file);
    return this.http.post(this.apiUrl + '/FixWahoo', formData, {
      responseType: 'blob'
    });
  }

  downloadFile(blob: Blob, filename: string): void {
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = filename;
    link.click();
    window.URL.revokeObjectURL(url);
  }
}
