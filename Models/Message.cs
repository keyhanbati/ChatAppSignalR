using System;

namespace ChatApp.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string SenderId { get; set; }
        public ApplicationUser Sender { get; set; }
        public string ReceiverId { get; set; }
        public int? GroupId { get; set; }
        public ChatGroup Group { get; set; }
        public string Content { get; set; }
        public DateTime SentAt { get; set; }
    }
}

