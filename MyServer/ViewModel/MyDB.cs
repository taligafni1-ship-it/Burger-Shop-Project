using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
  public  class MyDB
    {
        public static TblBranchesDB tblBranchesDB = new TblBranchesDB();
        public static TblBreadsDB TblBreadsDB = new TblBreadsDB();
        public static TblCitiesDB TblCitiesDB = new TblCitiesDB();
        public static TblCompaniesDB TblCompaniesDB = new TblCompaniesDB();
        public static TblCustomersDB TblCustomersDB = new TblCustomersDB();
       
        public static TblDetailOrderExtrasDB TblDetailOrderExtrasDB = new TblDetailOrderExtrasDB();
        public static TblDetailOrderVegetableDB TblDetailOrderVegetableDB = new TblDetailOrderVegetableDB();
        public static TblDetalOrderSaucesDB TblDetalOrderSaucesDB = new TblDetalOrderSaucesDB();
        public static TblExtrasDB TblExtrasDB = new TblExtrasDB();
        public static TblHamburgerDB TblHamburgerDB = new TblHamburgerDB();
        public static TblManegersDB TblManegersDB = new TblManegersDB();
       
        public static TblOrderDetailsDB TblOrderDetailsDB = new TblOrderDetailsDB();
        public static TblOrdersDB TblOrdersDB = new TblOrdersDB();
        public static TblSaucesDB TblSaucesDB = new TblSaucesDB();
        public static TblVegetablesDB TblVegetablesDB = new TblVegetablesDB();
        public static TblWorkersDB TblWorkersDB = new TblWorkersDB();
       
    }
}
