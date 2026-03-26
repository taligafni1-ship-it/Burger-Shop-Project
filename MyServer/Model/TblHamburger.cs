using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TblHamburger : BaseEntity
    {
        public int HamburgerCode { get; set; }
        public string HamburgerName { get; set; }
        public TblCompanies HamburgerCompanyCode { get; set; }
        public string HamburgerCompanyPhone { get; set; }
        public string HamburgerPicture { get; set; }
        

        public override string[] GetKeyFields()
        {
            return new string[] { "HamburgerCode" };
        }

        public override string GetTableName()
        {
            return "TblHamburger";
        }
    }
}
