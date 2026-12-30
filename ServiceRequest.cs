dusing System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Governmental_Documents_System
{
    internal class ServiceRequest
    {
        private string _RequestNumber;
        private string _ApplicationId;
        private string _Status;
        private string _Destination;
        private double _TotalAmount;
        private string _CitizenName;
        public string RequestNumber {  get { return _RequestNumber; } set { _RequestNumber = value; } }
        public string ApplicationId { get { return _ApplicationId; } set { _ApplicationId = value; } }
        public string Status { get { return _Status; } set { _Status = value; } }
        public string Destination { get { return _Destination; } set { _Destination = value; } }
        public double TotalAmount { get { return _TotalAmount; } set {_TotalAmount = value; } }
        public string CitizenName { get { return _CitizenName; } set {_CitizenName = value; } }
        public ServiceRequest(string requestNumber, string applicationId, string status, string destination, double totalAmount, string citizenName)
        {
            RequestNumber = requestNumber;
            ApplicationId = applicationId;
            Status = status;
            Destination = destination;
            TotalAmount = totalAmount;
            CitizenName = citizenName;
           
        }
        public ServiceRequest() { }

        public static List<ServiceRequest> Load()
        {
            return null;
        }

        public static void Store(List<ServiceRequest> requests)
        {

        }

        public static void Show(List<ServiceRequest> requests)
        {
            foreach (ServiceRequest item in requests)
            {
                Console.WriteLine(item);
            }
        }

        public static double GetDeliveryFee(string destination)
        {
            return 0;
        }

        public override string ToString()
        {
            return $"RequestNumber: {RequestNumber}, ApplicationId: {ApplicationId}, Status: {Status}, Destination: {Destination}, TotalAmount: {TotalAmount}, CitizenName: {CitizenName}";
        }
    }
}
