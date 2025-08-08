namespace Sellaraj_ContactList.Views
{

	public partial class ContactDetailsPage : ContentPage
	{
		public ContactDetailsPage()
		{
			InitializeComponent();
		}

		private async void BackBtnClicked(object sender, EventArgs e)
		{
			await Navigation.PopAsync();
		}

    }
}