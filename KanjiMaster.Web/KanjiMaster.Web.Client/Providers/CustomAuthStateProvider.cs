using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;

namespace KanjiMaster.Web.Client.Providers
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly IJSRuntime _jsRuntime;
        private readonly HttpClient _http;

        public CustomAuthStateProvider(IJSRuntime jsRuntime, HttpClient http)
        {
            _jsRuntime = jsRuntime;
            _http = http;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var token = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "authToken");
                var email = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "userEmail");
                var displayName = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "userDisplayName");
                var avatarUrl = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "userAvatar");

                if (string.IsNullOrWhiteSpace(token))
                {
                    return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
                }

                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

                // ── LẤY ROLES TỪ SERVER, KHÔNG HARDCODE EMAIL NỮA ──
                var roles = await FetchRolesFromServer();

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, email ?? "Shinobi"),
                    new Claim("DisplayName", displayName ?? ""),
                    new Claim("AvatarUrl", avatarUrl ?? "")
                };

                // Thêm từng role vào claims (có thể là Admin, User, hoặc cả 2)
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                var identity = new ClaimsIdentity(claims, "BearerToken");
                return new AuthenticationState(new ClaimsPrincipal(identity));
            }
            catch
            {
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }
        }

        // ── HÀM MỚI: Hỏi server user hiện tại có role gì ──
        private async Task<List<string>> FetchRolesFromServer()
        {
            try
            {
                var roles = await _http.GetFromJsonAsync<List<string>>("api/profile/roles");
                return roles ?? new List<string>();
            }
            catch
            {
                // Nếu lỗi (token hết hạn, mất mạng...) thì trả về rỗng
                return new List<string>();
            }
        }

        public void MarkUserAsAuthenticated(
            string token, string email, string displayName,
            string avatarUrl, List<string> roles)  // ← Thêm tham số roles
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, email ?? "Shinobi"),
                new Claim("DisplayName", displayName ?? ""),
                new Claim("AvatarUrl", avatarUrl ?? "")
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var authenticatedUser = new ClaimsPrincipal(
                new ClaimsIdentity(claims, "BearerToken"));
            NotifyAuthenticationStateChanged(
                Task.FromResult(new AuthenticationState(authenticatedUser)));
        }

        public void MarkUserAsLoggedOut()
        {
            var anonymousUser = new ClaimsPrincipal(new ClaimsIdentity());
            NotifyAuthenticationStateChanged(
                Task.FromResult(new AuthenticationState(anonymousUser)));
        }

        public async Task UpdateUserProfile(string displayName, string avatarUrl)
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "userDisplayName", displayName);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "userAvatar", avatarUrl);

            var email = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "userEmail");

            // Fetch roles lại từ server để đảm bảo luôn chính xác
            var roles = await FetchRolesFromServer();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, email ?? "Shinobi"),
                new Claim("DisplayName", displayName ?? ""),
                new Claim("AvatarUrl", avatarUrl ?? "")
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var authenticatedUser = new ClaimsPrincipal(
                new ClaimsIdentity(claims, "BearerToken"));
            NotifyAuthenticationStateChanged(
                Task.FromResult(new AuthenticationState(authenticatedUser)));
        }
    }
}