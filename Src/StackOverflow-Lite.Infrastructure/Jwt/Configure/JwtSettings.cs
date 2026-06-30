namespace StackOverflow_Lite.Infrastructure.JWT.Configure;

/// <summary>
/// JWT metadata class for configuring jwt bearer authentication using oprions pattern
/// </summary>
public class JwtSettings
{
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiryInDays { get; set; }
}
