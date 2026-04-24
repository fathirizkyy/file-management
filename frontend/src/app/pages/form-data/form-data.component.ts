import { Component } from '@angular/core';
import { FileService } from '../../services/file.service';
import { UploadFileRequest } from '../../models/file';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-form-data',
  imports: [
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatInputModule,
    CommonModule,
  ],
  templateUrl: './form-data.component.html',
  styleUrl: './form-data.component.scss',
})
export class FormDataComponent {
  selectedFile: File | null = null;
  fileDescription: string = '';
  isLoading: boolean = false;
  message: string = '';
  constructor(private fileService: FileService) {}
  onFileSelected(event: Event) {
    const target = event.target as HTMLInputElement;
    if (target.files && target.files.length > 0) {
      this.selectedFile = target.files[0];
    }
  }

  onSubmit() {
    if (!this.selectedFile) {
      this.message = 'File harus dipilih!';
      return;
    }

    const request: UploadFileRequest = {
      file: this.selectedFile,
      fileDescription: this.fileDescription,
    };
    this.isLoading = true;
    this.message = '';
    this.fileService.postUploadFile(request).subscribe({
      next: () => {
        this.message = 'Upload berhasil!';
        this.resetForm();
      },
      error: () => {
        this.message = 'Upload gagal!';
      },
      complete: () => {
        this.isLoading = false;
      },
    });
  }
  resetForm() {
    this.selectedFile = null;
    this.fileDescription = '';
  }
}
