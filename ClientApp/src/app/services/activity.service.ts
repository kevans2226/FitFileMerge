import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Activity {
  id?: string;
  name: string;
  sport: string;
  startTime?: string;
  totalDistance?: number;
  totalTime?: number;
}

@Injectable({
  providedIn: 'root'
})
export class ActivityService {
  private apiUrl = '/api/activity';

  constructor(private http: HttpClient) {}

  uploadFitFile(file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post(this.apiUrl + '/UploadFitFile', formData);
  }

  getActivities(): Observable<Activity[]> {
    return this.http.get<Activity[]>(this.apiUrl);
  }

  getActivity(id: string): Observable<Activity> {
    return this.http.get<Activity>(`${this.apiUrl}/${id}`);
  }

  deleteActivity(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
