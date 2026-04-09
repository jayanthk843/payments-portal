import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Payment } from '../../models/payment';
import { PaymentsService } from '../../services/payments.service';

@Component({
  selector: 'app-payments-list',
  standalone: true,
  imports: [CommonModule, RouterLink, CurrencyPipe, DatePipe],
  templateUrl: './payments-list.component.html',
  styleUrl: './payments-list.component.css'
})
export class PaymentsListComponent implements OnInit {
  private readonly paymentsService = inject(PaymentsService);
  private readonly router = inject(Router);

  payments: Payment[] = [];
  isLoading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadPayments();
  }

  loadPayments(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.paymentsService.getAll().subscribe({
      next: (payments) => {
        this.payments = payments;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load payments. Make sure the API is running.';
        this.isLoading = false;
      }
    });
  }

  editPayment(id: string): void {
    void this.router.navigate(['/payments', id, 'edit']);
  }

  deletePayment(id: string): void {
    if (!confirm('Delete this payment?')) {
      return;
    }

    this.paymentsService.delete(id).subscribe({
      next: () => this.loadPayments(),
      error: () => (this.errorMessage = 'Delete failed. Please try again.')
    });
  }
}
