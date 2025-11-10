using Microsoft.AspNetCore.Mvc;

namespace TareasBlazor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UploadController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public UploadController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpPost]
        public async Task<IActionResult> Post(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("No se subió ningún archivo.");

                // Asegurar que wwwroot exista
                var wwwroot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                if (!Directory.Exists(wwwroot))
                    Directory.CreateDirectory(wwwroot);

                // Crear carpeta /uploads si no existe
                var uploads = Path.Combine(wwwroot, "uploads");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);

                // Generar ruta final del archivo
                var filePath = Path.Combine(uploads, file.FileName);

                // Guardar archivo
                await using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Generar URL relativa para el frontend
                var url = $"/uploads/{file.FileName}";
                Console.WriteLine($"✅ Archivo subido correctamente: {file.FileName}");

                return Ok(new { url });
            }
            catch (Exception ex)
            {
                // Evita que el servidor se cierre si ocurre un error
                Console.WriteLine($"❌ Error al subir archivo: {ex.Message}");
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
    }
}

