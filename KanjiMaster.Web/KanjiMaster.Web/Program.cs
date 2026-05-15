using KanjiMaster.Application.Kanjis.Queries;
using KanjiMaster.Domain.Interfaces;
using KanjiMaster.Infrastructure.Data;
using KanjiMaster.Infrastructure.Data.Seeders;
using KanjiMaster.Infrastructure.Repositories;
using KanjiMaster.Web.Components;
using KanjiMaster.Web.Services; // THÊM DÒNG NÀY: Triệu hồi không gian chứa Sứ Giả Truyền Tin
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.MigrationsAssembly("KanjiMaster.Infrastructure")));

// 2. Cấu hình Repositories & MediatR
builder.Services.AddScoped<IKanjiRepository, KanjiRepository>();
builder.Services.AddScoped<IVocabularyRepository, VocabularyRepository>();
builder.Services.AddScoped<IRadicalRepository, RadicalRepository>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetAllKanjisQuery).Assembly));

// ==========================================
// THÊM DÒNG NÀY: Bắt buộc cho hệ thống Form của .NET 8/10
builder.Services.AddAntiforgery();
// ==========================================

// 3. Khởi tạo Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();
builder.Services.AddControllers();

// ==========================================
// 4. KHỞI TẠO IDENTITY & KHẾ ƯỚC TRUYỀN TIN
// Đăng ký Sứ Giả Truyền Tin vào hệ thống
builder.Services.AddTransient<IEmailSender<ApplicationUser>, CustomEmailSender>();

builder.Services.AddIdentityApiEndpoints<ApplicationUser>(options =>
{
    // Bức tường phòng ngự: Bắt buộc phải xác nhận Email mới được Đăng nhập
    options.SignIn.RequireConfirmedAccount = true;
})
.AddRoles<IdentityRole>() // Kích hoạt phân quyền (Admin/User) cho toàn hệ thống
.AddEntityFrameworkStores<ApplicationDbContext>();
// ==========================================

builder.Services.AddAuthorization();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    try
    {
        await RoleAndAdminSeeder.SeedAsync(scope.ServiceProvider);
    }
    catch (Exception ex)
    {
        // Log lỗi ra console để dễ debug
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Có lỗi xảy ra khi chạy RoleAndAdminSeeder");
    }
}

// KÍCH HOẠT MIDDLEWARE ĐÚNG TRẬT TỰ
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

// Trả lại MapStaticAssets chuẩn của .NET 10 để load blazor.web.js
app.UseStaticFiles();
app.MapStaticAssets();

app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapIdentityApi<ApplicationUser>();

app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(KanjiMaster.Web.Client._Imports).Assembly);

app.Run();