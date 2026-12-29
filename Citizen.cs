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


    }
}
