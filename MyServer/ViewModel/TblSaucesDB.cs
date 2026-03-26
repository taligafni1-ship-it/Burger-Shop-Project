using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
   public class TblSaucesDB:BaseDB
    {
        public TblSaucesDB() : base("TblSauces")
        {
        }

        public List<TblSauces> GetList()
        {
            Select();
            return base.list.Cast<TblSauces>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblSauces item = new TblSauces();
            item.SauceCode = Convert.ToInt32(reader["SauceCode"]);
            item.SauceName = Convert.ToString(reader["SauceName"]);
            item.SauceCompanyName =MyDB.TblCompaniesDB.GetCompaniesByCode( Convert.ToInt32(reader["CompanyCode"]));
        
            item.SausePicture = Convert.ToString(reader["SausePicture"]);
            
            return item;

        }

        public TblSauces GetSauceByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.SauceCode == code);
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

