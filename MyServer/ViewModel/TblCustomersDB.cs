using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
  public  class TblCustomersDB:BaseDB
    {
        public TblCustomersDB() : base("TblCustomers")
        {
        }

        public List<TblCustomers> GetList()
        {
            Select();
            return base.list.Cast<TblCustomers>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblCustomers item = new TblCustomers();
            item.FirstName = Convert.ToString(reader["FirstName"]);
            item.LastName = Convert.ToString(reader["LastName"]);
            item.City = MyDB.TblCitiesDB.GetCityByCode( Convert.ToInt32(reader["City"]));
            item.Address = Convert.ToString(reader["Address"]);
            item.Phone = Convert.ToString(reader["Phone"]);
            item.CustomerId = Convert.ToString(reader["CustomerId"]);

            return item;

        }

        public TblCustomers GetCustomersByCode(string code)
        {
            return GetList().FirstOrDefault(x => x.Phone == code);
        }

        protected override BaseEntity EqualsEntity(BaseEntity updatedEntity)
        {
            throw new NotImplementedException();
        }
        public TblCustomers LoginCustomerByCodePass(string CustomerId, string phone)
        {
            return GetList().FirstOrDefault(x => x.CustomerId == CustomerId && x.Phone == phone);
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
