using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel;
using Model;
using System.ServiceModel;

namespace Wcf
{
    [ServiceContract]
    interface IService
    {
        [OperationContract]
        List<TblBranches> GetTblBranches();
        [OperationContract]
        void AddBranche(TblBranches NewBranches);
        [OperationContract]
        void UpDateBranche(TblBranches Branches);
        [OperationContract]
        void DeleteBranche(TblBranches Branches);
        [OperationContract]
        TblBranches GetBrancheByCode(int Code);
      




      
       
        [OperationContract]
        void UpDateCities(TblCities Cities);
        [OperationContract]
        void DeleteCities(TblCities Cities);
        [OperationContract]
        TblCities GetCitiesByCode(int Code);
        [OperationContract]
        List<TblCities> GetCities();
        [OperationContract]
        void AddTblCities(TblCities NewCities);


        [OperationContract]
        void AddBreads(TblBreads NewBreads);
        [OperationContract]
        void UpDateBreads(TblBreads Breads);
        [OperationContract]
        void DeleteBreads(TblBreads Breads);
        [OperationContract]
        TblBreads GetBreadsByCode(int Code);
        [OperationContract]
        List<TblBreads>GetBreads();

        [OperationContract]
        List<TblCompanies> GetCompanies();
        [OperationContract]
        void AddCompanies(TblCompanies NewCompanies);
        [OperationContract]
        void UpDateCompanies(TblCompanies Companies);
        [OperationContract]
        void DeleteCompanies(TblCompanies Companies);
        [OperationContract]
        TblCompanies GetCompaniesByCode(int Code);




        [OperationContract]
        List<TblCustomers> GetCustomers();
        [OperationContract]
        void AddCustomers(TblCustomers NewCustomers);
        [OperationContract]
        void UpDateCustomers(TblCustomers Customers);
        [OperationContract]
        void DeleteCustomers(TblCustomers Customers);
        [OperationContract]
        TblCustomers GetCustomersByCode(string Code);





       





        [OperationContract]
        List<TblDetailOrderExtras> GetDetailOrderExtras();
        [OperationContract]
        void AddDetailOrderExtras(TblDetailOrderExtras NewDetailOrderExtras);
        [OperationContract]
        void UpDateDetailOrderExtras(TblDetailOrderExtras DetailOrderExtras);
        [OperationContract]
        void DeleteDetailOrderExtras(TblDetailOrderExtras DetailOrderExtras);
        [OperationContract]
        TblDetailOrderExtras GetDetailOrderExtrasByCode(int Code, int Code2);





        [OperationContract]
        List<TblDetailOrderVegetable> GetDetailOrderVegetable();
        [OperationContract]
        void AddDetailOrderVegetable(TblDetailOrderVegetable NewDetailOrderVegetable);
        [OperationContract]
        void UpDateDetailOrderVegetable(TblDetailOrderVegetable DetailOrderVegetable);
        [OperationContract]
        void DeleteDetailOrderVegetable(TblDetailOrderVegetable DetailOrderVegetable);
        [OperationContract]
        TblDetailOrderExtras GetDetailOrderVegetableByCode(int Code, int Code2);






        [OperationContract]
        List<TblDetalOrderSauces> GetDetalOrderSauces();
        [OperationContract]
        void AddDetalOrderSauces(TblDetalOrderSauces NewDetalOrderSauces);
        [OperationContract]
        void UpDateDetalOrderSauces(TblDetalOrderSauces DetalOrderSauces);
        [OperationContract]
        void DeleteDetalOrderSauces(TblDetalOrderSauces DetalOrderSauces);
        //[OperationContract]
        //TblDetalOrderSauces GetDetalOrderSaucesByCode(int Code, int Code2);





        [OperationContract]
        List<TblExtras> getExtras();
        [OperationContract]
        void AddExtras(TblExtras NewExtras);
        [OperationContract]
        void UpDateExtras(TblExtras Extras);
        [OperationContract]
        void DeleteExtras(TblExtras Extras);
        [OperationContract]
        TblExtras GetExtrasByCode(int Code);






        [OperationContract]
        List<TblHamburger> GetHamburger();
        [OperationContract]
        void AddHamburger(TblHamburger NewHamburger);
        [OperationContract]
        void UpDateHamburger(TblHamburger Hamburger);
        [OperationContract]
        void DeleteHamburger(TblHamburger Hamburger);
        [OperationContract]
        TblHamburger GetHamburgerByCode(int Code);






        [OperationContract]
        List<TblManegers> GetManegers();
        [OperationContract]
        void AddManegers(TblManegers NewManegers);
        [OperationContract]
        void UpDateManegers(TblManegers Manegers);
        [OperationContract]
        void DeleteManegers(TblManegers Manegers);
        //[OperationContract]
        //TblManegers GetManegersByCode(int Code);





        




        [OperationContract]
        List<TblSauces> GetSauces();
        [OperationContract]
        void AddTblSauces(TblSauces NewTblSauces);
        [OperationContract]
        void UpDateTblSauces(TblSauces TblSauces);
        [OperationContract]
        void DeleteSauces(TblSauces Sauces);
        [OperationContract]
        TblSauces GetSaucesByCode(int Code);





        [OperationContract]
        List<TblOrderDetails> GetTblOrderDetails();
        [OperationContract]
        TblOrderDetails AddTblOrderDetails(TblOrderDetails NewTblOrderDetails);
        [OperationContract]
        void UpDateTblOrderDetails(TblOrderDetails TblOrderDetails);
        [OperationContract]
        void DeleteOrderDetails(TblOrderDetails OrderDetails);
        [OperationContract]
        TblOrderDetails GetOrderDetailsByCode(int Code);








        [OperationContract]
        List<TblVegetables> GetTblVegetables();
        [OperationContract]
        void AddTblVegetables(TblVegetables NewTblVegetables);
        [OperationContract]
        void UpDateTblVegetables(TblVegetables TblVegetables);
        [OperationContract]
        void DeleteVegetabless(TblVegetables Vegetables);
        [OperationContract]
        TblVegetables GetVegetablesByCode(int Code);







        [OperationContract]
        List<TblWorkers> GetTblWorkers();
        [OperationContract]
        void AddTblWorkers(TblWorkers NewTblWorkers);
        [OperationContract]
        void UpDateTblWorkers(TblWorkers TblWorkers);
        [OperationContract]
        void DeleteWorkers(TblWorkers Workers);
        [OperationContract]
        TblWorkers GetWorkersByCode(string Code);




        [OperationContract]
        List<TblOrders> GetTblOrders();
        [OperationContract]
        TblOrders AddTblOrders(TblOrders NewTblOrders);
        [OperationContract]
        void UpDateTblOrders(TblOrders Orders);
        [OperationContract]
        void DeleteOrders(TblOrders OrderS);
        [OperationContract]
        TblOrders GetOrdersByCode(int Code);
        [OperationContract]
        TblCustomers LoginCustomerByCodePass(string CustomerId, string phone);
        [OperationContract]
        TblManegers LoginManegersByCodePass(string ManegerCode, TblManegers code);
        [OperationContract]
        byte[] GetImage(string fileName);
        [OperationContract]
        void SaveImage(byte[] imageArray, string fileName);
        [OperationContract]
        TblManegers LoginManegersByCode(string ManegerCode);

    }


}

