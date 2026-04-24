# 📁 File Management System (Fullstack)

Aplikasi fullstack untuk mengelola file (upload, download, delete, dan search) dengan arsitektur REST API.  
Dibangun menggunakan **ASP.NET Core Web API** sebagai backend dan **Angular** sebagai frontend.

---

## 🚀 Tech Stack

### Backend

- ASP.NET Core Web API
- Entity Framework Core
- MySQL

### Frontend

- Angular 19
- Angular Material

### Others

- RESTful API
- Pagination & Search
- File Upload (Max 10MB)

---

## 📂 Project Structure

```
.
├── Backend/
│   ├── Controllers/
│   ├── Services/
│   ├── Models/
│   ├── Data/
|   ├── DTOs/
|   ├── wwwroot/
|   ├── Helpers/
│   └── Program.cs
│
├── Frontend/
│   ├── src/app/
│   │   ├── pages/
│   │   ├── components/
│   │   ├── services/
│   │   └── models/
│   └── angular.json
```

---

## ⚙️ Installation & Setup

### 1. Clone Repository

```
git clone https://github.com/fathirizkyy/file-management.git
cd file-management
```

---

### 2. Backend Setup

```
cd Backend
```

#### Konfigurasi Database

Edit file `appsettings.json`:

```
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;database=file_management_db;user=root;password=yourpassword;"
}
```

#### Migration & Run

```
dotnet ef database update
dotnet run
```

Backend berjalan di:

```
http://localhost:5000
```

---

### 3. Frontend Setup

```
cd Frontend
npm install
ng serve
```

Frontend berjalan di:

```
http://localhost:4200
```

---

## 🔗 API Endpoints

| Method | Endpoint                       | Description    |
| ------ | ------------------------------ | -------------- |
| GET    | `/api/files?page=1&pageSize=5` | Get all files  |
| GET    | `/api/files/{id}`              | Get file by ID |
| POST   | `/api/files/upload`            | Upload file    |
| DELETE | `/api/files/{id}`              | Delete file    |

---

## 📸 Screenshots

### Dashboard

![Dashboard sebelum tambah data](docs/dashboard_sebelum_upload.png)

![Dashboard sesudah tambah data](docs/dashborad_sesudah_upload.png)

### Upload Page

![Upload](docs/upload_data.png)

---

## ✨ Features

- Upload file (maksimal 10MB)
- Download file
- Delete file
- Search file berdasarkan nama
- Pagination
- Dashboard summary

---

## 🧠 Future Improvements

- JWT Authentication
- Role-based access control
- Cloud storage (AWS S3)
- Unit testing

---

## 👤 Author

Nanda Fathi Rizky  
Backend / Fullstack Developer
