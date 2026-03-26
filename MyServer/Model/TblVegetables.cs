using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TblVegetables:BaseEntity
    {
        public int VegetablesCode { get; set; }
        public string VegetablesName { get; set; }
        public string VegetablesCompanyName { get; set; }
        public TblCompanies VegetablesCompanyPhone { get; set; }
        public string VegetablesPicture { get; set; }
        public string CompanyVegetablesCode { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "VegetablesCode" };
        }

        public override string GetTableName()
        {
            return "TblVegetables";
        }
    }
}
