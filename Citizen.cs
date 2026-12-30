using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Governmental_Documents_System
{
    internal class Citizen:User
    {
        private double _Balance;
        public double Balance {  get { return _Balance; } set { _Balance = value; } }
        private Citizen(string name, string password, double balance):base(name, password) 
        { 
        
        Balance= balance;
        
        
        }

        public static Citizen Find(string name,string password)
        {
            return null;
        }

        public static List<Citizen> Load()
        {
            return null;
        }

        public static void Store(List<Citizen> citizens)
        {

        }

        public void CreateApplication()
        {

        }

        public void UpdateApplication()
        {

        }

        public void ViewApplications()
        {

        }

        public void SubmitRequest()
        {

        }

        public void PayRequest()
        {


        }

        private void AddDocuments(Application app)
        {

        }

        private void RemoveDocuments(Application app)
        {

        }

        private void ViewAvailableDocs(Application app)
        {

        }

        private void ViewAppDocs(Application app)
        {

        }

        private double CalculateSubtotal(List<string> DocsId)
        {
            return 0;

        }

        private double CalculateDiscount(double subtotal)
        {
            return 0;
        }

        private double CalculateTotalAmount(double subtotal,double discount,string destination)
        {
            return 0;
        }




    }
   
}
