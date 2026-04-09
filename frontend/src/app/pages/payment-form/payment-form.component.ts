import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { PaymentsService } from '../../services/payments.service';

@Component({
  selector: 'app-payment-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './payment-form.component.html',
  styleUrl: './payment-form.component.css'
})
export class PaymentFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly paymentsService = inject(PaymentsService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly currencies = ['USD', 'EUR', 'INR', 'GBP'];
  readonly form = this.fb.nonNullable.group({
    amount: [0, [Validators.required, Validators.min(0.01)]],
    currency: ['USD', [Validators.required]]
  });

  paymentId = '';
  clientRequestId: string = crypto.randomUUID();
  isEditMode = false;
  isSaving = false;
  errorMessage = '';

  ngOnInit(): void {
    this.paymentId = this.route.snapshot.paramMap.get('id') ?? '';
    this.isEditMode = !!this.paymentId;

    if (!this.isEditMode) {
      return;
    }

    this.paymentsService.getById(this.paymentId).subscribe({
      next: (payment) => {
        this.clientRequestId = payment.clientRequestId;
        this.form.patchValue({ amount: payment.amount, currency: payment.currency });
      },
      error: () => (this.errorMessage = 'Unable to load payment.')
    });
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    this.errorMessage = '';
    const payload = this.form.getRawValue();

    const request$ = this.isEditMode
      ? this.paymentsService.update(this.paymentId, payload)
      : this.paymentsService.create({ ...payload, clientRequestId: this.clientRequestId });

    request$.subscribe({
      next: () => void this.router.navigate(['/payments']),
      error: () => {
        this.errorMessage = 'Save failed. Please check the API and try again.';
        this.isSaving = false;
      }
    });
  }

  delete(): void {
    if (!this.isEditMode || !confirm('Delete this payment?')) {
      return;
    }

    this.paymentsService.delete(this.paymentId).subscribe({
      next: () => void this.router.navigate(['/payments']),
      error: () => (this.errorMessage = 'Delete failed. Please try again.')
    });
  }
}
