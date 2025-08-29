namespace ChatApp.Models
{
    public class UserGroup
    {
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int GroupId { get; set; }
        public ChatGroup Group { get; set; }
    }
}

