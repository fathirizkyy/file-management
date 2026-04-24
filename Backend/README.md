# 📁 File Management API

REST API sederhana untuk mengelola file (upload, download, delete, dan list file) menggunakan **ASP.NET Core** dan **MySQL**.

---

## 🚀 Tech Stackjj

- ASP.NET Core Web API
- Entity Framework Core
- MySQL
- IFormFile (Upload File)
- Pagination & Search

---

## 🗄️ Database

- **Database Name:** `file_management_db`
- **Table:** `files`

### Struktur Tabel

| Column           | Type    | Description                    |
|------------------|--------|--------------------------------|
| id               | int    | Primary Key                   |
| file_name        | string | Nama file                     |
| file_description | string | Deskripsi file                |
| file_path        | string | Path file di server           |
| file_size        | double | Ukuran file dalam MB          |
| file_format      | string | Format file (.jpg, .pdf, dll) |

---

## 📂 Project Structure

```
Backend/
│
├── Controllers/
│   └── FilesController.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── Models/
│   └── FileEntity.cs
│
├── DTOs/
│   ├── FileUploadDto.cs
│   └── FileResponseDto.cs
│
├── Services/
│   └── FileService.cs
│
├── Helpers/
│   └── FileHelper.cs
│
├── wwwroot/
│   └── uploads/
│
├── appsettings.json
├── Program.cs
└── FileManagementApi.csproj
```

---

## 📦 Model

### FileEntity

```csharp
public class FileEntity
{
    public int Id { get; set; }
    public string FileName { get; set; }
    public string? FileDescription { get; set; }
    public string FilePath { get; set; }
    public double FileSize { get; set; } // dalam MB
    public string FileFormat { get; set; }
}
```

---

## 📌 API Endpoints

### Upload File

POST /api/files/upload

### Download File

GET /api/files/download/{id}

### Delete File

DELETE /api/files/{id}

### Get All Files

GET /api/files?page=1&pageSize=5&search=jpg

---

## ⚙️ Setup

```bash
git clone <your-repo-url>
cd Backend
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

---

## 📁 Storage

- File disimpan di: `wwwroot/uploads/`
- Path di database: `uploads/nama_file.ext`
