namespace WebAPI;

public class WebApiConfiguration
{
    public string ApiDomain { get; set; } = string.Empty;
    public string[] AllowedOrigins { get; set; } = [];
}

public class AdminSeedOptions
{
    public bool Enabled { get; set; } = true;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
