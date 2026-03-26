using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TblBranches:BaseEntity
    {
        public int BranchNumber { get; set; }
        public string BranchManager { get; set; }
        public TblCities BranchCity { get; set; }
        public string BranchAddress { get; set; }
        public string BranchPhone { get; set; }
        //public int BreadsCompanyCode { get; set; }
        public override string[] GetKeyFields()
        {
            return new string[] { "BranchNumber" };
        }

        public override string GetTableName()
        {
            return "TblBranches";
        }
    }
}
