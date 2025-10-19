using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Entities
{
    public class TCards
    {
        public int Id { get; set; }
        public int IdTeacher { get; set; }
        public int IdBook { get; set; }
        public DateTime DateOut { get; set; }
        public DateTime DateIn { get; set; }
        public int IdLib { get; set; }
        public DateTime TimeLimit { get; set; }

        public virtual Teacher Teacher { get; set; }
        public virtual Book Book { get; set; }
        public virtual Lib Lib { get; set; }
    }

}
