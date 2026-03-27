using BE.DTOs;
using BE.Helpers;
using BE.Models;
using BE.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelsController : ControllerBase
{
    private readonly IHotelRepository _hotelRepository;

    public HotelsController(IHotelRepository hotelRepository)
    {
        _hotelRepository = hotelRepository;
    }

    // GET: api/hotels
    [HttpGet]
    public async Task<ActionResult<IEnumerable<HotelDto>>> GetAll()
    {
        var hotels = await _hotelRepository.GetAllWithImagesAsync();
        return Ok(hotels.Select(MapToDto));
    }

    // GET: api/hotels/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<HotelDto>> GetById(Guid id)
    {
        var hotel = await _hotelRepository.GetByIdWithDetailsAsync(id);
        if (hotel == null)
            return NotFound();

        return Ok(MapToDto(hotel));
    }

    // GET: api/hotels/slug/khach-san-abc
    [HttpGet("slug/{slug}")]
    public async Task<ActionResult<HotelDto>> GetBySlug(string slug)
    {
        var hotel = await _hotelRepository.GetBySlugAsync(slug);
        if (hotel == null)
            return NotFound();

        return Ok(MapToDto(hotel));
    }

    // GET: api/hotels/search?q=keyword
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<HotelDto>>> Search([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return Ok(Enumerable.Empty<HotelDto>());

        var hotels = await _hotelRepository.SearchAsync(q);
        return Ok(hotels.Select(MapToDto));
    }

    // GET: api/hotels/featured?count=10
    [HttpGet("featured")]
    public async Task<ActionResult<IEnumerable<HotelDto>>> GetFeatured([FromQuery] int count = 10)
    {
        var hotels = await _hotelRepository.GetFeaturedAsync(count);
        return Ok(hotels.Select(MapToDto));
    }

    // POST: api/hotels
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<HotelDto>> Create(CreateHotelDto dto)
    {
        var hotel = new Hotel
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Slug = SlugHelper.GenerateSlug(dto.Name),
            Phone = dto.Phone,
            ZaloPhone = dto.ZaloPhone,
            FacebookUrl = dto.FacebookUrl,
            OtherLink = dto.OtherLink,
            Email = dto.Email,
            Description = dto.Description,
            Address = dto.Address,
            StarRating = dto.StarRating,
            CreatedAt = DateTime.Now
        };

        await _hotelRepository.AddAsync(hotel);

        var created = await _hotelRepository.GetByIdWithDetailsAsync(hotel.Id);
        return CreatedAtAction(nameof(GetById), new { id = hotel.Id }, MapToDto(created!));
    }

    // PUT: api/hotels/{id}
    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Update(Guid id, UpdateHotelDto dto)
    {
        var hotel = await _hotelRepository.GetByIdAsync(id);
        if (hotel == null)
            return NotFound();

        hotel.Name = dto.Name;
        hotel.Slug = SlugHelper.GenerateSlug(dto.Name);
        hotel.Phone = dto.Phone;
        hotel.ZaloPhone = dto.ZaloPhone;
        hotel.FacebookUrl = dto.FacebookUrl;
        hotel.OtherLink = dto.OtherLink;
        hotel.Email = dto.Email;
        hotel.Description = dto.Description;
        hotel.Address = dto.Address;
        hotel.StarRating = dto.StarRating;
        hotel.UpdatedAt = DateTime.Now;

        await _hotelRepository.UpdateAsync(hotel);
        return NoContent();
    }

    // DELETE: api/hotels/{id}
    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        var hotel = await _hotelRepository.GetByIdAsync(id);
        if (hotel == null)
            return NotFound();

        await _hotelRepository.DeleteAsync(hotel);
        return NoContent();
    }

    // ===== Mapping =====
    private static HotelDto MapToDto(Hotel hotel) => new()
    {
        Id = hotel.Id,
        Name = hotel.Name,
        Slug = hotel.Slug,
        Phone = hotel.Phone,
        ZaloPhone = hotel.ZaloPhone,
        FacebookUrl = hotel.FacebookUrl,
        OtherLink = hotel.OtherLink,
        Email = hotel.Email,
        Description = hotel.Description,
        Address = hotel.Address,
        StarRating = hotel.StarRating,
        CreatedAt = hotel.CreatedAt,
        Images = hotel.Images?.Select(i => new SiteImageDto
        {
            Id = i.Id,
            FileName = i.FileName,
            ContentType = i.ContentType,
            Type = i.Type.ToString(),
            CreatedAt = i.CreatedAt
        }).ToList() ?? new()
    };
}
