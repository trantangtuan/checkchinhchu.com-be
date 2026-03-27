using BE.Data;
using BE.DTOs;
using BE.Models;
using BE.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FakeReportsController : ControllerBase
{
    private readonly IFakeReportRepository _reportRepository;
    private readonly AppDbContext _context;
    private readonly BE.Services.RecaptchaService _recaptchaService;

    public FakeReportsController(
        IFakeReportRepository reportRepository,
        AppDbContext context,
        BE.Services.RecaptchaService recaptchaService)
    {
        _reportRepository = reportRepository;
        _context = context;
        _recaptchaService = recaptchaService;
    }

    // GET: api/fakereports?page=1&pageSize=10 — Public: phân trang reports đã duyệt
    [HttpGet]
    public async Task<ActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 50) pageSize = 50;

        var query = _context.FakeReports
            .Include(r => r.Images)
            .Where(r => r.IsApproved)
            .OrderByDescending(r => r.CreatedAt);

        var totalCount = await query.CountAsync();
        var reports = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            items = reports.Select(MapToDto),
            totalCount,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        });
    }

    // GET: api/fakereports/all — Admin: trả về tất cả reports
    [HttpGet("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<FakeReportDto>>> GetAllForAdmin()
    {
        var reports = await _reportRepository.GetRecentAsync(50);
        return Ok(reports.Select(MapToDto));
    }

    // GET: api/fakereports/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FakeReportDto>> GetById(Guid id)
    {
        var report = await _reportRepository.GetByIdAsync(id);
        if (report == null)
            return NotFound();

        return Ok(MapToDto(report));
    }

    // GET: api/fakereports/search?q=... — Tìm kiếm báo cáo đã duyệt
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<FakeReportDto>>> Search([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return Ok(Array.Empty<FakeReportDto>());

        var keyword = q.Trim().ToLower();

        var results = await _context.FakeReports
            .Include(r => r.Images)
            .Where(r => r.IsApproved &&
                (r.HotelName.ToLower().Contains(keyword) ||
                 r.FakeLink.ToLower().Contains(keyword) ||
                 r.FakePhone.ToLower().Contains(keyword)))
            .OrderByDescending(r => r.CreatedAt)
            .Take(50)
            .ToListAsync();

        return Ok(results.Select(MapToDto));
    }

    // GET: api/fakereports/check-link?url=... — Kiểm tra link có phải link thật không
    [HttpGet("check-link")]
    public async Task<ActionResult> CheckLink([FromQuery] string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return Ok(new { isRealLink = false });

        var normalizedUrl = url.Trim().ToLower();

        var matchedHotel = await _context.Hotels
            .Where(h =>
                (h.FacebookUrl != null && h.FacebookUrl.ToLower().Contains(normalizedUrl)) ||
                (h.OtherLink != null && h.OtherLink.ToLower().Contains(normalizedUrl)) ||
                normalizedUrl.Contains(h.Slug))
            .Select(h => h.Name)
            .FirstOrDefaultAsync();

        if (matchedHotel != null)
        {
            return Ok(new
            {
                isRealLink = true,
                hotelName = matchedHotel,
                message = $"Link này thuộc về khách sạn \"{matchedHotel}\" đã được xác minh. Đây KHÔNG phải link giả mạo."
            });
        }

        return Ok(new { isRealLink = false });
    }

    // POST: api/fakereports
    [HttpPost]
    public async Task<ActionResult<FakeReportDto>> Create(CreateFakeReportDto dto)
    {
        // Xác minh reCAPTCHA
        var (captchaSuccess, captchaError) = await _recaptchaService.VerifyAsync(dto.RecaptchaToken);
        if (!captchaSuccess)
            return BadRequest(new { message = captchaError });

        // Server-side validation: kiểm tra link có phải link thật không
        var normalizedUrl = dto.FakeLink.Trim().ToLower();
        var isRealLink = await _context.Hotels.AnyAsync(h =>
            (h.FacebookUrl != null && h.FacebookUrl.ToLower().Contains(normalizedUrl)) ||
            (h.OtherLink != null && h.OtherLink.ToLower().Contains(normalizedUrl)));

        if (isRealLink)
        {
            return BadRequest(new { message = "Link này thuộc về khách sạn đã được xác minh. Không thể báo cáo link chính hãng." });
        }

        var report = new FakeReport
        {
            Id = Guid.NewGuid(),
            HotelName = dto.HotelName,
            FakeLink = dto.FakeLink,
            FakePhone = dto.FakePhone,
            CreatedAt = DateTime.Now
        };

        await _reportRepository.AddAsync(report);
        return CreatedAtAction(nameof(GetById), new { id = report.Id }, MapToDto(report));
    }

    // PUT: api/fakereports/{id}/approve — Toggle duyệt báo cáo
    [HttpPut("{id:guid}/approve")]
    [Authorize]
    public async Task<IActionResult> ToggleApprove(Guid id)
    {
        var report = await _reportRepository.GetByIdAsync(id);
        if (report == null)
            return NotFound();

        report.IsApproved = !report.IsApproved;
        await _context.SaveChangesAsync();
        return Ok(MapToDto(report));
    }

    // DELETE: api/fakereports/{id}
    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        var report = await _reportRepository.GetByIdAsync(id);
        if (report == null)
            return NotFound();

        await _reportRepository.DeleteAsync(report);
        return NoContent();
    }

    // ===== Mapping =====
    private static FakeReportDto MapToDto(FakeReport report) => new()
    {
        Id = report.Id,
        HotelName = report.HotelName,
        FakeLink = report.FakeLink,
        FakePhone = report.FakePhone,
        CreatedAt = report.CreatedAt,
        IsApproved = report.IsApproved,
        Images = report.Images?.Select(i => new SiteImageDto
        {
            Id = i.Id,
            FileName = i.FileName,
            ContentType = i.ContentType,
            Type = i.Type.ToString(),
            CreatedAt = i.CreatedAt
        }).ToList() ?? new()
    };
}
