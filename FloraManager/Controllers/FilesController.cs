using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FloraManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Tylko zalogowani mogą wgrywać zdjęcia
    public class FilesController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;

        // IWebHostEnvironment pozwala nam sprawdzić, gdzie na dysku leży folder wwwroot
        public FilesController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            // Sprawdzamy, czy plik w ogóle dotarł
            if (file == null || file.Length == 0)
            {
                return BadRequest("Nie wybrano pliku.");
            }

            // Tworzymy ścieżkę do folderu wwwroot/images (tam będą leżeć zdjęcia)
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "images");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Generujemy unikalną nazwę pliku, żeby np. dwa zdjęcia "monstera.jpg" się nie nadpisały
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Zapisujemy fizyczny plik na dysku twardym
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Zwracamy JavaScriptowi adres URL nowego zdjęcia, żeby mógł go zapisać w bazie
            return Ok(new { filePath = "/images/" + uniqueFileName });
        }
    }
}