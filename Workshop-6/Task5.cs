using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop_6
{
    public class CashierSales
    {
        public string CashierID { get; set; }
        public double SalesAmount { get; set; }
    }

    //  Applicants
    public class Applicant
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    // Music
    public class Song
    {
        public string Title { get; set; }
        public int DurationInSeconds { get; set; }
    }


}
