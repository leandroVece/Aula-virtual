using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Application.Dto;

[Route("api/[controller]")]
[ApiController]
public class VideosController : ControllerBase
{

    private readonly IWebHostEnvironment _hostingEnvironment;
    private const string VideoFolderName = "videos_storage";
    public VideosController(IWebHostEnvironment webHostEnvironment)
    {
        _hostingEnvironment = webHostEnvironment;
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")] // Explícitamente indica que espera un formulario de datos
    [DisableRequestSizeLimit] // Deshabilitar el límite global
    // Establecer un límite alto específico(500 MB en bytes)
    // Usar la notación L para un long literal
    [RequestSizeLimit(524288000)]
    public async Task<IActionResult> UploadVideo([FromForm] VideoUploadRequest request)
    {

        // var metadata = request.Metadata;
        var file = request.ArchivoVideo;

        if (file == null || file.Length == 0)
        {
            return BadRequest("Se requiere el archivo de video.");
        }
        var name = Guid.NewGuid();
        var fileName = $"{name}.mp4";
        var folderPath = Path.Combine(_hostingEnvironment.WebRootPath, VideoFolderName);
        var filePath = Path.Combine(folderPath, fileName);


        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return Ok(new { PublicUrl = $"/{VideoFolderName}/{fileName}" });

        // 2. PROCESAMIENTO/OPTIMIZACIÓN (Llamada a servicio externo o librería)
        // Por ejemplo, aquí llamarías a un servicio para:
        //    a) Obtener la duración (DuracionSegundos)
        //    b) Generar un thumbnail
        //    c) Convetir y optimizar (ver Sección 2)

        // 3. Guardar metadatos en DB y mover/guardar archivo final.
        // ... (Tu lógica de guardar en la DB y almacenamiento en la nube/disco) ...

        // System.IO.File.Delete(rutaTemporal); // Limpiar archivo temporal

        // return Ok(new { Mensaje = $"Video '{file.FileName}' subido y en proceso." });
    }


    [HttpGet("{id}/stream")]
    public IActionResult StreamVideo(Guid id)
    {
        // ... (Tu lógica de seguridad: ¿puede este usuario ver el video con este ID?) ...

        var fileName = $"{id}.mp4";
        var folderPath = Path.Combine(_hostingEnvironment.WebRootPath, VideoFolderName);
        var filePath = Path.Combine(folderPath, fileName);

        if (!System.IO.File.Exists(filePath))
        {
            return NotFound();
        }

        // Usar File() es una forma corta de retornar FileStreamResult
        return File(System.IO.File.OpenRead(filePath), "video/mp4");
    }
}