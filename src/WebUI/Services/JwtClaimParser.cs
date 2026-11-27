using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace WebUI.Services;

public static class JwtClaimParser
{
    public static List<Claim> ParseClaims(string jwt, string fallbackEmail)
    {
        List<Claim> claims = [new("access_token", jwt)];
        string? email = null;
        string? userId = null;

        try
        {
            string[] parts = jwt.Split('.');
            if (parts.Length >= 2)
            {
                string payload = parts[1].Replace('-', '+').Replace('_', '/');
                switch (payload.Length % 4)
                {
                    case 2:
                        payload += "==";
                        break;
                    case 3:
                        payload += "=";
                        break;
                }

                byte[] jsonBytes = Convert.FromBase64String(payload);
                using JsonDocument doc = JsonDocument.Parse(Encoding.UTF8.GetString(jsonBytes));

                foreach (JsonProperty prop in doc.RootElement.EnumerateObject())
                {
                    if (prop.Name is "email" or ClaimTypes.Email)
                    {
                        email = prop.Value.GetString();
                    }
                    else if (prop.Name is "nameid" or "sub" or ClaimTypes.NameIdentifier)
                    {
                        userId = prop.Value.GetString();
                    }
                    else if (prop.Name is "role" or ClaimTypes.Role)
                    {
                        if (prop.Value.ValueKind == JsonValueKind.Array)
                        {
                            foreach (JsonElement r in prop.Value.EnumerateArray())
                            {
                                string? role = r.GetString();
                                if (!string.IsNullOrWhiteSpace(role))
                                    claims.Add(new Claim(ClaimTypes.Role, role));
                            }
                        }
                        else if (prop.Value.ValueKind == JsonValueKind.String)
                        {
                            string? role = prop.Value.GetString();
                            if (!string.IsNullOrWhiteSpace(role))
                                claims.Add(new Claim(ClaimTypes.Role, role));
                        }
                    }
                }
            }
        }
        catch
        {
            // Fallback to login email if token payload cannot be decoded
        }

        string finalEmail = string.IsNullOrWhiteSpace(email) ? fallbackEmail : email;
        claims.Add(new Claim(ClaimTypes.Name, finalEmail));
        claims.Add(new Claim(ClaimTypes.Email, finalEmail));
        if (!string.IsNullOrWhiteSpace(userId))
            claims.Add(new Claim(ClaimTypes.NameIdentifier, userId));

        return claims;
    }
}
