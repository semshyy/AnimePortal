
using Microsoft.AspNetCore.Http;
using System.IO;
using System;
using System.Threading.Tasks;
namespace AnimePortal.Helper
{
    public static  class FileHelper
    {
        public static async Task<string> SaveFileAsync(this IFormFile file, string webRootPath)
        {
            string path = "/img/" + Guid.NewGuid() + Path.GetExtension(file.FileName);
            using FileStream fs = new(webRootPath  + path, FileMode.Create);
            await file.CopyToAsync(fs);
           return path;
        }
        public static async Task<string> SaveVideoAsync(this IFormFile file, string webRootPath)
        {
            string path = "/videos/" + Guid.NewGuid() + Path.GetExtension(file.FileName);
            using FileStream fs = new(webRootPath + path, FileMode.Create);
            await file.CopyToAsync(fs);
            return path;
        }
    }
}
