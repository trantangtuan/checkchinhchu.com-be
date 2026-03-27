using BE.Data;
using BE.Models;
using Microsoft.EntityFrameworkCore;

namespace BE.Repositories;

public class HotelRepository : Repository<Hotel>, IHotelRepository
{
    public HotelRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Hotel>> SearchAsync(string keyword)
    {
        var normalizedKeyword = keyword.Trim().ToLower();

        return await _dbSet
            .Include(h => h.Images)
            .Where(h => h.Name.ToLower().Contains(normalizedKeyword)
                || (h.Address != null && h.Address.ToLower().Contains(normalizedKeyword))
                || (h.Phone != null && h.Phone.Contains(normalizedKeyword)))
            .OrderBy(h => h.Name)
            .ToListAsync();
    }

    public async Task<Hotel?> GetBySlugAsync(string slug)
    {
        return await _dbSet
            .Include(h => h.Images)
            .FirstOrDefaultAsync(h => h.Slug == slug);
    }

    public async Task<IEnumerable<Hotel>> GetFeaturedAsync(int count = 10)
    {
        return await _dbSet
            .Include(h => h.Images)
            .OrderByDescending(h => h.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<Hotel?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(h => h.Images)
            .FirstOrDefaultAsync(h => h.Id == id);
    }

    public async Task<IEnumerable<Hotel>> GetAllWithImagesAsync()
    {
        return await _dbSet
            .Include(h => h.Images)
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync();
    }
}
