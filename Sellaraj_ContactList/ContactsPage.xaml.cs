using Sellaraj_ContactList.Models;


namespace Sellaraj_ContactList.Views
{
	public partial class ContactsPage : ContentPage
	{
		public ContactsPage()
		{
            InitializeComponent();
		}

		private async void OnContactSelected(object sender, SelectionChangedEventArgs e)
		{
			var selectedContact = e.CurrentSelection.FirstOrDefault() as Sellaraj_ContactList.Models.Contact;
			if (selectedContact != null)
			{
				var detailsPage = new ContactDetailsPage();
				detailsPage.BindingContext = selectedContact;
				await Navigation.PushAsync(detailsPage);
			}
		}
	}
}
