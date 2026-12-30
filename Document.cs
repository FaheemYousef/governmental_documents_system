using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Governmental_Documents_System
{
    internal class Document
    {
        private string _Id;
        private string _Name;
        private string _Category;
        private double _Fee;
        public string Id {  get { return _Id; } set { _Id = value; } }
        public string Name { get { return _Name; } set { _Name = value; } }
        public string Category { get { return _Category; } set { _Category = value; } }
        public double Fee { get { return _Fee; } set { _Fee = value; } }
        public Document(string id,string name,string category,double fee)
        {
            Id=id;
            Name=name;
            Category=category;
            Fee=fee;
        }
        public Document() { }

        public static List<Document> Load()
        {
            return null;
        }

        public static void Store(List<Document> documents)
        {

        }

        public static void Show(List<Document> documents)
        {
            foreach (Document item in documents)
            {
                Console.WriteLine(item);
            }
        }

        public override string ToString()
        {
            return $"DocumentId: {Id}, DocumentName: {Name}, Category: {Category}, Fee: {Fee}";
        }
    }
}
