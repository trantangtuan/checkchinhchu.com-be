namespace BE.Models;

public class SiteImage
{
    public Guid Id { get; set; }
    public byte[] ImageData { get; set; } = Array.Empty<byte>();
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public ImageType Type { get; set; }
    public Guid? HotelId { get; set; }
    public Guid? FakeReportId { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public Hotel? Hotel { get; set; }
    public FakeReport? FakeReport { get; set; }
}

public enum ImageType
{
    Partner = 0,       // Ảnh công ty/khách sạn hợp tác
    FakeEvidence = 1   // Ảnh minh chứng link fake
}
