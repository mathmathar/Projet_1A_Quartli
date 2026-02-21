
using Quantik.Resources.Styles;

namespace Quantik;

public partial class Parametre : MasquerLaBarreDeNavigation
{
	public Parametre()
	{
		InitializeComponent();
	}

	private async void Menu(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

    private async void ScrollTheme(object sender, EventArgs e)
    {
        await ScrollView.ScrollToAsync(ThemeSection, ScrollToPosition.Start, true);
    }

    void picker_SelectedIndexChanged(object source, EventArgs args)
    {
        string? chosenThemeString = picker.SelectedItem as string;

        ResourceDictionary themeChoisi = chosenThemeString switch
        {
            "Sombre" => new CouleursSombre(),
            "Clair" => new Couleurs(),
            _ => new Couleurs()
        };

        var dictionnaire = Application.Current!.Resources.MergedDictionaries;

        foreach (var dict in dictionnaire.ToList())
        {
            if (dict is Couleurs || dict is CouleursSombre)
            {
                dictionnaire.Remove(dict);
            }
        }
        dictionnaire.Add(themeChoisi);
    }
}