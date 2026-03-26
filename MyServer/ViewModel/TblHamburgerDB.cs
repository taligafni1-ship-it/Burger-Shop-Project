using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
   public class TblHamburgerDB:BaseDB
    {
        public TblHamburgerDB() : base("TblHamburger")
        {
        }

        public List<TblHamburger> GetList()
        {
            Select();
            return base.list.Cast<TblHamburger>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblHamburger item = new TblHamburger();
            item.HamburgerCode = Convert.ToInt32(reader["HamburgerCode"]);
            item.HamburgerName = Convert.ToString(reader["HamburgerName"]);
            item.HamburgerCompanyCode =MyDB.TblCompaniesDB.GetCompaniesByCode( Convert.ToInt32(reader["HamburgerCompanyCode"]));
            item.HamburgerCompanyPhone = Convert.ToString(reader["HamburgerCompanyPhone"]);
            item.HamburgerPicture = Convert.ToString(reader["HamburgerPicture"]);
          

            return item;

        }

        public TblHamburger GetHamburgerByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.HamburgerCode == code);
        }

        protected override BaseEntity EqualsEntity(BaseEntity updatedEntity)
        {
            throw new NotImplementedException();
        }


        //public int GetNextKey()
        //{
        //    if (GetList().Count() == 0)
        //        return 1;
        //    return GetList().Max(x => x.cCode) + 1;
        //}



        //protected override BaseEntity EqualsEntity(BaseEntity updatedEntity)
        //{
        //    //האובייקט שקיבלנו מהלקוח
        //    TblWorkers updateItem = (TblWorkers)updatedEntity;
        //    //חיפוש האוביקט הישן על פי הקוד שקיבלנו
        //    TblWorkers  item = MyDB.categoryotDB.GetCategoryByCode(updateItem.cCode);
        //    item.cCode = updateItem.cCode;
        //    item.cName = updateItem.cName;
        //    return item;

        //}
    }
}
