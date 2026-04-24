using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Models
{
    [Table("Files")]
    public class FileEntity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [Column("file_name")]
        public string FileName { get; set; } = string.Empty;

        [Column("file_description")]
        public string? FileDescription { get; set; }

        [Required]
        [Column("file_path")]
        public string FilePath { get; set; } = string.Empty;

        [Required]
        [Column("file_size")]
        public double FileSize { get; set; } // dalam MB

        [Required]
        [Column("file_format")]
        public string FileFormat { get; set; } = string.Empty;
        
    }
}