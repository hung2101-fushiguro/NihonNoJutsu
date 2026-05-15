using KanjiMaster.Application.DTOs;
using KanjiMaster.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KanjiMaster.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // 1. ÉP SERVER ĐỌC BEARER TOKEN BẰNG "CHÂN DANH" CỦA NÓ
    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    // 2. TẮT TÍNH NĂNG CHẶN FORM
    [IgnoreAntiforgeryToken]
    public class ProfileController : ControllerBase
    {
        // ... (Giữ nguyên toàn bộ code bên trong của cậu) ...
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        // Inject Identity manager and Environment details (to get physical paths)
        public ProfileController(UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _env = env;
        }

        // 1. GET PROFILE INFO
        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound("User not found.");

            return Ok(new UserProfileDto
            {
                Email = user.Email ?? "",
                DisplayName = user.DisplayName,
                AvatarUrl = user.AvatarUrl,
                Bio = user.Bio
            });
        }

        // 2. UPDATE TEXT INFO (DisplayName, Bio)
        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound("User not found.");

            user.DisplayName = dto.DisplayName;
            user.Bio = dto.Bio;

            await _userManager.UpdateAsync(user);
            return Ok();
        }

        // 3. UPLOAD AVATAR FILE
        [HttpPost("avatar")]
        // Thêm [FromForm] để ép API hiểu đây là dữ liệu dạng File
        public async Task<IActionResult> UploadAvatar([FromForm] IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("Chưa có Chakra (File) được truyền tới.");

                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    return Unauthorized("Không xác định được danh tính Thuật sư.");

                // BẢO VỆ CHỐNG NULL: Nếu WebRootPath bị null, tự động tìm đường dẫn gốc + "wwwroot"
                var webRootPath = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
                var folderPath = Path.Combine(webRootPath, "avatars");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var fileExtension = Path.GetExtension(file.FileName);
                var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
                var physicalFilePath = Path.Combine(folderPath, uniqueFileName);

                using (var stream = new FileStream(physicalFilePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var fileUrl = $"/avatars/{uniqueFileName}";
                user.AvatarUrl = fileUrl;

                await _userManager.UpdateAsync(user);

                return Ok(new { avatarUrl = fileUrl });
            }
            catch (Exception ex)
            {
                // Nếu có lỗi, trả về mã 500 thay vì làm sập Server để trình duyệt không báo "Failed to fetch"
                return StatusCode(500, $"Lỗi nội tại Server: {ex.Message}");
            }
        }
        [HttpGet("roles")]
        public async Task<IActionResult> GetUserRoles()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var roles = await _userManager.GetRolesAsync(user);
            return Ok(roles);
        }
    }
}