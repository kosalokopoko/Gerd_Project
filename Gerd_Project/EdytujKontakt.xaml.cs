using Gerd_Project.Controls;
using Gerd_Project.Models;
using Kontakt = Gerd_Project.Models.Kontakt; // Oznaczenie ¿e klasa Kontakt to ta sama klasa co Kontakt.cs
namespace Gerd_Project;

[QueryProperty(nameof(KontaktID),"ID")]
public partial class EdytujKontakt : ContentPage
{
    private Kontakt kontakt;
	public EdytujKontakt()
	{
		InitializeComponent();
        
    }

    private void PrzyciskCofnij_Clicked(object sender, EventArgs e)
    {

        Shell.Current.GoToAsync("..");

    }
    public string KontaktID
    {
        set //przypisawyanie wartoœci odpowiednim wlaœciwoœciom klasy Kontakt.cs
        {
            kontakt = RepozytoriumKontaktow.GetKontaktPrzezID(int.Parse(value));
            if (kontakt != null)
            {
                KontrolaKontaktu.Nazwa = kontakt.nazwa;
                KontrolaKontaktu.Numer = kontakt.numer;
                KontrolaKontaktu.Adres = kontakt.adres;
                KontrolaKontaktu.Pseudonim = kontakt.pseudonim;
            }
            
        }
    }
    // Metoda która zapisuje zmiany w edycji kontaktu
    private void PrzyciskAktualizuj_Clicked(object sender, EventArgs e)
    {

        


        kontakt.nazwa = KontrolaKontaktu.Nazwa;
        kontakt.numer = KontrolaKontaktu.Numer;
        kontakt.adres = KontrolaKontaktu.Adres;
        kontakt.pseudonim = KontrolaKontaktu.Pseudonim;
        RepozytoriumKontaktow.AktualizujKontakt(kontakt.KontaktID, kontakt);
    }

    private void KontrolaKontaktu_OnError(object sender, string e)
    {
        DisplayAlert("Nast¹pi³ bl¹d", e, "OK");
    }
}