using Model;
using System.Collections.Generic;
using System.IO;
using ViewModel;


namespace Wcf
{
    public class Service : IService
    {
        public void AddBranche(TblBranches NewBranches)
        {
            NewBranches.BranchNumber = MyDB.tblBranchesDB.GetNextKey();
            MyDB.tblBranchesDB.Add(NewBranches);
            MyDB.tblBranchesDB.SaveChanges();
        }

        public void DeleteBranche(TblBranches Branches)
        {
            MyDB.tblBranchesDB.Delete(Branches);
            MyDB.TblCustomersDB.SaveChanges();
        }
        public void UpDateBranche(TblBranches Branches)
        {
            MyDB.tblBranchesDB.Update(Branches);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public TblBranches GetBrancheByCode(int Code)
        {
            return MyDB.tblBranchesDB.GetBrancheByCode(Code);
        }

        public List<TblBranches> GetTblBranches()
        {
            return MyDB.tblBranchesDB.GetList();
        }

        public List<TblBreads> GetBreads()
        {
            return MyDB.TblBreadsDB.GetList();
        }

        public void AddBreads(TblBreads NewBreads)
        {
            MyDB.TblBreadsDB.Add(NewBreads);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void UpDateBreads(TblBreads Breads)
        {
            MyDB.TblBreadsDB.Update(Breads);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteBreads(TblBreads Breads)
        {
            MyDB.TblBreadsDB.Delete(Breads);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public TblBreads GetBreadsByCode(int Code)
        {
            return MyDB.TblBreadsDB.GetBreadByCode(Code);
        }

        public List<TblCompanies> GetCompanies()
        {
            return MyDB.TblCompaniesDB.GetList();
        }

        public void AddCompanies(TblCompanies NewCompanies)
        {
            MyDB.TblCompaniesDB.Add(NewCompanies);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void UpDateCompanies(TblCompanies Companies)
        {
            MyDB.TblCompaniesDB.Update(Companies);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteCompanies(TblCompanies Companies)
        {
            MyDB.TblCompaniesDB.Delete(Companies);
            MyDB.TblCustomersDB.SaveChanges();
        }



        public List<TblCustomers> GetCustomers()
        {
            return MyDB.TblCustomersDB.GetList();
        }

        public void AddCustomers(TblCustomers NewCustomers)
        {
            MyDB.TblCustomersDB.Add(NewCustomers);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void UpDateCustomers(TblCustomers Customers)
        {
            MyDB.TblCustomersDB.Update(Customers);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteCustomers(TblCustomers Customers)
        {
            MyDB.TblCustomersDB.Delete(Customers);
            MyDB.TblCustomersDB.SaveChanges();
        }


   

 

        public List<TblDetailOrderExtras> GetDetailOrderExtras()
        {
            return MyDB.TblDetailOrderExtrasDB.GetList();
        }

        public void AddDetailOrderExtras(TblDetailOrderExtras NewDetailOrderExtras)
        {
            NewDetailOrderExtras.OrderDetailCode = MyDB.TblDetailOrderExtrasDB.GetNextKey();
            MyDB.TblDetailOrderExtrasDB.Add(NewDetailOrderExtras);
            MyDB.TblDetailOrderExtrasDB.SaveChanges();
        }

        public void UpDateDetailOrderExtras(TblDetailOrderExtras DetailOrderExtras)
        {
            MyDB.TblDetailOrderExtrasDB.Update(DetailOrderExtras);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteDetailOrderExtras(TblDetailOrderExtras DetailOrderExtras)
        {
            MyDB.TblDetailOrderExtrasDB.Delete(DetailOrderExtras);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public TblDetailOrderExtras GetDetailOrderExtrasByCode(int Code, int Code2)
        {
            return MyDB.TblDetailOrderExtrasDB.GetDetailOrderExtrasByCode(Code, Code2);
        }

        public List<TblDetailOrderVegetable> GetDetailOrderVegetable()
        {
            return MyDB.TblDetailOrderVegetableDB.GetList();
        }

        public void AddDetailOrderVegetable(TblDetailOrderVegetable NewDetailOrderVegetable)
        {
            NewDetailOrderVegetable.OrderDetailCode = MyDB.TblDetailOrderVegetableDB.GetNextKey();
            MyDB.TblDetailOrderVegetableDB.Add(NewDetailOrderVegetable);
            MyDB.TblDetailOrderVegetableDB.SaveChanges();
        }

        public void UpDateDetailOrderVegetable(TblDetailOrderVegetable DetailOrderVegetable)
        {
            MyDB.TblDetailOrderVegetableDB.Update(DetailOrderVegetable);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteDetailOrderVegetable(TblDetailOrderVegetable DetailOrderVegetable)
        {
            MyDB.TblDetailOrderVegetableDB.Delete(DetailOrderVegetable);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public TblDetailOrderExtras GetDetailOrderVegetableByCode(int Code, int Code2)
        {
            return MyDB.TblDetailOrderExtrasDB.GetDetailOrderExtrasByCode(Code, Code2);
        }

        public List<TblDetalOrderSauces> GetDetalOrderSauces()
        {
            return MyDB.TblDetalOrderSaucesDB.GetList();
        }

        public void AddDetalOrderSauces(TblDetalOrderSauces NewDetalOrderSauces)
        {
            NewDetalOrderSauces.OrderDetailCode = MyDB.TblDetalOrderSaucesDB.GetNextKey();
            MyDB.TblDetalOrderSaucesDB.Add(NewDetalOrderSauces);
            MyDB.TblDetalOrderSaucesDB.SaveChanges();
        }

        public void UpDateDetalOrderSauces(TblDetalOrderSauces DetalOrderSauces)
        {
            MyDB.TblDetalOrderSaucesDB.Update(DetalOrderSauces);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteDetalOrderSauces(TblDetalOrderSauces DetalOrderSauces)
        {
            MyDB.TblDetalOrderSaucesDB.Delete(DetalOrderSauces);
            MyDB.TblCustomersDB.SaveChanges();
        }

        //public TblDetalOrderSauces GetDetalOrderSaucesByCode(int Code, int Code2)
        //{
        //    return MyDB.TblDetalOrderSaucesDB.GetSauceByCode(Code, Code2);
        //}

        public List<TblExtras> getExtras()
        {
            return MyDB.TblExtrasDB.GetList();
        }

        public void AddExtras(TblExtras NewExtras)
        {
            MyDB.TblExtrasDB.Add(NewExtras);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void UpDateExtras(TblExtras Extras)
        {
            MyDB.TblExtrasDB.Update(Extras);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteExtras(TblExtras Extras)
        {
            MyDB.TblExtrasDB.Delete(Extras);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public TblExtras GetExtrasByCode(int Code)
        {
            return MyDB.TblExtrasDB.GetExtrasByCode(Code);
        }

        public List<TblHamburger> GetHamburger()
        {
            return MyDB.TblHamburgerDB.GetList();
        }

        public void AddHamburger(TblHamburger NewHamburger)
        {
            MyDB.TblHamburgerDB.Add(NewHamburger);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void UpDateHamburger(TblHamburger Hamburger)
        {
            MyDB.TblHamburgerDB.Update(Hamburger);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteHamburger(TblHamburger Hamburger)
        {
            MyDB.TblHamburgerDB.Delete(Hamburger);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public TblHamburger GetHamburgerByCode(int Code)
        {
            return MyDB.TblHamburgerDB.GetHamburgerByCode(Code);
        }

        public List<TblManegers> GetManegers()
        {
            return MyDB.TblManegersDB.GetList();
        }

        public void AddManegers(TblManegers NewManegers)

        {
            MyDB.TblManegersDB.Add(NewManegers);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void UpDateManegers(TblManegers Manegers)
        {
            MyDB.TblManegersDB.Update(Manegers);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteManegers(TblManegers Manegers)
        {
            MyDB.TblManegersDB.Delete(Manegers);
            MyDB.TblCustomersDB.SaveChanges();
        }

        //public TblManegers GetManegersByCode(int Code)
        //{
        //    return MyDB.TblManegersDB.GetManegersByCode(Code);
        //}

       

        public List<TblSauces> GetSauces()
        {
            return MyDB.TblSaucesDB.GetList();
        }

        public void AddTblSauces(TblSauces NewTblSauces)
        {
            MyDB.TblSaucesDB.Add(NewTblSauces);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void UpDateTblSauces(TblSauces TblSauces)
        {
            MyDB.TblSaucesDB.Update(TblSauces);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteSauces(TblSauces Sauces)
        {
            MyDB.TblSaucesDB.Delete(Sauces);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public TblSauces GetSaucesByCode(int Code)
        {
            return MyDB.TblSaucesDB.GetSauceByCode(Code);
        }

        public List<TblOrderDetails> GetTblOrderDetails()
        {
            return MyDB.TblOrderDetailsDB.GetList();
        }

        public TblOrderDetails AddTblOrderDetails(TblOrderDetails NewTblOrderDetails)
        {
            NewTblOrderDetails.OrderDetailCode = MyDB.TblOrderDetailsDB.GetNextKey();
            MyDB.TblOrderDetailsDB.Add(NewTblOrderDetails);
            MyDB.TblOrderDetailsDB.SaveChanges();
            return NewTblOrderDetails;
        }

        public void UpDateTblOrderDetails(TblOrderDetails TblOrderDetails)
        {
            MyDB.TblOrderDetailsDB.Update(TblOrderDetails);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteOrderDetails(TblOrderDetails OrderDetails)
        {
            MyDB.TblOrderDetailsDB.Delete(OrderDetails);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public TblOrderDetails GetOrderDetailsByCode(int Code)
        {
            return MyDB.TblOrderDetailsDB.GetOrderDetailsByCode(Code);
        }

        public List<TblVegetables> GetTblVegetables()
        {
            return MyDB.TblVegetablesDB.GetList();
        }

        public void AddTblVegetables(TblVegetables NewTblVegetables)
        {
            MyDB.TblVegetablesDB.Add(NewTblVegetables);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void UpDateTblVegetables(TblVegetables TblVegetables)
        {
            MyDB.TblVegetablesDB.Update(TblVegetables);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteVegetabless(TblVegetables Vegetables)
        {
            MyDB.TblVegetablesDB.Delete(Vegetables);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public TblVegetables GetVegetablesByCode(int Code)
        {
            return MyDB.TblVegetablesDB.GetVegetableByCode(Code);
        }

        public List<TblWorkers> GetTblWorkers()
        {
            return MyDB.TblWorkersDB.GetList();
        }

        public void AddTblWorkers(TblWorkers NewTblWorkers)
        {
            MyDB.TblWorkersDB.Add(NewTblWorkers);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void UpDateTblWorkers(TblWorkers TblWorkers)
        {
            MyDB.TblWorkersDB.Update(TblWorkers);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteWorkers(TblWorkers Workers)
        {
            MyDB.TblWorkersDB.Delete(Workers);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public TblWorkers GetWorkersByCode(string Code)
        {
            return MyDB.TblWorkersDB.GetWorkerByCode(Code);
        }

        public List<TblOrders> GetTblOrders()
        {
            return MyDB.TblOrdersDB.GetList();
        }

        public TblOrders AddTblOrders(TblOrders NewTblOrders)
        {
            NewTblOrders.OrderMumber = MyDB.TblOrdersDB.GetNextKey();
            MyDB.TblOrdersDB.Add(NewTblOrders);
            MyDB.TblOrdersDB.SaveChanges();
            return NewTblOrders;

        }

        public void UpDateTblOrders(TblOrders Orders)
        {
            MyDB.TblOrdersDB.Update(Orders);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteOrders(TblOrders OrderS)
        {
            MyDB.TblOrdersDB.Delete(OrderS);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public TblCustomers GetCustomersByCode(string Code)
        {
            return MyDB.TblCustomersDB.GetCustomersByCode(Code);
        }

        //public TblWorkers GetWorkersByCode(string Code)
        //{
        //    return MyDB.TblWorkersDB.GetWorkerByCode(Code);
        //}

        public TblCompanies GetCompaniesByCode(int Code)
        {
            return MyDB.TblCompaniesDB.GetCompaniesByCode(Code);
        }

        public TblCustomers LoginCustomerByCodePass(string CustomerId, string phone)
        {
            return MyDB.TblCustomersDB.LoginCustomerByCodePass(CustomerId, phone);
        }

        public TblManegers LoginManegersByCodePass(string ManegerCode, TblManegers code)
        {
            return LoginManegersByCodePass(ManegerCode, code);
        }

        public TblOrders GetOrdersByCode(int Code)
        {
            return MyDB.TblOrdersDB.GetOrderByCode(Code);
        }

        //public List<TblCities> GetTblCities()
        //{
        //    return MyDB.TblCitiesDB.GetList();
        //}

        public void AddTblCities(TblCities NewCities)
        {
            MyDB.TblCitiesDB.Add(NewCities);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void UpDateCities(TblCities Cities)
        {
            MyDB.TblCitiesDB.Update(Cities);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public void DeleteCities(TblCities Cities)
        {
            MyDB.TblCitiesDB.Delete(Cities);
            MyDB.TblCustomersDB.SaveChanges();
        }

        public TblCities GetCitiesByCode(int Code)
        {
            return MyDB.TblCitiesDB.GetCityByCode(Code);
        }

        public List<TblCities> GetCities()
        {
            return MyDB.TblCitiesDB.GetList();
        }

        public byte[] GetImage(string fileName)
        {
            string path = BaseDB.GetCurrentPath() + @"Pictures\" + fileName;
            if (File.Exists(path))
                return File.ReadAllBytes(path);//קורא את קובץ התמונה מהמקום שלה וממיר אותה למערך ביטים
            return null;//או תמונת ברירת מחדל
        }
        public void SaveImage(byte[] imageArray, string fileName)
        {
            var stream = new MemoryStream(imageArray);
            System.Drawing.Image img = System.Drawing.Image.FromStream(stream);
            string path = BaseDB.GetCurrentPath() + @"Pictures\" + fileName;
            img.Save(path);
        }

        public TblManegers LoginManegersByCode(string ManegerCode)
        {
            return MyDB.TblManegersDB .LoginManegersByCode(ManegerCode);
        }
    }
}
