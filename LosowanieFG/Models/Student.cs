using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LosowanieFG.Models
{
    internal class Student
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public bool IsPresent { get; set; } = true;
        public int Number { get; set; } = 1;
    }
}
