namespace FitFileModifier.Data.Output;

public class TokenReturn
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public DateTime TokenExpiry { get; set; }
    public DateTime RefreshExpiry { get; set; }
}