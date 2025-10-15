using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

[Route("api/[controller]")]
[ApiController]
public class CoursesController : ControllerBase
{
    [HttpPost("upload")]

    public async Task<IActionResult> UploadVideo([FromForm] IFormFile archivo)
    {

        using (var videoStream = archivo.OpenReadStream())
        {

            var rutaDestino = Path.Combine(Directory.GetCurrentDirectory(), "videos", archivo.FileName);
            using (var fileStream = new FileStream(rutaDestino, FileMode.Create))
            {
                await videoStream.CopyToAsync(fileStream);
            }
        }

        return Ok(new { Mensaje = $"Video '{archivo.FileName}' subido con éxito." });
    }
}