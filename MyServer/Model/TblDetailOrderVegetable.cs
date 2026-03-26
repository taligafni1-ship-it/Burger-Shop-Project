using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TblDetailOrderVegetable:BaseEntity
    {
        public int OrderDetailCode { get; set; }
        public TblVegetables VegetableCode { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "OrderDetailCode,VegetableCode" };
            
        }

        public override string GetTableName()
        {
            return "TblDetailOrderVegetable";
        }
    }
}
