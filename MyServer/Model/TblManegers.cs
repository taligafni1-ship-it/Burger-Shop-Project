using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
   public class TblManegers:BaseEntity
    {
        public String  ManegerCode { get; set; }
        public TblBranches CodeBranch { get; set; }
        public string PhoneManeger { get; set; }
        public string ManegerName { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "ManegerCode" };
        }

        public override string GetTableName()
        {
            return "TblManegers";
        }
    }
}
