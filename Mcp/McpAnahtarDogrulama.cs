using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models.Entities;

namespace VeterinerKlinikSistemi.Mcp
{
    // /mcp isteklerinde X-Mcp-Api-Key başlığını kontrol eden kimlik doğrulama
    public class McpAnahtarDogrulama : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string Sema = "McpAnahtar";
        public const string Baslik = "X-Mcp-Api-Key";
        // Anahtar özetinin Identity'nin AspNetUserTokens tablosundaki adı
        public const string Saglayici = "Mcp";
        public const string TokenAdi = "ApiAnahtari";

        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IUserClaimsPrincipalFactory<AppUser> _kimlikUretici;

        public McpAnahtarDogrulama(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ApplicationDbContext context,
            UserManager<AppUser> userManager,
            IUserClaimsPrincipalFactory<AppUser> kimlikUretici)
            : base(options, logger, encoder)
        {
            _context = context;
            _userManager = userManager;
            _kimlikUretici = kimlikUretici;
        }

        // Rastgele 32 byte anahtar
        public static string AnahtarUret() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

        // SHA-256 özeti: veritabanı sızsa da anahtar okunamaz
        public static string Ozet(string anahtar) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(anahtar.Trim())));

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // Başlık yoksa kimlik yok, sonuç 401 olur
            var anahtar = Request.Headers[Baslik].ToString();
            if (string.IsNullOrWhiteSpace(anahtar))
            {
                return AuthenticateResult.NoResult();
            }

            // Gelen anahtarın özeti veritabanında aranır
            var ozet = Ozet(anahtar);
            var kayit = await _context.UserTokens.FirstOrDefaultAsync(t =>
                t.LoginProvider == Saglayici && t.Name == TokenAdi && t.Value == ozet);

            var kullanici = kayit == null ? null : await _userManager.FindByIdAsync(kayit.UserId);
            if (kullanici == null)
            {
                return AuthenticateResult.Fail("Geçersiz MCP anahtarı.");
            }

            // Üyenin kimliği ve rolleri oluşturulur
            var kimlik = await _kimlikUretici.CreateAsync(kullanici);
            return AuthenticateResult.Success(new AuthenticationTicket(kimlik, Scheme.Name));
        }
    }
}
