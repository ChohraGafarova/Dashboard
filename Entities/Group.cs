using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Entities
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int IdFaculty { get; set; }

        public virtual Faculty Faculty { get; set; }
        public virtual ICollection<Student> Students { get; set; }
    }

}
