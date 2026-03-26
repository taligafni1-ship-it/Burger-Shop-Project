using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TblOrders:BaseEntity
    {
        public int OrderMumber { get; set; }
        public DateTime OrderDate { get; set; }
        //public string EatingPlace { get; set; }
        public DateTime OrderHour { get; set; }
        public TblCustomers Cashier { get; set; }
        //public string WayPay { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "OrderMumber" };
        }

        public override string GetTableName()
        {
            return "TblOrders";
        }
    }
}

