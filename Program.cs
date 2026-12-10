using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Mcp;
using VeterinerKlinikSistemi.Models.Entities;
using VeterinerKlinikSistemi.Services;

var builder = WebApplication.CreateBuilder(args);

// PostgreSQL Veritabanı Bağlantısı (Şifre User Secrets üzerinden okunur)
var baglantiDizesi = builder.Configuration.GetConnectionString("VarsayilanBaglanti")
    ?? throw new InvalidOperationException("'VarsayilanBaglanti' bağlantı dizesi bulunamadı.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(baglantiDizesi)); // Npgsql kullanarak PostgreSQL veritabanına bağlanır. Şunu sağlar: veritabanı işlemleri için gerekli altyapıyı sağlar ve Entity Framework Core ile PostgreSQL arasında köprü görevi görür.

// ASP.NET Core Identity ve Rol Yapılandırması
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false; // Şifrelerde rakam gereksinimini devre dışı bırakır. Bu, kullanıcıların şifrelerinde rakam kullanmalarını zorunlu kılmaz ve daha basit şifreler oluşturulmasına olanak tanır.
    options.Password.RequiredLength = 3; // Şifre uzunluğu gereksinimini 3 karakter olarak ayarlar. Bu, kullanıcıların daha kısa şifreler oluşturmasına olanak tanır.
    options.Password.RequireNonAlphanumeric = false; //Şifrelerde özel karakter gereksinimini devre dışı bırakır. Bu, kullanıcıların şifrelerinde özel karakter kullanmalarını zorunlu kılmaz ve daha basit şifreler oluşturulmasına olanak tanır.
    options.Password.RequireUppercase = false; // Şifrelerde büyük harf gereksinimini devre dışı bırakır. Bu, kullanıcıların şifrelerinde büyük harf kullanmalarını zorunlu kılmaz ve daha basit şifreler oluşturulmasına olanak tanır.
    options.Password.RequireLowercase = false; // Şifrelerde küçük harf gereksinimini devre dışı bırakır. Bu, kullanıcıların şifrelerinde küçük harf kullanmalarını zorunlu kılmaz ve daha basit şifreler oluşturulmasına olanak tanır.
})
.AddEntityFrameworkStores<ApplicationDbContext>() // AddEntityFrameworkStores<ApplicationDbContext>() çağrısı, Identity sisteminin kullanıcı ve rol verilerini ApplicationDbContext üzerinden yönetmesini sağlar. Kullanıcı ve rol bilgilerini veritabanında saklamak ve yönetmek için gerekli altyapıyı sağlar.
.AddDefaultTokenProviders(); // AddDefaultTokenProviders() çağrısı, Identity sistemine varsayılan token sağlayıcılarını ekler. Şifre sıfırlama, e-posta doğrulama ve iki faktörlü kimlik doğrulama gibi işlemler için gerekli tokenlerin oluşturulmasını ve yönetilmesini sağlar.
// Add services to the container.

