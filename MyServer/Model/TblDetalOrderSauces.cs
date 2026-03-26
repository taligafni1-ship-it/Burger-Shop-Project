using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
   public class TblDetalOrderSauces:BaseEntity
    {
        public int OrderDetailCode { get; set; }
        public TblSauces SaucesCode { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "OrderDetailCode,SaucesCode" };
        }

        public override string GetTableName()
        {
            return "TblDetalOrderSauces";
        }
    }
}
