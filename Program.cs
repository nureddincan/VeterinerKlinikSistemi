using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Mcp;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Services;

var builder = WebApplication.CreateBuilder(args);

// Bağlantı dizesi User Secrets'tan okunur, parola depoda tutulmaz
var baglantiDizesi = builder.Configuration.GetConnectionString("VarsayilanBaglanti")
    ?? throw new InvalidOperationException("'VarsayilanBaglanti' bağlantı dizesi bulunamadı.");

// DbContext'i PostgreSQL ile kaydeder
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(baglantiDizesi));

// Identity: kullanıcı ve rol yönetimi. Parola kuralları "sau" kullanılabilsin diye gevşetildi
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 3;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Giriş ve erişim engeli sayfalarının adresleri
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/GirisYap";
    options.LogoutPath = "/Hesap/CikisYap";
    options.AccessDeniedPath = "/Hesap/ErisimEngellendi";
    // API ve MCP istemcisi giriş sayfası değil durum kodu bekler: 401
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api") || context.Request.Path.StartsWithSegments("/mcp") )
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }
        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
    // Giriş yapılmış ama rol uygun değilse API/MCP'ye 403
    options.Events.OnRedirectToAccessDenied = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api") || context.Request.Path.StartsWithSegments("/mcp"))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }
        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});
// MVC (view dönen) ve API controller'ları
builder.Services.AddControllersWithViews();

// Servisler her HTTP isteği için bir kez oluşturulur (Scoped)
builder.Services.AddScoped<VeterinerKlinikSistemi.Services.IKlinikYonetimService, VeterinerKlinikSistemi.Services.KlinikYonetimService>();
builder.Services.AddScoped<VeterinerKlinikSistemi.Services.IHayvanService, VeterinerKlinikSistemi.Services.HayvanService>();
builder.Services.AddScoped<VeterinerKlinikSistemi.Services.IRandevuService, VeterinerKlinikSistemi.Services.RandevuService>();
builder.Services.AddScoped<VeterinerKlinikSistemi.Services.IApiRaporService, VeterinerKlinikSistemi.Services.ApiRaporService>();
builder.Services.AddHttpContextAccessor();
// MCP sunucusu: [McpServerTool] ile işaretli metotlar araç olur
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

// MCP için site çerezinden ayrı, anahtarla çalışan kimlik doğrulama
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, McpAnahtarDogrulama>(McpAnahtarDogrulama.Sema, null);

// MCP'ye yalnızca geçerli anahtarı olan üyeler erişebilir
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("McpErisim", policy =>
    {
        policy.AddAuthenticationSchemes(McpAnahtarDogrulama.Sema);
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Uye");
    });
});


var app = builder.Build();

// Açılışta migration'lar uygulanır; roller, admin ve örnek veriler eklenir
await DbSeeder.TohumlaAsync(app.Services);

// Canlı ortamda hata ayrıntısı gösterilmez
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Sıra önemli: önce kimlik (Authentication), sonra yetki (Authorization)
app.UseAuthentication();
app.UseAuthorization();

// MCP adresi
app.MapMcp("/mcp").RequireAuthorization("McpErisim");

app.MapStaticAssets();

// MVC için varsayılan rota
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// [Route] ile tanımlanan API controller'ları
app.MapControllers();

app.Run();