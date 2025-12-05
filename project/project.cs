using System.Xml.Serialization;

namespace Flats
{
    class Flats
    {

        [XmlElement]
        public string f_id { set; get; }
        [XmlElement]
        public string c_id { set; get; }
        [XmlElement]
        public string e_id { set; get; }
        [XmlElement]
        public string flatdesc { set; get; }
        [XmlElement]
        public int price { set; get; }
        [XmlElement]
        public string flatlocation { set; get; }
        [XmlElement]
        public string flatstatus { get; set; }
        [XmlElement]
        public string c_review { set; get; }

        public Flats()
        {

        }
    }
    class Admin
    {
        [XmlElement]
        public string name { set; get; }
        [XmlElement]
        public string id { set; get; }
        Admin(string i, string n)
        {
            this.id = i;
            this.name = n;

        }

    }
    class Customers
    {
        [XmlElement]
        public string c_id { set; get; }
        [XmlElement]
        public string c_name { set; get; }
        [XmlElement]
        public string address { set; get; }
        [XmlElement]
        public string phoneno { set; get; }




        Customers(string customer_id, string customer_name, string Address, string phone_num)
        {
            this.c_id = customer_id;
            this.c_name = customer_name;
            this.address = Address;
            this.phoneno = phone_num;

        }

        public Customers()
        {
        }
    }
    class Employee
    {
        [XmlElement]
        public string e_id { set; get; }
        [XmlElement]
        public int no_ass { set; get; }
        [XmlElement]
        public int rate { set; get; }
        Employee(string Emp_id, int No_ass_flat, int Rate)
        {
            this.e_id = Emp_id;
            this.no_ass = No_ass_flat;
            this.rate = Rate;
        }

    }
}
