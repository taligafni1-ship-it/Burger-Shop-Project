using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
   public class TblOrdersDB:BaseDB
    {
        public TblOrdersDB() : base("TblOrders")
        {
        }

        public List<TblOrders> GetList()
        {
            Select();
            return base.list.Cast<TblOrders>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblOrders item = new TblOrders();
            item.OrderMumber = Convert.ToInt32  (reader["OrderMumber"]);
            //item.EatingPlace = Convert.ToString(reader["EatingPlace"]);
            item.OrderDate = Convert.ToDateTime(reader["OrderDate"]);
            item.OrderHour = Convert.ToDateTime(reader["OrderHour"]);
            item.Cashier =MyDB.TblCustomersDB.GetCustomersByCode( Convert.ToString (reader["Cashier"]));
            return item;

        }

        public TblOrders GetOrderByCode(int  code)
        {
            return GetList().FirstOrDefault(x => x.OrderMumber == code);
        }

        public int GetNextKey()
        {
            if (GetList().Count() == 0)
                return 1;
            return GetList().Max(x => x.OrderMumber) + 1;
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

