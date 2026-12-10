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
    // /mcp adresine gelen istekteki kişisel anahtarı okur ve anahtarın sahibi olan üye olarak oturum açtırır.
    public class McpAnahtarDogrulama : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string Sema = "McpAnahtar";          // Kimlik doğrulama şemasının adı
        public const string Baslik = "X-Mcp-Api-Key";     // İstemcinin anahtarı gönderdiği HTTP başlığı
        public const string Saglayici = "Mcp";            // AspNetUserTokens tablosundaki LoginProvider değeri
        public const string TokenAdi = "ApiAnahtari";     // AspNetUserTokens tablosundaki Name değeri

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

        // Rastgele yeni bir anahtar üretir
        public static string AnahtarUret() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

        // Veritabanında anahtarın kendisi değil SHA-256 özeti saklanır
        public static string Ozet(string anahtar) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(anahtar.Trim())));

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var anahtar = Request.Headers[Baslik].ToString();
            if (string.IsNullOrWhiteSpace(anahtar))
            {
                return AuthenticateResult.NoResult(); // Anahtar yok: 401
            }

            var ozet = Ozet(anahtar);
            var kayit = await _context.UserTokens.FirstOrDefaultAsync(t =>
                t.LoginProvider == Saglayici && t.Name == TokenAdi && t.Value == ozet);

            var kullanici = kayit == null ? null : await _userManager.FindByIdAsync(kayit.UserId);
            if (kullanici == null)
            {
                return AuthenticateResult.Fail("Geçersiz MCP anahtarı."); // 401
            }

            // Kullanıcının kimliği ve rolleri, siteye giriş yapmış gibi oluşturulur
            var kimlik = await _kimlikUretici.CreateAsync(kullanici);
            return AuthenticateResult.Success(new AuthenticationTicket(kimlik, Scheme.Name));
        }
    }
}
