using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
   public class TblBreads:BaseEntity
    {
        public int BreadCode { get; set; }
        public string BreadName { get; set; }
        public TblCompanies BreadCompanyCode { get; set; }
        public string BreadCompanyPhone { get; set; }
        public string BreadPicture { get; set;}
  

        public override string[] GetKeyFields()
        {
            return new string[] { "BreadCode" };
        }

        public override string GetTableName()
        {
            return "TblBreads";
        }
    }
}
