using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
  public  class TblOrderDetailsDB : BaseDB
    {
        public TblOrderDetailsDB() : base("TblOrderDetails")
        {
        }

        public List<TblOrderDetails> GetList()
        {
            Select();
            return base.list.Cast<TblOrderDetails>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblOrderDetails item = new TblOrderDetails();
            item.OrderDetailCode = Convert.ToInt32(reader["OrderDetailCode"]);
            item.OrderNumber =MyDB.TblOrdersDB.GetOrderByCode((Convert.ToInt32(reader["OrderNumber"])));
            item.BreadCode = MyDB.TblBreadsDB.GetBreadByCode (Convert.ToInt32(reader["BreadCode"]));
            item.HamburgerCode =MyDB.TblHamburgerDB.GetHamburgerByCode( Convert.ToInt32(reader["HamburgerCode"]));
           
            return item;

        }

        public TblOrderDetails GetOrderDetailsByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.OrderDetailCode == code);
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
