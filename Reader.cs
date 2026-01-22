using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HogwartsLibrary
{
    public class Reader
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public List<Book> BorrowedBooks { get; set; } = new List<Book>();

        public Reader(string name, int id)
        {
            Name = name;
            Id = id;
        }
    }
}
