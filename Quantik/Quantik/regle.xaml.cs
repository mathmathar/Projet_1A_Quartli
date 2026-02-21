namespace Quantik;

public partial class Regle : MasquerLaBarreDeNavigation
{
	public Regle()
	{
		InitializeComponent();
	}

	private async void Menu(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}
    private async void ScrollContenu(object sender, EventArgs e)
    {
        await ScrollView.ScrollToAsync(ContenuSection, ScrollToPosition.Start, true);
    }

    
    private async void ScrollDeroulement(object sender, EventArgs e)
    {
        await ScrollView.ScrollToAsync(DeroulementSection, ScrollToPosition.Start, true);
    }

    private async void ScrollFinDePartie(object sender, EventArgs e)
    {
        await ScrollView.ScrollToAsync(FinDePartieSection, ScrollToPosition.Start, true);
    }

    private async void ScrollExemple(object sender, EventArgs e)
    {
        await ScrollView.ScrollToAsync(ExempleSection, ScrollToPosition.Start, true);
    }
}