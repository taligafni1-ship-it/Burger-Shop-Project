using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
  public  class TblBranchesDB:BaseDB
    {
        public TblBranchesDB() : base("TblBranches")
        {
        }

        public List<TblBranches> GetList()
        {
            Select();
            return base.list.Cast<TblBranches>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblBranches item = new TblBranches();
            item.BranchNumber = Convert.ToInt32(reader["BranchNumber"]);
            item.BranchManager = Convert.ToString(reader["BranchManager"]);
            item.BranchCity =MyDB.TblCitiesDB.GetCityByCode( Convert.ToInt32(reader["BranchCity"]));
            item.BranchAddress = Convert.ToString(reader["BranchAddress"]);
            item.BranchPhone = Convert.ToString(reader["BranchPhone"]);
            //item.BranchPhone = Convert.ToString(reader["BranchManagerPhone"]);
            return item;

        }

        public TblBranches GetBrancheByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.BranchNumber == code);
        }

        protected override BaseEntity EqualsEntity(BaseEntity updatedEntity)
        {
            throw new NotImplementedException();
        }


        public int GetNextKey()
        {
            if (GetList().Count() == 0)
                return 1;
            return GetList().Max(x => x.BranchNumber) + 1;
        }



        //protected override BaseEntity EqualsEntity(BaseEntity updatedEntity)
        //{
        //    //האובייקט שקיבלנו מהלקוח
        //    TblWorkers updateItem = (TblWorkers)updatedEntity;
        //    //חיפוש האוביקט הישן על פי הקוד שקיבלנו
        //    TblWorkers item = MyDB.tblBranchesDB.GetCategoryByCode(updateItem.cCode);
        //    item.cCode = updateItem.cCode;
        //    item.cName = updateItem.cName;
        //    return item;

        //}
    }
}
