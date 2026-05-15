namespace KanjiMaster.Application.DTOs
{
    // DTO used to return the user's profile data to the Client
    public class UserProfileDto
    {
        public string Email { get; set; } = string.Empty;
        public string? DisplayName { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Bio { get; set; }
    }

    // DTO used by the Client to update their display name and bio
    public class UpdateProfileDto
    {
        public string? DisplayName { get; set; }
        public string? Bio { get; set; }
    }
}