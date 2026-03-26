using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
namespace ViewModel
{
    public class TblWorkersDB : BaseDB
    {
        public TblWorkersDB() : base("TblWorkers")
        {
        }

        public List<TblWorkers> GetList()
        {
            Select();
            return base.list.Cast<TblWorkers>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblWorkers item = new TblWorkers();
            item.WorkerId = Convert.ToString(reader["WorkerId"]);
            item.WorkerFirstName = Convert.ToString(reader["WorkerFirstName"]);
            item.WorkerLastName = Convert.ToString(reader["WorkerLastName"]);
            item.WorkerAge = Convert.ToDateTime(reader["WorkerAge"]);
            item.WorkerAddress = Convert.ToString(reader["WorkerAddress"]);
            return item;

        }

        public TblWorkers GetWorkerByCode(string  code)
        {
            return GetList().FirstOrDefault(x => x.WorkerId  == code);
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
