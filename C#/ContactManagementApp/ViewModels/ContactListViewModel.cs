using ContactManagementApp.WebUI.Models;

namespace ContactManagementApp.WebUI.ViewModels
{

    public class ContactListViewModel
    {
        public List<Contact> Contacts { get; set; } = new();
        public string? SearchTerm { get; set; }
        public string? TypeFilter { get; set; }
    }
}