using login1.Application.Dtos;
using login1.Application.Services;
using login1.Domain.Interfaces;
using login1.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace login1.Api.Controllers;

[ApiController]
[Route("api/image")]
public class ImageController : ControllerBase
{
    private readonly CloudinaryService _cloudinaryService;
    private readonly IImageRepositorie _imageRepositorie;

    public ImageController(IImageRepositorie repositorie, CloudinaryService service)
    {
        _cloudinaryService = service;
        _imageRepositorie = repositorie;
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload([FromForm] ImageUploadRequest request)
    {
        if (request.File == null || request.File.Length == 0)
            return BadRequest("Archivo inválido");

        try
        {
            var result = await _cloudinaryService.UploadAsync(request.File);

            var image = new Image
            {
                Url = result.Url,
                PublicId = result.PublicId
            };

            await _imageRepositorie.CreateImage(image);

            return Ok(image);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error al subir archivo: {ex.Message}");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var image = await _imageRepositorie.GetIamge(id);
        if (image == null) return NotFound();

        await _cloudinaryService.DeleteAsync(image.PublicId);
        await _imageRepositorie.DeleteImage(image);

        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var imagenes = await _imageRepositorie.GetAllImages();
        return Ok(imagenes);
    }
    
    
}