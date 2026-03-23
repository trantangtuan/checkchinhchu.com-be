namespace BE.Models;

public class Hotel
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
    public DateTime? UpdatedAt { get; set; }

    // Navigation property
    public ICollection<SiteImage> Images { get; set; } = new List<SiteImage>();
}
