using login1.Domain.Models;

namespace login1.Domain.Interfaces;

public interface IImageRepositorie
{
    public Task<IEnumerable<Image>> GetAllImages();
    public Task<Image> GetIamge(int id);
    public Task CreateImage(Image image);
    public Task DeleteImage(Image image);
}