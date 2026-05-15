using Microsoft.AspNetCore.Identity;

namespace KanjiMaster.Infrastructure.Data
{
    // Kế thừa toàn bộ sức mạnh từ IdentityUser của Microsoft
    public class ApplicationUser : IdentityUser
    {
        // Khai mở thêm 3 khoang chứa mới. Dấu "?" nghĩa là có thể để trống (khi mới đăng ký)
        public string? DisplayName { get; set; }

        public string? AvatarUrl { get; set; }

        public string? Bio { get; set; }
    }
}