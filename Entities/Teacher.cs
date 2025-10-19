using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Entities
{
    public class Teacher
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int IdDep { get; set; }

        public virtual Department Department { get; set; }
        public virtual ICollection<TCards> TCards { get; set; }
    }

}
