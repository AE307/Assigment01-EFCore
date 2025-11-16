using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment01_EFCore.Models
{
    internal class Aircraft_Route
    {
        public int Id { get; set; }
        public int Route_Id { get; set; }
        public String Departure { get; set; }
        public int Num_Of_Pass { get; set; }
        public decimal Price { get; set; }
        public DateTime Arrival { get; set; }

    }
}
