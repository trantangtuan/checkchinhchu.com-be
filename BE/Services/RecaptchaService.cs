using System.Text.Json;

namespace BE.Services;

public class RecaptchaService
{
    private readonly HttpClient _httpClient;
    private readonly string _secretKey;
    private readonly double _minScore;

    public RecaptchaService(IConfiguration configuration)
    {
        _httpClient = new HttpClient();
        _secretKey = configuration["ReCaptcha:SecretKey"]
            ?? throw new ArgumentException("ReCaptcha:SecretKey is missing");
        _minScore = double.Parse(configuration["ReCaptcha:MinScore"] ?? "0.5");
    }

    public async Task<(bool Success, string? ErrorMessage)> VerifyAsync(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return (false, "reCAPTCHA token is required.");

        var response = await _httpClient.PostAsync(
            $"https://www.google.com/recaptcha/api/siteverify?secret={_secretKey}&response={token}",
            null);

        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<RecaptchaResponse>(json);

        if (result == null || !result.success)
            return (false, "Xác minh reCAPTCHA thất bại.");

        if (result.score < _minScore)
            return (false, "Yêu cầu bị nghi ngờ là spam. Vui lòng thử lại.");

        return (true, null);
    }
}

public class RecaptchaResponse
{
    public bool success { get; set; }
    public double score { get; set; }
    public string? action { get; set; }
    public DateTime challenge_ts { get; set; }
    public string? hostname { get; set; }
}
