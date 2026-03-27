namespace BE.DTOs;

// ===== Hotel DTOs =====

public class HotelDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? ZaloPhone { get; set; }
    public string? FacebookUrl { get; set; }
    public string? OtherLink { get; set; }
    public string? Email { get; set; }
    public string? Description { get; set; }
    public string? Address { get; set; }
    public int? StarRating { get; set; }

    public DateTime CreatedAt { get; set; }
    public List<SiteImageDto> Images { get; set; } = new();
}

public class CreateHotelDto
{
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? ZaloPhone { get; set; }
    public string? FacebookUrl { get; set; }
    public string? OtherLink { get; set; }
    public string? Email { get; set; }
    public string? Description { get; set; }
    public string? Address { get; set; }
    public int? StarRating { get; set; }
}

public class UpdateHotelDto
{
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? ZaloPhone { get; set; }
    public string? FacebookUrl { get; set; }
    public string? OtherLink { get; set; }
    public string? Email { get; set; }
    public string? Description { get; set; }
    public string? Address { get; set; }
    public int? StarRating { get; set; }
}

// ===== SiteImage DTOs =====

public class SiteImageDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

// ===== FakeReport DTOs =====

public class FakeReportDto
{
    public Guid Id { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string FakeLink { get; set; } = string.Empty;
    public string FakePhone { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsApproved { get; set; }
    public List<SiteImageDto> Images { get; set; } = new();
}

public class CreateFakeReportDto
{
    public string HotelName { get; set; } = string.Empty;
    public string FakeLink { get; set; } = string.Empty;
    public string FakePhone { get; set; } = string.Empty;
    public string? RecaptchaToken { get; set; }
}
