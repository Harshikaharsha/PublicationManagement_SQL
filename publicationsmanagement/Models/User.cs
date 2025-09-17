using System;
using System.Collections.Generic;
using publicationsmanagement.Models;

namespace publicationsmanagement.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Borrowing> Borrowings { get; set; }
    }
}
