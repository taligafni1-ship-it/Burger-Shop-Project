using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
  public  class TblCompaniesDB:BaseDB
    {
        public TblCompaniesDB() : base("TblCompanies")
        {
        }

        public List<TblCompanies> GetList()
        {
            Select();
            return base.list.Cast<TblCompanies>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblCompanies item = new TblCompanies();
            item.CompanyAddress = Convert.ToString(reader["CompanyAddress"]);
            item.CompanyCode = Convert.ToInt32(reader["CompanyCode"]);
            item.CompanyMail = Convert.ToString(reader["CompanyMail"]);
            item.CompanyPhone = Convert.ToString(reader["CompanyPhone"]);
            item.CompanyLogo = Convert.ToString(reader["CompanyLogo"]);
            item.CompanyName = Convert.ToString(reader["CompanyName"]);

            return item;

        }

        public TblCompanies GetCompaniesByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.CompanyCode == code);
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
