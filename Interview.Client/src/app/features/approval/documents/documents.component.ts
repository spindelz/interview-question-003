import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApprovalService } from '../approval.service';
import { Document, DocumentStatus, ApproveRequest, RejectRequest } from '../approval.model';
import { ApproveModalComponent } from '../approve-modal/approve-modal.component';
import { RejectModalComponent } from '../reject-modal/reject-modal.component';

@Component({
  selector: 'app-documents',
  standalone: true,
  imports: [CommonModule, FormsModule, ApproveModalComponent, RejectModalComponent],
  templateUrl: './documents.component.html',
  styleUrls: ['./documents.component.scss']
})
export class DocumentApprovalComponent implements OnInit {
  private readonly approvalService = inject(ApprovalService);

  documents: Document[] = [];
  selectedIds = new Set<number>();
  isLoading = signal(true);
  successMessage = '';
  errorMessage = '';

  showApproveModal = false;
  showRejectModal = false;

  readonly DocumentStatus = DocumentStatus;

  ngOnInit(): void {
    this.loadDocuments();
  }

  loadDocuments(): void {
    this.isLoading.set(true);
    this.approvalService.getDocuments().subscribe({
      next: (res) => {
        this.documents = res.data ?? [];
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage = 'ไม่สามารถโหลดข้อมูลได้ กรุณาลองใหม่อีกครั้ง';
        this.isLoading.set(false);
      }
    });
  }

  isPending(doc: Document): boolean {
    return doc.status === DocumentStatus.Pending;
  }

  toggleSelect(id: number): void {
    if (this.selectedIds.has(id)) {
      this.selectedIds.delete(id);
    } else {
      this.selectedIds.add(id);
    }
  }

  isSelected(id: number): boolean {
    return this.selectedIds.has(id);
  }

  toggleSelectAll(): void {
    const pending = this.documents.filter(d => this.isPending(d));
    if (this.isAllSelected()) {
      pending.forEach(d => this.selectedIds.delete(d.id));
    } else {
      pending.forEach(d => this.selectedIds.add(d.id));
    }
  }

  isAllSelected(): boolean {
    const pending = this.documents.filter(d => this.isPending(d));
    return pending.length > 0 && pending.every(d => this.selectedIds.has(d.id));
  }

  get canActOnSelection(): boolean {
    if (this.selectedIds.size === 0) return false;
    return [...this.selectedIds].every(id => {
      const doc = this.documents.find(d => d.id === id);
      return doc?.status === DocumentStatus.Pending;
    });
  }

  openApproveModal(): void {
    if (this.canActOnSelection) this.showApproveModal = true;
  }

  openRejectModal(): void {
    if (this.canActOnSelection) this.showRejectModal = true;
  }

  onApproveConfirmed(reason: string): void {
    this.showApproveModal = false;
    const request: ApproveRequest = { ids: [...this.selectedIds], reason };
    this.isLoading.set(true);
    this.approvalService.approveDocuments(request).subscribe({
      next: () => {
        this.successMessage = `อนุมัติเอกสาร ${request.ids.length} รายการสำเร็จ`;
        this.selectedIds.clear();
        this.loadDocuments();
        setTimeout(() => (this.successMessage = ''), 4000);
      },
      error: (err) => {
        this.errorMessage = err.error?.message || 'เกิดข้อผิดพลาดในการอนุมัติ';
        this.isLoading.set(false);
        setTimeout(() => (this.errorMessage = ''), 4000);
      }
    });
  }

  onRejectConfirmed(reason: string): void {
    this.showRejectModal = false;
    const request: RejectRequest = { ids: [...this.selectedIds], reason };
    this.isLoading.set(true);
    this.approvalService.rejectDocuments(request).subscribe({
      next: () => {
        this.successMessage = `ไม่อนุมัติเอกสาร ${request.ids.length} รายการสำเร็จ`;
        this.selectedIds.clear();
        this.loadDocuments();
        setTimeout(() => (this.successMessage = ''), 4000);
      },
      error: (err) => {
        this.errorMessage = err.error?.message || 'เกิดข้อผิดพลาดในการไม่อนุมัติ';
        this.isLoading.set(false);
        setTimeout(() => (this.errorMessage = ''), 4000);
      }
    });
  }

  onModalCancelled(): void {
    this.showApproveModal = false;
    this.showRejectModal = false;
  }

  getStatusClass(status: DocumentStatus): string {
    switch (status) {
      case DocumentStatus.Approved: return 'badge-approved';
      case DocumentStatus.Rejected: return 'badge-rejected';
      default: return 'badge-pending';
    }
  }
}

