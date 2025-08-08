
using Sellaraj_ContactList.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace Sellaraj_ContactList.ViewModels
{
    public class ContactsViewModel
    {
        public ObservableCollection<Grouping<string, Sellaraj_ContactList.Models.Contact>> GroupedContacts { get; set; }

        public ContactsViewModel()
        {
            var contacts = new List<Sellaraj_ContactList.Models.Contact>
            {
                new Sellaraj_ContactList.Models.Contact { Name = "Alex Smith", Photo = "pic1.png", Email = "Alex Smith", Phone = "123-456-7890", Description = "Cool guy" },
                new Sellaraj_ContactList.Models.Contact { Name = "Adam Lane", Photo = "pic1.png", Email = "Adam Lane", Phone = "999-999-9999", Description = "Fun guy to be around" },
                new Sellaraj_ContactList.Models.Contact { Name = "Jacob Brock", Photo = "pic3.png", Email = "Jacob Brock", Phone = "111-111-1111", Description = "Twin 1" },
                new Sellaraj_ContactList.Models.Contact { Name = "Peter Brock", Photo = "pic3.png", Email = "Peter Brock", Phone = "222-222-2222", Description = "Twin 2" },
                new Sellaraj_ContactList.Models.Contact { Name = "Tim Jacksons", Photo = "pic1.png", Email = "Tim Jacksons", Phone = "333-333-3333", Description = "Nature enthusiats" },
                new Sellaraj_ContactList.Models.Contact { Name = "Michael King", Photo = "pic3.png", Email = "Michael King", Phone = "444-444-4444", Description = "Bookworm" },
                new Sellaraj_ContactList.Models.Contact { Name = "Stephen Holland", Photo = "pic1.png", Email = "Stephen Holland", Phone = "555-555-5555", Description = "Class Clown" },
                new Sellaraj_ContactList.Models.Contact { Name = "Tom Havey", Photo = "pic1.png", Email = "Tom Havey", Phone = "666-666-6666", Description = "Therapist" },
                new Sellaraj_ContactList.Models.Contact { Name = "Steve Papanikolou", Photo = "pic3.png", Email = "Steve Papanikolou", Phone = "777-777-7777", Description = "Teacher's Pet" },
                new Sellaraj_ContactList.Models.Contact { Name = "Jessica Skyes", Photo = "pic2.png", Email = "Jessica Skyes", Phone = "888-888-8888", Description = "Close Friend" },
                new Sellaraj_ContactList.Models.Contact { Name = "Nathan Upton", Photo = "pic3.png", Email = "Nathan Upton", Phone = "987-654-3210", Description = "Ex-military" },
                new Sellaraj_ContactList.Models.Contact { Name = "Kate Neeson", Photo = "pic4.png", Email = "Kate Neeson", Phone = "124-356-7980", Description = "A woman of punctuality" },
                new Sellaraj_ContactList.Models.Contact { Name = "Liam Richards", Photo = "pic1.png", Email = "Liam Richards", Phone = "897-645-2311", Description = "A genius" },
                new Sellaraj_ContactList.Models.Contact { Name = "Reed Banner", Photo = "pic3.png", Email = "Reed Banner", Phone = "576-892-3152", Description = "Friend from therapy" },
                new Sellaraj_ContactList.Models.Contact { Name = "Bruce Allen", Photo = "pic1.png", Email = "Bruce Allen", Phone = "557-391-7789", Description = "Track Star" }
            };




            var groupedContacts = from contact in contacts
                              group contact by contact.Name[0].ToString()
                              into contactGroup
                              select new Grouping<string, Sellaraj_ContactList.Models.Contact>(contactGroup.Key, contactGroup);
            GroupedContacts = new ObservableCollection<Grouping<string, Sellaraj_ContactList.Models.Contact>>(groupedContacts);
        }
    }

    public class Grouping<K, I> : ObservableCollection<I>
    {
        public K Key { get; private set; }

        public Grouping(K key, IEnumerable<I> items)
        {
            Key = key;
            foreach (var item in items)
            {
                this.Items.Add(item);
            }
        }
    }
}
