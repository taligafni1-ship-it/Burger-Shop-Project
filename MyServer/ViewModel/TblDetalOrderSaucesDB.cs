using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
   public class TblDetalOrderSaucesDB:BaseDB
    {
        public TblDetalOrderSaucesDB() : base("TblDetalOrderSauces")
        {
        }

        public List<TblDetalOrderSauces> GetList()
        {
            Select();
            return base.list.Cast<TblDetalOrderSauces>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblDetalOrderSauces item = new TblDetalOrderSauces();
            item.OrderDetailCode = Convert.ToInt32(reader["OrderDetailCode"]);
            item.SaucesCode =MyDB.TblSaucesDB.GetSauceByCode( Convert.ToInt32(reader["SaucesCode"]));

            return item;

        }

        public TblDetalOrderSauces GetSauceByCode(int code,TblSauces SaucesCode)
        {
            return GetList().FirstOrDefault(x => x.OrderDetailCode == code && x.SaucesCode == SaucesCode);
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
