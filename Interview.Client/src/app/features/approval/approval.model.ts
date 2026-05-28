export enum DocumentStatus {
  Pending = 0,
  Approved = 1,
  Rejected = 2
}

export interface Document {
  id: number;
  documentNumber: string;
  description: string;
  detail: string;
  status: DocumentStatus;
  statusText: string;
  approvalReason: string | null;
  approvedAt: string | null;
  createdAt: string;
}

export interface ApiResponse<T> {
  success: boolean;
  data?: T;
  message?: string;
}

export interface ApproveRequest {
  ids: number[];
  reason: string;
}

export interface RejectRequest {
  ids: number[];
  reason: string;
}
