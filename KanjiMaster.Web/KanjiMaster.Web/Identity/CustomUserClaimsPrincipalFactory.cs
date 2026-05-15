using KanjiMaster.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Threading.Tasks;

namespace KanjiMaster.Web.Identity // Thay đổi Namespace nếu cậu để file ở thư mục khác
{
    // Kế thừa người thợ rèn mặc định của Microsoft
    public class CustomUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
    {
        public CustomUserClaimsPrincipalFactory(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<IdentityOptions> optionsAccessor)
            : base(userManager, roleManager, optionsAccessor)
        {
        }

        // Can thiệp vào lúc đúc Thẻ Bài (ClaimsIdentity)
        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            // Cho thợ rèn mặc định đúc cái khung cơ bản (ID, Email) trước
            var identity = await base.GenerateClaimsAsync(user);

            // Bắt đầu ép thêm thông tin vào Thẻ Bài
            // 1. Ép thêm Role (QUAN TRỌNG NHẤT)
            var roles = await UserManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, role));
            }

            // 2. Ép thêm DisplayName và AvatarUrl để Frontend dễ lấy
            if (!string.IsNullOrEmpty(user.DisplayName))
            {
                identity.AddClaim(new Claim("DisplayName", user.DisplayName));
            }
            if (!string.IsNullOrEmpty(user.AvatarUrl))
            {
                identity.AddClaim(new Claim("AvatarUrl", user.AvatarUrl));
            }

            return identity;
        }
    }
}