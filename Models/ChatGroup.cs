using System.Collections.Generic;

namespace ChatApp.Models
{
    public class ChatGroup
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<UserGroup> Members { get; set; }
    }
}

