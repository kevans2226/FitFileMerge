import { Routes } from '@angular/router';
import { UploadComponent } from './components/upload.component';
import { FixWahooComponent } from './components/fix-wahoo.component';

export const routes: Routes = [
  { path: '', redirectTo: '/upload', pathMatch: 'full' },
  { path: 'upload', component: UploadComponent },
  { path: 'fix', component: FixWahooComponent },
  { path: '**', redirectTo: '/upload' }
];
