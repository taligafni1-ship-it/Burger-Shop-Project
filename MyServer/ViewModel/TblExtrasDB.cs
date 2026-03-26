using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
   public class TblExtrasDB:BaseDB
    {
        public TblExtrasDB() : base("TblExtras")
        {
        }

        public List<TblExtras> GetList()
        {
            Select();
            return base.list.Cast<TblExtras>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblExtras item = new TblExtras();
            item.ExtraCode = Convert.ToInt32(reader["ExtraCode"]);
            item.ExtraName = Convert.ToString(reader["ExtraName"]);
            item.ExtraPrice = Convert.ToString(reader["ExtraPrice"]);
            item.ExtraSize = Convert.ToString(reader["ExtraSize"]);
            item.ExtraPicture = Convert.ToString(reader["ExtraPicture"]);


            return item;

        }

        public TblExtras GetExtrasByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.ExtraCode == code);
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
