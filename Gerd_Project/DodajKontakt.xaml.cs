using Gerd_Project.Models;

namespace Gerd_Project;

public partial class DodajKontakt : ContentPage
{
	public DodajKontakt()
	{
		InitializeComponent();
	}

    private void PrzyciskCofnij_Clicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("..");
    }

    private void KontrolaKontaktu_OnZapisz(object sender, EventArgs e)
    {
        RepozytoriumKontaktow.DodajKontakt(new Models.Kontakt
        {
            nazwa = KontrolaKontaktu.Nazwa,
            numer = KontrolaKontaktu.Numer,
            adres = KontrolaKontaktu.Adres,
            pseudonim = KontrolaKontaktu.Pseudonim
        });
    }

    private void KontrolaKontaktu_OnCofnij(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("..");
    }

    private void KontrolaKontaktu_OnError(object sender, string e)
    {
        DisplayAlert("Nast¹pi³ b³¹d", e, "OK");
    }
}