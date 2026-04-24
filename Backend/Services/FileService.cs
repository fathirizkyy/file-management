using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Data;
using Backend.DTOs;
using Backend.Helpers;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class FileService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public FileService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
         public async Task<FileResponseDto> UploadFileAsync(FileUploadDto dto)
        {
             if (dto.File == null || dto.File.Length == 0)
                throw new Exception("File tidak boleh kosong");

           
            if (dto.File.Length > 10 * 1024 * 1024)
                throw new Exception("Ukuran file maksimal 10MB");
                 var originalName = dto.File.FileName;
            var extension = FileHelper.GetFileExtension(originalName);
            var sizeMb = FileHelper.ConvertToMb(dto.File.Length);

         
            var uniqueFileName = FileHelper.GenerateUniqueFileName(originalName);

        
            var uploadPath = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var filePath = Path.Combine(uploadPath, uniqueFileName);
             using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.File.CopyToAsync(stream);
            }
             var fileEntity = new FileEntity
            {
                FileName = uniqueFileName,
                FileDescription = dto.FileDescription,
                FilePath = $"uploads/{uniqueFileName}",
                FileSize = sizeMb,
                FileFormat = extension
            };
             _context.Files.Add(fileEntity);
            await _context.SaveChangesAsync();
             return new FileResponseDto
             {
                  Id = fileEntity.Id,
                FileName = fileEntity.FileName,
                FileDescription = fileEntity.FileDescription,
                FilePath = fileEntity.FilePath,
                FileSize = fileEntity.FileSize,
                FileFormat = fileEntity.FileFormat
             };

        }
        public async Task<(byte[] fileBytes, string contentType, string fileName)> DownloadFileAsync(int id){
            var file = await _context.Files.FirstOrDefaultAsync(f => f.Id == id);
            if (file == null)
            throw new Exception("File tidak ditemukan");
              var fullPath = Path.Combine(_env.WebRootPath, file.FilePath);
            
            if (!File.Exists(fullPath))
            throw new Exception("File tidak ada di server");
        var fileBytes = await File.ReadAllBytesAsync(fullPath);
        var contentType = GetContentType(fullPath);
        return (fileBytes, contentType, file.FileName);
        }

        public async Task<bool>DeleteFileAsync(int id)
        {
             var file = await _context.Files.FirstOrDefaultAsync(x => x.Id == id);
             if (file == null)
             throw new Exception("File tidak ditemukan");
             var webRootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
             var fullPath = Path.Combine(webRootPath, file.FilePath);
             if (File.Exists(fullPath))
             {
                 File.Delete(fullPath);
             }

             _context.Files.Remove(file);
             await _context.SaveChangesAsync();
             return true;
        }
        public async Task<object> GetAllFilesAsync(int page, int pageSize, string? search)
        {
            var query = _context.Files.AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.FileName.Contains(search));
            }
            var totalItems = await query.CountAsync();
            var files = await query
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
            
            var result = files.Select(x => new FileResponseDto
            {
                Id = x.Id,
                FileName = x.FileName,
                FileDescription = x.FileDescription,
                FilePath = x.FilePath,
                FileSize = x.FileSize,
                FileFormat = x.FileFormat
            });
        return new{
        page,
        pageSize,
        totalItems,
        totalPages = (int)Math.Ceiling((double)totalItems / pageSize),
        data = result
        };
        }


        private string GetContentType(string path)
        {
            var types = new Dictionary<string, string>{
        { ".jpg", "image/jpeg" },
        { ".jpeg", "image/jpeg" },
        { ".png", "image/png" },
        { ".pdf", "application/pdf" },
        { ".txt", "text/plain" },
        { ".doc", "application/msword" },
        { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" }
        };

    var ext = Path.GetExtension(path).ToLowerInvariant();

    return types.ContainsKey(ext) ? types[ext] : "application/octet-stream";
    }

    }
    
}