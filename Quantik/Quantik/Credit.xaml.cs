namespace Quantik;

public partial class Credit : MasquerLaBarreDeNavigation
{
	public Credit()
	{
		InitializeComponent();
	}

    private async void Menu(object sender, EventArgs e)
    {
		await Navigation.PopAsync();
    }
}