using login.Infrastructure.Data;
using login1.Domain.Interfaces;
using login1.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace login1.Infrastructure.Repositories;

public class ImageRepositorie : IImageRepositorie
{
    private readonly AppDbContext _context;
    public ImageRepositorie(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Image>> GetAllImages()
    {
        return await _context.Images.ToListAsync();
    }

    public async Task<Image> GetIamge(int id)
    {
        return await _context.Images.FindAsync(id);
    }

    public async Task<Image> GetIamge()
    {
        throw new NotImplementedException();
    }

    public async Task CreateImage(Image image)
    {
        _context.Images.Add(image);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteImage(Image image)
    {
        _context.Images.Remove(image);
        await _context.SaveChangesAsync();
    }
}