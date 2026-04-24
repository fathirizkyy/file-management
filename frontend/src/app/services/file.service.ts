import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import {
  FileModel,
  PaginatedResponse,
  UploadFileRequest,
} from '../models/file';

@Injectable({
  providedIn: 'root',
})
export class FileService {
  private baseUrl = 'http://localhost:5106/api/files';

  constructor(private http: HttpClient) {}
  getAllFiles(page: number, pageSize: number) {
    return this.http.get<PaginatedResponse<FileModel>>(
      `${this.baseUrl}?page=${page}&pageSize=${pageSize}`,
    );
  }

  getBySearchFileName(fileName: string, page: number, pageSize: number) {
    return this.http.get<PaginatedResponse<FileModel>>(
      `${this.baseUrl}?page=${page}&pageSize=${pageSize}&search=${fileName}`,
    );
  }

  postUploadFile(request: UploadFileRequest) {
    const formData = new FormData();
    formData.append('file', request.file);
    formData.append('fileDescription', request.fileDescription);

    return this.http.post(`${this.baseUrl}/upload`, formData);
  }
  getDownloadFile(fileId: number) {
    return this.http.get(`${this.baseUrl}/download/${fileId}`, {
      responseType: 'blob',
      observe: 'response',
    });
  }
  deleteFile(fileId: number) {
    return this.http.delete(`${this.baseUrl}/${fileId}`);
  }
}
