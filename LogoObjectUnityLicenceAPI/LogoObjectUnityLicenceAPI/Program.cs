using LogoObjectUnityLicenceAPI;
using LogoObjectUnityLicenceAPI.Services;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace LogoObjectUnityLicenceAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            // ── Windows Service desteği ───────────────────────────────────────
            builder.Host.UseWindowsService();
            // ── Servisler ─────────────────────────────────────────────────────
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            // Memory Cache
            builder.Services.AddMemoryCache();
            // DbService DI
            builder.Services.AddScoped<DbService>();
            // ── Rate Limiting ─────────────────────────────────────────────────
            // Aynı IP'den saniyede max 10 istek (her IP ayrı kova)
            builder.Services.AddRateLimiter(options =>
            {
                options.AddPolicy("fixed", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            Window = TimeSpan.FromSeconds(1),
                            PermitLimit = 10,
                            QueueLimit = 0,
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                        }));
                // Rate limit aşılınca 429 dön
                options.OnRejected = async (context, token) =>
                {
                    context.HttpContext.Response.StatusCode = 429;
                    await context.HttpContext.Response.WriteAsJsonAsync(new
                    {
                        gecerli = false,
                        mesaj = "Çok fazla istek gönderildi. Lütfen bekleyin."
                    }, token);
                };
            });
            // ── Response Caching ──────────────────────────────────────────────
            builder.Services.AddResponseCaching();
            // ── HTTPS yönlendirme (production) ───────────────────────────────
            builder.Services.AddHsts(options =>
            {
                options.Preload = true;
                options.IncludeSubDomains = true;
                options.MaxAge = TimeSpan.FromDays(365);
            });
            WebApplication app = builder.Build();
            // ── Middleware pipeline ───────────────────────────────────────────
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "License API v1");
                    c.RoutePrefix = "swagger";
                });
            }
            else
            {
                // Production'da Swagger kapalı (API yapısı dışarı açılmaz)
                app.UseHsts();
            }
            // Rate limiter — ilk sıraya al
            app.UseRateLimiter();
            // Response cache
            app.UseResponseCaching();
            app.UseAuthorization();
            // Tüm route'lara rate limit uygula
            app.MapControllers().RequireRateLimiting("fixed");
            // ── Sağlık kontrolü endpoint'i ────────────────────────────────────
            app.MapGet("/health", () => Results.Ok(new
            {
                status = "ok",
                timestamp = DateTime.UtcNow
            }));
            app.Run();
        }
    }
}