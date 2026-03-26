using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
   public class TblDetailOrderVegetableDB:BaseDB
    {
        public TblDetailOrderVegetableDB() : base("TblDetailOrderVegetable")
        {
        }

        public List<TblDetailOrderVegetable> GetList()
        {
            Select();
            return base.list.Cast<TblDetailOrderVegetable>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblDetailOrderVegetable item = new TblDetailOrderVegetable();
            item.OrderDetailCode = Convert.ToInt32(reader["OrderDetailCode"]);
            item.VegetableCode =MyDB.TblVegetablesDB.GetVegetableByCode( Convert.ToInt32(reader["VegetableCode"]));

            return item;

        }

        public TblDetailOrderVegetable GetDetailOrderVegetableByCode(int code,TblVegetables VegetableCode)
        {
            return GetList().FirstOrDefault(x => x.OrderDetailCode == code && x.VegetableCode == VegetableCode);
        }

        protected override BaseEntity EqualsEntity(BaseEntity updatedEntity)
        {
            throw new NotImplementedException();
        }


        public int GetNextKey()
        {
            if (GetList().Count() == 0)
                return 1;
            return GetList().Max(x => x.OrderDetailCode) + 1;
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
