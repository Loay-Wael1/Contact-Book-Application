using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contact_Book_Application
{
     class PhoneNumber
    {

        private string Phone;
        private string Type;

        public PhoneNumber(string phone, string type)
        {
            Phone = phone;
            Type = type;

        }

        public void setPhone(string phone)
        {
            Phone = phone;
        }

        public string getPhone()
        {
            return Phone;
        }

        public void setType(string type)
        {
            Type = type;
        }
        public string getType()
        {
            return Type;
        }



    }
}
