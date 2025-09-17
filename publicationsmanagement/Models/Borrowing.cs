using System;

namespace publicationsmanagement.Models
{
    public class Borrowing
    {
        public int BorrowingId { get; set; }
        public int UserId { get; set; }
        public string IsbnNumber { get; set; }
        public DateTime BorrowedDate { get; set; } = DateTime.Now;
        public DateTime? DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public User User { get; set; }
        public Publication Publication { get; set; }
    }
}
