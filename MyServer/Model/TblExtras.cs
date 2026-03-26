using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
   public class TblExtras:BaseEntity
    {
        public int ExtraCode { get; set; }
        public string ExtraName { get; set; }
        public string ExtraPrice { get; set; }
        public string ExtraSize { get; set; }
        public string ExtraPicture { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "ExtraCode" };
        }

        public override string GetTableName()
        {
            return "TblExtras";
        }
    }
}
