using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
   public class TblDetailOrderExtrasDB:BaseDB
    {
        public TblDetailOrderExtrasDB() : base("TblDetailOrderExtras")
        {
        }

        public List<TblDetailOrderExtras> GetList()
        {
            Select();
            return base.list.Cast<TblDetailOrderExtras>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblDetailOrderExtras item = new TblDetailOrderExtras();
            item.OrderDetailCode = Convert.ToInt32(reader["OrderDetailCode"]);
            item.ExtraCode =MyDB.TblExtrasDB.GetExtrasByCode( Convert.ToInt32(reader["ExtraCode"]));

            return item;

        }

        public TblDetailOrderExtras GetDetailOrderExtrasByCode(int code,int ExtraCode)
        {
            return GetList().FirstOrDefault(x => x.OrderDetailCode == code&& x.ExtraCode.ExtraCode  == ExtraCode);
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
