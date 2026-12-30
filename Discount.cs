using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Governmental_Documents_System
{
    internal class Discount
    {
        private string _RequestNumber;
        private double _DiscountAmount;
        public string RequestNumber {  get { return _RequestNumber; } set { _RequestNumber = value; } }
        public double DiscountAmount { get { return _DiscountAmount; } set { _DiscountAmount = value; } }
        public Discount(string requestNumber, double discountAmount)
        {
            RequestNumber=requestNumber;
            DiscountAmount=discountAmount;
        }
        public Discount() { }

        public static List<Discount> Load()
        {
            return null;
        }

        public static void Store(List<Discount> discounts)
        {

        }
    }
}
