using Google.Apis.Auth;
using KanjiMaster.Application.DTOs;
using KanjiMaster.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KanjiMaster.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoogleAuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        // CHÚ Ý CỰC KỲ QUAN TRỌNG: Dán chuỗi Client ID của cậu vào đây!
        private readonly string _googleClientId = "";

        public GoogleAuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpPost("login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDto request)
        {
            try
            {
                // 1. Dùng bách khoa toàn thư để giải mã ấn chú từ Google
                var settings = new GoogleJsonWebSignature.ValidationSettings()
                {
                    Audience = new List<string>() { _googleClientId }
                };
                var payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, settings);

                // 2. Tìm kiếm danh tính Thuật sư trong Lãnh Địa
                var user = await _userManager.FindByEmailAsync(payload.Email);
                if (user == null)
                {
                    // Nếu chưa có, tự động rèn một thân xác mới! Lấy luôn Tên và Avatar của Google!
                    user = new ApplicationUser
                    {
                        UserName = payload.Email,
                        Email = payload.Email,
                        DisplayName = payload.Name,
                        AvatarUrl = payload.Picture, // Hút luôn dung mạo từ Google
                        EmailConfirmed = true // Mặc định Google đã an toàn
                    };
                    var result = await _userManager.CreateAsync(user);
                    if (!result.Succeeded) return BadRequest("Không thể khởi tạo Lãnh Địa cho thuật sư này.");
                }

                // 3. BÍ THUẬT TỐI THƯỢNG: Ép Identity bẻ cong không gian, trả về Bearer Token chuẩn mực!
                var principal = await _signInManager.CreateUserPrincipalAsync(user);
                return SignIn(principal, authenticationScheme: Microsoft.AspNetCore.Identity.IdentityConstants.BearerScheme);
            }
            catch (InvalidJwtException)
            {
                return Unauthorized("Chú ngữ Google không hợp lệ hoặc đã bị can thiệp.");
            }
        }
    }
}