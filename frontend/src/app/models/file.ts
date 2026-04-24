export interface FileModel {
  id: number;
  fileName: string;
  fileDescription: string;
  filePath: string;
  fileSize: number;
  fileFormat: string;
}

export interface UploadFileRequest {
  file: globalThis.File;
  fileDescription: string;
}

// Generic response untuk pagination
export interface PaginatedResponse<T> {
  page: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
  data: T[];
}
