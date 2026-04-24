using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.DTOs
{
    public class FileUploadDto
    {
         [Required]
        public IFormFile File { get; set; } = null!;

        public string? FileDescription { get; set; }
    }
}