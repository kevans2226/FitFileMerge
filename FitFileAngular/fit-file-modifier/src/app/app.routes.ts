import { Routes } from '@angular/router';
import { HomeComponent } from './components/home/home.component';
import { MergeComponent } from './components/merge/merge.component';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'merge', component: MergeComponent },
  { path: '**', redirectTo: '' }
];
