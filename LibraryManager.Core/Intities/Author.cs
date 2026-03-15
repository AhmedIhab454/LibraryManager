using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace LibraryManager.Core.Intities
{
    public class Author
    {

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public List<Book> Books { get; set; } = new List<Book>();
    }
}
