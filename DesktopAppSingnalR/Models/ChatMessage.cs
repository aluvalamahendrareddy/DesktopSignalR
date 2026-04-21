using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DesktopAppSingnalR.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }
        [NotMapped]
        public string MessageId { get; set; } = Guid.NewGuid().ToString();
        public string SenderId { get; set; } = string.Empty;
        public string ReceiverId { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;
    }
}
