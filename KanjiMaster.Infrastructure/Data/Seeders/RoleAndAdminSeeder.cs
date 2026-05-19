using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace KanjiMaster.Infrastructure.Data.Seeders
{
    public static class RoleAndAdminSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // ── BƯỚC 1: Tạo các Role nếu chưa tồn tại trong DB ──
            // Giống như việc tạo ra các "chức danh" trong guild Anime vậy
            string[] roles = { "Admin", "User" };
            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // ── BƯỚC 2: Tạo tài khoản Admin mặc định nếu chưa tồn tại ──
            const string adminEmail = "admin@kanjimaster.dev";
            const string adminPassword = "Admin@KanjiMaster2025!";

            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);

            if (existingAdmin == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    DisplayName = "System Administrator",
                    // EmailConfirmed = true: Bỏ qua bước xác nhận email
                    // vì đây là tài khoản được tạo bằng code, không phải người dùng thật
                    EmailConfirmed = true,
                };

                var createResult = await userManager.CreateAsync(adminUser, adminPassword);

                if (createResult.Succeeded)
                {
                    // Gắn role "Admin" cho tài khoản vừa tạo
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
                else
                {
                    // Nếu tạo thất bại, ném lỗi ra để dễ debug
                    var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                    throw new Exception($"Không thể tạo tài khoản Admin: {errors}");
                }
            }
        }
    }
}