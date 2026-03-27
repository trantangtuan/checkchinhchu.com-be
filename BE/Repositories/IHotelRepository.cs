using BE.Models;

namespace BE.Repositories;

public interface IHotelRepository : IRepository<Hotel>
{
    Task<IEnumerable<Hotel>> SearchAsync(string keyword);
    Task<Hotel?> GetBySlugAsync(string slug);
    Task<IEnumerable<Hotel>> GetFeaturedAsync(int count = 10);
    Task<Hotel?> GetByIdWithDetailsAsync(Guid id);
    Task<IEnumerable<Hotel>> GetAllWithImagesAsync();
}
