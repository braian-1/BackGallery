using Microsoft.AspNetCore.Http;

namespace login1.Application.Dtos;

public class ImageUploadRequest
{
    public IFormFile? File { get; set; }
}