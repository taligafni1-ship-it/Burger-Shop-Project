using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TblOrderDetails : BaseEntity
    {
        public int OrderDetailCode { get; set; }
        public TblOrders OrderNumber { get; set; }
        public TblBreads BreadCode { get; set; }
        public TblHamburger HamburgerCode { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "OrderDetailCode" };
        }

        public override string GetTableName()
        {
            return "TblOrderDetails";
        }
    }
}
