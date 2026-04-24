import { Component, OnInit } from '@angular/core';
import { FileService } from '../../services/file.service';
import { FileModel, PaginatedResponse } from '../../models/file';
import { MatFormField, MatLabel } from '@angular/material/input';
import { MatCardModule } from '@angular/material/card';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatButtonModule } from '@angular/material/button';
import { NgFor, NgIf } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatIcon } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-dashboard',
  imports: [
    MatFormField,
    MatCardModule,
    MatButtonModule,
    MatPaginatorModule,
    MatTableModule,
    NgIf,
    NgFor,
    MatLabel,
    FormsModule,
    MatIcon,
    MatProgressSpinnerModule,
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit {
  files: FileModel[] = [];
  displayedColumns: string[] = [
    'fileName',
    'fileDescription',
    'fileSize',
    'fileFormat',
    'actions',
  ];
  // pagination
  page: number = 1;
  pageSize: number = 5;
  totalItems: number = 0;
  totalPages: number = 0;

  // search
  searchTerm: string = '';

  // dashboard stats
  totalFiles: number = 0;
  totalSize: number = 0; // dalam bytes
  topFormat: string = '-';

  // loading state (best practice)
  isLoading: boolean = false;
  constructor(private fileService: FileService) {}
  ngOnInit(): void {
    this.loadFiles();
  }
  loadFiles() {
    this.isLoading = true;

    const request$ = this.searchTerm
      ? this.fileService.getBySearchFileName(
          this.searchTerm,
          this.page,
          this.pageSize,
        )
      : this.fileService.getAllFiles(this.page, this.pageSize);

    request$.subscribe({
      next: (res: PaginatedResponse<FileModel>) => {
        this.files = res.data;
        this.page = res.page;
        this.pageSize = res.pageSize;
        this.totalItems = res.totalItems;
        this.totalPages = res.totalPages;

        this.calculateStats(res.data);
      },
      error: (err) => {
        console.error('Error load files:', err);
      },
      complete: () => {
        this.isLoading = false;
      },
    });
  }

  onSearch() {
    this.page = 1; // reset ke page 1 saat search
    this.loadFiles();
  }
  onPageChange(newPage: number) {
    this.page = newPage;
    this.loadFiles();
  }
  calculateStats(files: FileModel[]) {
    this.totalFiles = this.totalItems;

    this.totalSize = files.reduce((sum, file) => sum + file.fileSize, 0);

    const formatCount: { [key: string]: number } = {};

    files.forEach((file) => {
      formatCount[file.fileFormat] = (formatCount[file.fileFormat] || 0) + 1;
    });

    this.topFormat =
      Object.keys(formatCount).length > 0
        ? Object.keys(formatCount).reduce((a, b) =>
            formatCount[a] > formatCount[b] ? a : b,
          )
        : '-';
  }
  onDownload(file: FileModel) {
    this.fileService.getDownloadFile(file.id).subscribe({
      next: (res) => {
        const blob = res.body!;
        const url = window.URL.createObjectURL(blob);

        const a = document.createElement('a');
        a.href = url;
        a.download = file.fileName;
        a.click();

        window.URL.revokeObjectURL(url);
      },
      error: (err) => {
        console.error('Download error:', err);
      },
    });
  }
  onDelete(fileId: number) {
    const confirmDelete = confirm('Yakin mau hapus file ini?');

    if (!confirmDelete) return;

    this.fileService.deleteFile(fileId).subscribe({
      next: () => {
        this.loadFiles();
      },
      error: (err) => {
        console.error('Delete error:', err);
      },
    });
  }

  formatSizeMB(size: number): string {
    return `${size.toFixed(2)} MB`;
  }
}
