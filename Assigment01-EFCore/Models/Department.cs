using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment01_EFCore.Models
{
    internal class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public  DateTime Hiring_Date { get; set; }
    }
}
