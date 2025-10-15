using Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace Application.Dto;

public class VideoUploadRequest
{
    // public VideoMetadata Metadata { get; set; }
    public IFormFile ArchivoVideo { get; set; }
}