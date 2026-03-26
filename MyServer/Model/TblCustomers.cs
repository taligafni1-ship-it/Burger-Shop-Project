using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
   public class TblCustomers:BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public TblCities City { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string CustomerId { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "CustomerId" };
        }

        public override string GetTableName()
        {
            return "TblCustomers";
        }
    }
}
