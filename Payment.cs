using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Governmental_Documents_System
{
    internal class Payment
    {
        private string _PaymentId;
        private string _RrequestNumber;
        private double _Amount;
        public string PaymentId {  get { return _PaymentId; } set { _PaymentId = value; } }
        public string RequestNumber { get { return _RrequestNumber; } set { _RrequestNumber = value; } }
        public double Amount { get { return _Amount; } set { _Amount = value; } }
        public Payment(string paymentId, string requestNumber, double amount)
        {
            PaymentId = paymentId;
            RequestNumber = requestNumber;
            Amount = amount;
           
        }
        public Payment() { }
    }
}
