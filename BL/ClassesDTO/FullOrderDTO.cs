using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.ClassesDTO
{
    public class FullOrderDTO
    {
        public RentsDTO Rent { get; set; }
        public PayMentsDTO Payment { get; set; }
    }
}
