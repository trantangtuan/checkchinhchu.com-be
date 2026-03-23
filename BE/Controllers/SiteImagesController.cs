using BE.Data;
using BE.DTOs;
using BE.Models;
using BE.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE.Controllers;

[ApiController]
[Route("api/images")]
public class SiteImagesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IHotelRepository _hotelRepository;
    private readonly IFakeReportRepository _fakeReportRepository;

    public SiteImagesController(
        AppDbContext context,
        IHotelRepository hotelRepository,
        IFakeReportRepository fakeReportRepository)
    {
        _context = context;
        _hotelRepository = hotelRepository;
        _fakeReportRepository = fakeReportRepository;
    }

    // POST: api/images/hotel/{hotelId} — Upload ảnh cho hotel (type=0)
    [HttpPost("hotel/{hotelId:guid}")]
    [Authorize]
    public async Task<ActionResult<SiteImageDto>> UploadForHotel(Guid hotelId, IFormFile file)
    {
        if (!await _hotelRepository.ExistsAsync(hotelId))
            return NotFound("Hotel not found");

        if (file == null || file.Length == 0)
            return BadRequest("File is required");

        var image = await CreateImageFromFile(file, ImageType.Partner);
        image.HotelId = hotelId;

        _context.SiteImages.Add(image);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = image.Id }, MapToDto(image));
    }

    // POST: api/images/fakereport/{fakeReportId} — Upload ảnh cho fake report (type=1)
    [HttpPost("fakereport/{fakeReportId:guid}")]
    public async Task<ActionResult<SiteImageDto>> UploadForFakeReport(Guid fakeReportId, IFormFile file)
    {
        if (!await _fakeReportRepository.ExistsAsync(fakeReportId))
            return NotFound("Fake report not found");

        if (file == null || file.Length == 0)
            return BadRequest("File is required");

        // Giới hạn tối đa 3 ảnh bằng chứng cho mỗi báo cáo
        var currentImageCount = await _context.SiteImages
            .CountAsync(i => i.FakeReportId == fakeReportId && i.Type == ImageType.FakeEvidence);
        if (currentImageCount >= 3)
            return BadRequest(new { message = "Mỗi báo cáo chỉ được tải lên tối đa 3 ảnh bằng chứng." });

        var image = await CreateImageFromFile(file, ImageType.FakeEvidence);
        image.FakeReportId = fakeReportId;

        _context.SiteImages.Add(image);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = image.Id }, MapToDto(image));
    }

    // GET: api/images/{id} — Tải ảnh (trả file binary)
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var image = await _context.SiteImages.FindAsync(id);
        if (image == null)
            return NotFound();

        return File(image.ImageData, image.ContentType, image.FileName);
    }

    // GET: api/images/{id}/info — Lấy thông tin ảnh (không kèm data)
    [HttpGet("{id:guid}/info")]
    public async Task<ActionResult<SiteImageDto>> GetInfo(Guid id)
    {
        var image = await _context.SiteImages.FindAsync(id);
        if (image == null)
            return NotFound();

        return Ok(MapToDto(image));
    }

    // GET: api/images/hotel/{hotelId} — Lấy danh sách ảnh của hotel
    [HttpGet("hotel/{hotelId:guid}")]
    public async Task<ActionResult<IEnumerable<SiteImageDto>>> GetByHotel(Guid hotelId)
    {
        var images = await _context.SiteImages
            .Where(i => i.HotelId == hotelId && i.Type == ImageType.Partner)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return Ok(images.Select(MapToDto));
    }

    // GET: api/images/fakereport/{fakeReportId} — Lấy danh sách ảnh của fake report
    [HttpGet("fakereport/{fakeReportId:guid}")]
    public async Task<ActionResult<IEnumerable<SiteImageDto>>> GetByFakeReport(Guid fakeReportId)
    {
        var images = await _context.SiteImages
            .Where(i => i.FakeReportId == fakeReportId && i.Type == ImageType.FakeEvidence)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return Ok(images.Select(MapToDto));
    }

    // DELETE: api/images/{id} — Xóa ảnh
    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        var image = await _context.SiteImages.FindAsync(id);
        if (image == null)
            return NotFound();

        _context.SiteImages.Remove(image);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // ===== Helpers =====
    private static async Task<SiteImage> CreateImageFromFile(IFormFile file, ImageType type)
    {
        using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);

        return new SiteImage
        {
            Id = Guid.NewGuid(),
            ImageData = memoryStream.ToArray(),
            FileName = file.FileName,
            ContentType = file.ContentType,
            Type = type,
            CreatedAt = DateTime.Now
        };
    }

    private static SiteImageDto MapToDto(SiteImage image) => new()
    {
        Id = image.Id,
        FileName = image.FileName,
        ContentType = image.ContentType,
        Type = image.Type.ToString(),
        CreatedAt = image.CreatedAt
    };
}
