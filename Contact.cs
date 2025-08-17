using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contact_Book_Application
{
     class Contact
    {
        private List <PhoneNumber> phoneNumbers;
        private string Fname, Lname;
        private int Id;
        private int Gender;
        private string City;
        private string Note;
        private DateOnly addedDate;

        public Contact(string FirstName , string LastName , int id ,int gender ,string city , string note )
        {
            Fname = FirstName;
            Lname = LastName;
            Id = id;
            Gender = gender;
            City = city;
            Note = note;

            addedDate = DateOnly.FromDateTime( DateTime.Now );
            phoneNumbers = new List<PhoneNumber>();
        }


        
        public void setFullName(string FirstName, string LastName)
        {
            Fname = FirstName;
            Lname = LastName;
        }

        public string getFullName()
        {
            string FullName = Fname + " " + Lname;
            return FullName;
        }

        public void SetId(int id)
        { 
            Id = id;
        }
        public int getId()
        {
            return this.Id;
        }
        public void SetGender(int gender)
        {
            Gender = gender;
        }
        public int getGender()
        {
            return Gender;
        }

        public void SetCity (string city)
        {
            City = city;
        }

        public string getCity()
        {
             return City;
        }

        public void setNote (string note)
        {
            Note = note;
        }

        public string getNote()
        {
            return Note;
        }

        public void AddPhoneNumber(PhoneNumber number)
        {
            phoneNumbers.Add(number);
        }

        public void DeletePhoneNumber(string phone)
        {
            PhoneNumber found = null;

            foreach (var number in phoneNumbers)
            {
                if (number.getPhone() == phone)
                {
                    found = number;
                    break;
                }
            }

            if (found != null)
            {
                phoneNumbers.Remove(found);
            }
            else
            {
                Console.WriteLine("Can not Found The number");
            }
        }

        public void DisplayContactData()
        {
            Console.WriteLine($"Full name : {getFullName()}");
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"{(Gender == 1 ? "Male" : "Female")}");
            Console.WriteLine($"City: {City}");
            Console.WriteLine($"Note: {Note}");
            Console.WriteLine($"Added Date: {addedDate}");
            Console.WriteLine("Phone Numbers:");

            foreach (var phone in phoneNumbers)
            {
                Console.WriteLine($"  Type: {phone.getType()}  -  Phone: {phone.getPhone()}");
            }

            Console.WriteLine("----------------------------------------");
        }












    }
}
