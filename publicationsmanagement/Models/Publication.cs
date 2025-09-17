using System.Collections.Generic;
using publicationsmanagement.Models;

namespace publicationsmanagement.Models
{
    public class Publication
    {
        public string IsbnNumber { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }

        public ICollection<Borrowing> Borrowings { get; set; }
    }
}
