using System;

namespace Contact_Book_Application
{
     class Program
    {
        static void Main(string[] args)
        {
            ContactBook contactBook = new ContactBook();
            int choice;

            do
            {
                Console.WriteLine("\n\t\t ---------- [ Contact Book Application ] ----------");
                Console.WriteLine("1 - Add a new contact");
                Console.WriteLine("2 - Delete a contact");
                Console.WriteLine("3 - Search for a contact");
                Console.WriteLine("4 - Display all contacts");
                Console.WriteLine("5 - Exit the program");
                Console.Write("Enter your choice: ");

                bool validInput = int.TryParse(Console.ReadLine(), out choice);

                if (!validInput)
                {
                    Console.WriteLine(" Invalid input, please enter a number from 1 to 5.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddContactFlow(contactBook);
                        break;

                    case 2:
                        Console.Write("Enter Contact ID to delete: ");
                        int deleteId = int.Parse(Console.ReadLine());
                        contactBook.DeleteContact(deleteId);
                        break;

                    case 3:
                        Console.Write("Enter Contact ID to search: ");
                        int searchId = int.Parse(Console.ReadLine());
                        Contact found = contactBook.SearchContact(searchId);
                        if (found != null)
                        {
                            Console.WriteLine("  Contact found:\n");
                            found.DisplayContactData();
                        }
                        else
                        {
                            Console.WriteLine("  Contact not found.\n");
                        }
                        break;

                    case 4:
                        contactBook.DisplayAllContacts();
                        break;

                    case 5:
                        Console.WriteLine("Exiting the program. Goodbye!");
                        break;

                    default:
                        Console.WriteLine("  Invalid choice. Please try again.\n");
                        break;
                }

            } while (choice != 5);
        }

        static void AddContactFlow(ContactBook contactBook)
        {
            Console.Write("First Name: ");
            string firstName = Console.ReadLine();
            Console.Write("Last Name: ");
            string lastName = Console.ReadLine();
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Gender (1 for Male, 2 for Female): ");
            int gender = int.Parse(Console.ReadLine());
            Console.Write("City: ");
            string city = Console.ReadLine();
            Console.Write("Note: ");
            string note = Console.ReadLine();

            Contact NewContact = new Contact(firstName, lastName, id, gender, city, note);

            Console.Write("How many phone numbers do you want to add? ");
            int count = int.Parse(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Phone #{i + 1}: ");
                string phone = Console.ReadLine();
                Console.Write("Phone Type (home, work, mobile): ");
                string type = Console.ReadLine();

                NewContact.AddPhoneNumber(new PhoneNumber(phone, type));
            }

            contactBook.AddContact(NewContact);
        }
    }
}
