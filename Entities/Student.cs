using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int IdGroup { get; set; }
        public string Term { get; set; }

        public virtual Group Group { get; set; }
        public virtual ICollection<SCards> SCards { get; set; }
    }

}
