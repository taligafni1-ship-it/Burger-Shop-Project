using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
   public class TblSauces:BaseEntity
    {
        public int SauceCode { get; set; }
        public string SauceName { get; set; }
        public TblCompanies SauceCompanyName { get; set; }
       
        public string SausePicture { get; set; }
        

        public override string[] GetKeyFields()
        {
            return new string[] { "SauceCode" };
        }

        public override string GetTableName()
        {
            return "TblSauces";
        }
    }
}
