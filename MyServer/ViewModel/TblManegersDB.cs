using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class TblManegersDB : BaseDB
    {
        public TblManegersDB() : base("TblManegers")
        {
        }

        public List<TblManegers> GetList()
        {
            Select();
            return base.list.Cast<TblManegers>().ToList();
        }

        protected override BaseEntity CreateModel()
        {
            TblManegers item = new TblManegers();
            item.ManegerCode = Convert.ToString (reader["ManegerCode"]);
            item.CodeBranch =MyDB .tblBranchesDB .GetBrancheByCode ( Convert.ToInt32(reader["CodeBranch"]));
           

            return item;

        }

        public TblManegers GetManegersByCode(String  code)
        {
            return GetList().FirstOrDefault(x => x.ManegerCode == code);
        }

        protected override BaseEntity EqualsEntity(BaseEntity updatedEntity)
        {
            throw new NotImplementedException();
        }
        public TblManegers LoginManegersByCodePass(string  ManegerCode, int CodeBranch)
        {
            return GetList().FirstOrDefault(x => x.ManegerCode == ManegerCode && x.CodeBranch.BranchNumber == CodeBranch);
        }
        public TblManegers LoginManegersByCode(string ManegerCode)
        {
            return GetList().FirstOrDefault(x => x.ManegerCode == ManegerCode);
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
