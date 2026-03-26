using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
   public class TblCitiesDB:BaseDB
    {
        public TblCitiesDB() : base("TblCities")
        {
        }

        public List<TblCities> GetList()
        {
            Select();
            return base.list.Cast<TblCities>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblCities item = new TblCities();
            item.CityCode = Convert.ToInt32(reader["CityCode"]);
            item.CityName = Convert.ToString(reader["CityName"]);
   
            return item;

        }

        public TblCities GetCityByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.CityCode == code);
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
