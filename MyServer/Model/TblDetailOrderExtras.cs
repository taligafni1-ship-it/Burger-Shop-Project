using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TblDetailOrderExtras:BaseEntity
    {
        public int OrderDetailCode { get; set; }
        public TblExtras ExtraCode { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "OrderDetailCode,ExtraCode" };
        }

        public override string GetTableName()
        {
            return "TblDetailOrderExtras";
        }
    }
}
