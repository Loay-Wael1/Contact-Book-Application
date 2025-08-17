using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contact_Book_Application
{
     class ContactBook
    {

        private List<Contact> contacts;
        public ContactBook()
        {
            contacts = new List<Contact>();
        }

        public void AddContact(Contact contact)
        {
            contacts.Add(contact);
        }
        public void DeleteContact(int id)
        {
            Contact found = null;
            foreach (Contact con in contacts) {

                if (con.getId() == id) {
                    found = con;
                    break;
                }
            }

            if (found != null)
            {
                contacts.Remove(found);
            }
            else {
                Console.WriteLine( "Con not Find The Contact");
            }

        }

        public Contact SearchContact(int id)
        {
            Contact found = null;

            foreach (Contact con in contacts)
            {
                if (con.getId() == id)
                {
                    found = con;
                    break; 
                }
            }

            return found; 
        }


        public void DisplayAllContacts()
        {
            foreach (Contact contact in contacts)
            {
                contact.DisplayContactData();     
            }
        }

    }
}
