using System;
using System.Collections.Generic;
using System.Text;

namespace LINQ
{
    public class SalesEmployee : Employee
    {
        public decimal SalesAmount { get; set; }
        public int SalesCount { get; set; }
        // Hereta Department de Employee
    }

}
