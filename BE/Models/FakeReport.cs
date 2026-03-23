namespace BE.Models;

public class FakeReport
{
    public Guid Id { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string FakeLink { get; set; } = string.Empty;
    public string FakePhone { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // Navigation property
    public ICollection<SiteImage> Images { get; set; } = new List<SiteImage>();
}
