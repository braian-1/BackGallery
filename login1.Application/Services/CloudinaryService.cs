using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace login1.Application.Services;

public class CloudinaryService
{
    private readonly CloudinaryDotNet.Cloudinary _cloudinary;

    public CloudinaryService(IConfiguration config)
    {
        var cloudName = config["Cloudinary:CloudName"];
        var apiKey = config["Cloudinary:ApiKey"];
        var apiSecret = config["Cloudinary:ApiSecret"];

        if (string.IsNullOrWhiteSpace(cloudName) || string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(apiSecret))
            throw new Exception("Cloudinary no está configurado correctamente en appsettings.json");

        var account = new Account(cloudName, apiKey, apiSecret);
        _cloudinary = new CloudinaryDotNet.Cloudinary(account);
    }

    public async Task<(string Url, string PublicId)> UploadAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new Exception("Archivo inválido");

        var extension = Path.GetExtension(file.FileName).ToLower();
        var isVideo = extension == ".mp4" || extension == ".mov";
        var isPdf = extension == ".pdf";

        using var stream = file.OpenReadStream();

        RawUploadResult? resultRaw = null;
        UploadResult? resultImg = null;
        VideoUploadResult? resultVideo = null;

        if (isVideo)
        {
            resultVideo = await _cloudinary.UploadAsync(new VideoUploadParams
            {
                File = new FileDescription(file.FileName, stream)
            });

            if (resultVideo.Error != null)
                throw new Exception(resultVideo.Error.Message);

            return (resultVideo.SecureUrl.ToString(), resultVideo.PublicId);
        }
        else if (isPdf)
        {
            resultRaw = await _cloudinary.UploadAsync(new RawUploadParams
            {
                File = new FileDescription(file.FileName, stream)
            });

            if (resultRaw.Error != null)
                throw new Exception(resultRaw.Error.Message);

            return (resultRaw.SecureUrl.ToString(), resultRaw.PublicId);
        }
        else
        {
            resultImg = await _cloudinary.UploadAsync(new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream)
            });

            if (resultImg.Error != null)
                throw new Exception(resultImg.Error.Message);

            return (resultImg.SecureUrl.ToString(), resultImg.PublicId);
        }
    }


    public async Task DeleteAsync(string publicId)
    {
        if (string.IsNullOrWhiteSpace(publicId))
            throw new Exception("PublicId inválido");

        await _cloudinary.DestroyAsync(new DeletionParams(publicId));
    }
}
