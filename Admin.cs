using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Governmental_Documents_System
{
    internal class Admin:User
    {
        private Admin(string name,string password):base(name, password) 
        { 
        
        
        }

        public static Admin Find(string name,string password)
        {
            return null;
        }

        public void AddNewDocument()
        {

        }
        public void ViewAllRequests()
        {

        }
        public void ViewAllDocuments()
        {

        }

        public void ViewAllPayments()
        {

        }

        public void ViewFinancialReport()
        {

        }
    }
}
