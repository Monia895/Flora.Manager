using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NLog;

namespace FloraManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FilesController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<FilesController> _logger;

        private static readonly string[] AllowedTypes =
           ["image/jpeg", "image/png", "image/webp", "application/pdf"];
        private const long MaxBytes = 5 * 1024 * 1024;

        public FilesController(IWebHostEnvironment env, ILogger<FilesController> logger)
        {
            _env = env;
            _logger = logger;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Nie wybrano pliku.");

            if (file.Length > MaxBytes)
                return BadRequest("Plik przekracza limit 5 MB.");

            if (!AllowedTypes.Contains(file.ContentType))
                return BadRequest($"Niedozwolony typ pliku: {file.ContentType}.");

            var subfolder = file.ContentType.StartsWith("image/") ? "images" : "documents";
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", subfolder);
            Directory.CreateDirectory(uploadsFolder);

            var ext = Path.GetExtension(file.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            var url = $"/uploads/{subfolder}/{uniqueFileName}";
            _logger.LogInformation("Uploaded file: {Url}", url);

            return Ok(new { filePath = url });
        }
    }
}