using System.ComponentModel.DataAnnotations.Schema;

namespace DesktopAppSingnalR.Models
{
    public class UserModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsOnline { get; set; } = false;
        public DateTime? LastSeen { get; set; }

        [NotMapped]
        public int UnreadCount { get; set; }
        [NotMapped]
        public DateTime? LastMessageTime { get; set; }
    }
}

