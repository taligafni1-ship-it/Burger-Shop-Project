using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
   public class TblCities:BaseEntity
    {
        public int CityCode { get; set; }
        public string CityName { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "CityCode"};
        }

        public override string GetTableName()
        {
            return "TblCities";
        }
    }
}
