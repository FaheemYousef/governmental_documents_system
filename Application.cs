using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Governmental_Documents_System
{
    internal class Application
    {
        private string _Id;
        private string _CitizenName;
        private List<string> _Docs;
        private double _Subtotal;
        public string Id {  get { return _Id; }set { _Id = value; } }
        public string CitizenName { get { return _CitizenName; }set { _CitizenName = value; } }
        public List<string> Docs { set { _Docs = value; } get { return _Docs; } }
        public double Subtotal { get { return _Subtotal; }set { _Subtotal = value; } }
        public Application(string id, string citizenName,List<string> docs ,double subtotal)
        {
            Id = id;
            CitizenName = citizenName;
            Docs= docs;
            Subtotal = subtotal;
        }
        public Application() { }
        
        public static List<Application> Load()
        {
            return null;
        }

        public static void Store(List<Application> applications)
        {

        }

        public static void Show(List<Application> applications)
        {
            foreach (Application item in applications)
            {
                Console.WriteLine(item);
            }
        }

        public override string ToString()
        {
            string Documents = string.Join(",", Docs)??"";
            return $"ApplicationId: {Id}, CitizenName: {CitizenName}, Docs: [{Documents}], Subtotal:{Subtotal}";
        }
      
    }
}
