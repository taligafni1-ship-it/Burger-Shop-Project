using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
   public class TblBreadsDB:BaseDB
    {
        public TblBreadsDB() : base("TblBreads")
        {
        }

        public List<TblBreads> GetList()
        {
            Select();
            return base.list.Cast<TblBreads>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblBreads item = new TblBreads();
            item.BreadCode = Convert.ToInt32(reader["BreadCode"]);
            item.BreadName = Convert.ToString(reader["BreadName"]);
            item.BreadCompanyCode =MyDB.TblCompaniesDB.GetCompaniesByCode( Convert.ToInt32(reader["BreadCompanyCode"]));
            item.BreadCompanyPhone = Convert.ToString(reader["BreadCompanyPhone"]);
            item.BreadPicture = Convert.ToString(reader["BreadPicture"]);
            

            return item;

        }

        public TblBreads GetBreadByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.BreadCode == code);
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