// Yetkisiz erişimlerde yönlendirilecek Türkçe sayfalar
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/GirisYap"; // Yetkisiz erişim durumunda kullanıcıyı login sayfasına yönlendiren yol. Bu, kullanıcıların sisteme giriş yapmasını ve kimlik doğrulamasını tamamlamasını sağlar.
    options.LogoutPath = "/Hesap/CikisYap"; // Kullanıcı çıkış yaptığında yönlendirilecek yol. Bu, kullanıcıların sisteme giriş yaptıktan sonra çıkış işlemi gerçekleştirmesini sağlar.
    options.AccessDeniedPath = "/Hesap/ErisimEngellendi"; // Yetkisiz erişim durumunda kullanıcıyı erişim engellendi sayfasına yönlendiren yol. Bu, kullanıcıların belirli kaynaklara veya işlemlere erişim izni olmadığında bilgilendirilmesini sağlar.
    options.Events.OnRedirectToLogin = context => // Yetkisiz erişim durumunda kullanıcıyı login sayfasına yönlendiren olay işleyici
    {
        if (context.Request.Path.StartsWithSegments("/api") || context.Request.Path.StartsWithSegments("/mcp") ) // API istekleri için yönlendirme yerine 401 Unauthorized döndürür
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized; // Yetkisiz erişim durumunda 401 Unauthorized HTTP durum kodunu döndürür. Bu, API istemcilerine yetkisiz erişim olduğunu bildirir ve yönlendirme yapılmaz.
            return Task.CompletedTask; // Task.CompletedTask döndürülür. Bu, asenkron işlemin tamamlandığını belirtir ve çağıran metoda geri dönülmesini sağlar.
        }
        context.Response.Redirect(context.RedirectUri); // Yetkisiz erişim durumunda kullanıcıyı belirlenen login sayfasına yönlendirir. Bu, kullanıcıların sisteme giriş yapmasını ve kimlik doğrulamasını tamamlamasını sağlar.
        return Task.CompletedTask; // Yönlendirme işlemi tamamlandığında, Task.CompletedTask döndürülür. Bu, asenkron işlemin tamamlandığını belirtir ve çağıran metoda geri dönülmesini sağlar.
    };
    options.Events.OnRedirectToAccessDenied = context => // Yetkisiz erişim durumunda kullanıcıyı erişim engellendi sayfasına yönlendiren olay işleyici
    {
        if (context.Request.Path.StartsWithSegments("/api") || context.Request.Path.StartsWithSegments("/mcp")) // API istekleri için yönlendirme yerine 403 Forbidden döndürür
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }
        context.Response.Redirect(context.RedirectUri); // Yetkisiz erişim durumunda kullanıcıyı belirlenen erişim engellendi sayfasına yönlendirir. Bu, kullanıcıların belirli kaynaklara veya işlemlere erişim izni olmadığında bilgilendirilmesini sağlar.
        return Task.CompletedTask; // Yönlendirme işlemi tamamlandığında, Task.CompletedTask döndürülür. Bu, asenkron işlemin tamamlandığını belirtir ve çağıran metoda geri dönülmesini sağlar.
    };
});
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<VeterinerKlinikSistemi.Services.IKlinikYonetimService, VeterinerKlinikSistemi.Services.KlinikYonetimService>();
builder.Services.AddScoped<VeterinerKlinikSistemi.Services.IHayvanService, VeterinerKlinikSistemi.Services.HayvanService>();
builder.Services.AddScoped<VeterinerKlinikSistemi.Services.IRandevuService, VeterinerKlinikSistemi.Services.RandevuService>();
builder.Services.AddScoped<VeterinerKlinikSistemi.Services.IApiRaporService, VeterinerKlinikSistemi.Services.ApiRaporService>();
builder.Services.AddHttpContextAccessor(); // HttpContextAccessor, HTTP bağlamına (HttpContext) erişim sağlayan bir hizmettir. Bu, uygulamanın herhangi bir yerinde mevcut HTTP isteği ve yanıt bilgilerine erişim sağlar. Örneğin, kullanıcı kimlik doğrulama bilgilerini veya istek başlıklarını almak için kullanılabilir.
builder.Services.AddMcpServer() // MCP sunucusunu ekler ve yapılandırır. Bu, MCP istemcilerinin (örneğin MCP Inspector) sunucuya bağlanmasını ve araçları kullanmasını sağlar.
    .WithHttpTransport() // MCP sunucusunun HTTP üzerinden iletişim kurmasını sağlar. Bu, MCP istemcilerinin HTTP protokolü kullanarak sunucuya bağlanmasını ve veri alışverişi yapmasını sağlar.
    .WithToolsFromAssembly(); // MCP sunucusuna, belirtilen derlemede (assembly) bulunan araçları ekler. Bu, MCP istemcilerinin bu araçları kullanabilmesini sağlar. Örneğin, VeterinerKlinikMcpTools.cs dosyasında tanımlanan araçlar bu şekilde MCP sunucusuna eklenir.

// /mcp adresi site çerezini değil, üyeye özel MCP anahtarını kullanır
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, McpAnahtarDogrulama>(McpAnahtarDogrulama.Sema, null);

builder.Services.AddAuthorization(options =>
{ // Yetkilendirme politikalarını yapılandırır. Bu, kullanıcıların belirli kaynaklara veya işlemlere erişim izinlerini kontrol etmek için kullanılır.
    options.AddPolicy("McpErisim", policy =>
    {
        // Yalnızca geçerli bir MCP anahtarı olan "Uye" rolündeki kullanıcılar erişebilir
        policy.AddAuthenticationSchemes(McpAnahtarDogrulama.Sema);
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Uye");
    });
});


var app = builder.Build();

// Uygulama ayağa kalkarken rolleri, Admin hesabını ve örnek verileri yükle
await DbSeeder.TohumlaAsync(app.Services); // DbSeeder.TohumlaAsync(app.Services) çağrısı, uygulama başlatıldığında veritabanını başlangıç verileriyle doldurmak için kullanılan asenkron bir yöntemdir. Bu yöntem, rollerin oluşturulmasını, Admin kullanıcısının eklenmesini ve örnek klinik ve hizmetlerin veritabanına eklenmesini sağlar. Asenkron olarak çalışır ve veritabanı işlemlerini engellemeden gerçekleştirir.

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // Kullanıcı kimlik doğrulamasını etkinleştirir. Bu, kullanıcıların sisteme giriş yapmasını ve kimliklerini doğrulamasını sağlar. 
app.UseAuthorization(); // Kullanıcı yetkilendirmesini etkinleştirir. Bu, kullanıcıların belirli kaynaklara veya işlemlere erişim izinlerini kontrol eder ve yetkisiz erişimleri engeller.

app.MapMcp("/mcp").RequireAuthorization("McpErisim"); // MCP sunucusunu "/mcp" yoluna yönlendirir ve "McpErisim" yetkilendirme politikasını uygular. Bu, MCP istemcilerinin bu yola erişmeden önce kimlik doğrulamasını tamamlamasını zorunlu kılar.

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllers(); // API controller'larını yönlendirmek için kullanılır. Bu, API endpoint'lerinin doğru şekilde çalışmasını sağlar ve HTTP isteklerini ilgili controller ve action metodlarına yönlendirir.

app.Run();