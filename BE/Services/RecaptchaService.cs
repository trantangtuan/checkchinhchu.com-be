using System.Text.Json;

namespace BE.Services;

public class RecaptchaService
{
    private readonly HttpClient _httpClient;
    private readonly string _secretKey;

    public RecaptchaService(IConfiguration configuration)
    {
        _httpClient = new HttpClient();
        _secretKey = configuration["ReCaptcha:SecretKey"]
            ?? throw new ArgumentException("ReCaptcha:SecretKey is missing");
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
            return (false, "Xác minh reCAPTCHA thất bại. Vui lòng tích vào ô xác nhận.");

        return (true, null);
    }
}

public class RecaptchaResponse
{
    public bool success { get; set; }
    public DateTime challenge_ts { get; set; }
    public string? hostname { get; set; }
}
