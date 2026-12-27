import { Routes } from '@angular/router';
import { HomeComponent } from './components/home/home.component';
import { MergeVirtualFileComponent } from './components/merge-virtual-file/merge-virtual-file.component';

export const routes: Routes = [
    {path: 'home', component: HomeComponent},
    {path: '', redirectTo: 'home', pathMatch: 'full'},
    {path: 'MergeVirtual', component: MergeVirtualFileComponent }
];
