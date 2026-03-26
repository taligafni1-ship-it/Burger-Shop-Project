using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
   public class TblCompanies:BaseEntity
    {
        public string CompanyAddress { get; set; }
        public int CompanyCode { get; set; }
        public string CompanyMail { get; set; }
        public string CompanyPhone { get; set; }
        public string CompanyLogo { get; set; }
        public string CompanyName { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "CompanyCode" };
        }

        public override string GetTableName()
        {
            return "TblCompanies";
        }
    }
}
