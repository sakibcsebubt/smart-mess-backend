using System.Text;

namespace SmartMess.Shared.Config;

public class JwtOptions
{
    public const string Section = "Jwt";
    public const string Issuer = "smart-mess";

    public string Secret { get; set; } = "";
    public int Days { get; set; } = 30;

    public byte[] Key() => Encoding.UTF8.GetByteCount(Secret) >= 32
        ? Encoding.UTF8.GetBytes(Secret)
        : throw new InvalidOperationException("Set Jwt:Secret (Jwt__Secret) to a random value of at least 32 characters.");
}
