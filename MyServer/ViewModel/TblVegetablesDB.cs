using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public  class TblVegetablesDB :BaseDB
    {
        public TblVegetablesDB() : base("TblVegetables")
        {
        }

        public List<TblVegetables> GetList()
        {
            Select();
            return base.list.Cast<TblVegetables>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblVegetables item = new TblVegetables();
            item.VegetablesCode = Convert.ToInt32(reader["VegetablesCode"]);
            item.VegetablesName = Convert.ToString(reader["VegetablesName"]);
            item.VegetablesCompanyName = Convert.ToString(reader["VegetablesCompanyName"]);
            item.VegetablesCompanyPhone =MyDB.TblCompaniesDB.GetCompaniesByCode(Convert.ToInt32(reader["VegetablesCompanyPhone"]));
            item.VegetablesPicture = Convert.ToString(reader["VegetablesPicture"]);
            item.CompanyVegetablesCode = Convert.ToString(reader["CompanyVegetablesCode"]);
            return item;

        }
        //public int GetNextKey()
        //{
        //    if (GetList().Count() == 0)
        //        return 1;
        //    return GetList().Max(x => x.cCode) + 1;
        //}

        public TblVegetables GetVegetableByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.VegetablesCode == code);
        }

        protected override BaseEntity EqualsEntity(BaseEntity updatedEntity)
        {
            throw new NotImplementedException();
        }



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
    

