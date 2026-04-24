using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.DTOs
{
    public class FileResponseDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string? FileDescription { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public double FileSize { get; set; }
        public string FileFormat { get; set; } = string.Empty;
    }
}