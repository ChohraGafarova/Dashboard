using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Pages { get; set; }
        public int IdThemes { get; set; }
        public int IdCategory { get; set; }
        public int IdAuthor { get; set; }
        public int IdPress { get; set; }
        public string Comment { get; set; }
        public int Quantity { get; set; }

        public virtual Theme Theme { get; set; }
        public virtual Category Category { get; set; }
        public virtual Author Author { get; set; }
        public virtual Press Press { get; set; }
        public virtual ICollection<SCards> SCards { get; set; }
        public virtual ICollection<TCards> TCards { get; set; }
    }

}
