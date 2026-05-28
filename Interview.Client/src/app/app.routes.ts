import { Routes } from '@angular/router';
import { DocumentApprovalComponent } from './features/approval/documents/documents.component';

export const routes: Routes = [
  { path: 'documents', component: DocumentApprovalComponent },
  { path: '', redirectTo: 'documents', pathMatch: 'full' },
  { path: '**', redirectTo: 'documents' }
];
