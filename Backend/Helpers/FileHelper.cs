using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Helpers
{
    public class FileHelper
    {
         public static string GetFileExtension(string fileName)
        {
            return Path.GetExtension(fileName);
        }

  
        public static double ConvertToMb(long bytes)
        {
            return Math.Round(bytes / 1024.0 / 1024.0, 2);
        }

        public static string GenerateUniqueFileName(string originalName)
        {
            var extension = Path.GetExtension(originalName);
            return $"{Guid.NewGuid()}{extension}";
        }
    }
}