import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-approve-modal',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './approve-modal.component.html',
  styleUrl: './approve-modal.component.scss'
})
export class ApproveModalComponent {
  @Input() isOpen = false;
  @Output() confirmed = new EventEmitter<string>();
  @Output() cancelled = new EventEmitter<void>();

  reason = '';

  onConfirm(): void {
    this.confirmed.emit(this.reason);
    this.reason = '';
  }

  onCancel(): void {
    this.reason = '';
    this.cancelled.emit();
  }
}
