import { Routes } from '@angular/router';
import { PaymentFormComponent } from './pages/payment-form/payment-form.component';
import { PaymentsListComponent } from './pages/payments-list/payments-list.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'payments' },
  { path: 'payments', component: PaymentsListComponent },
  { path: 'payments/new', component: PaymentFormComponent },
  { path: 'payments/:id/edit', component: PaymentFormComponent }
];
