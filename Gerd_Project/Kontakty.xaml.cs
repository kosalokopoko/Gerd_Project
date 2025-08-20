using Gerd_Project;
using System.Threading.Tasks;
using Gerd_Project.Models;
using Kontakt = Gerd_Project.Models.Kontakt;
using System.Collections.ObjectModel;
namespace Gerd_Project;



public partial class Kontakty : ContentPage
{
	public Kontakty()
	{
		InitializeComponent();
        
	}
    //nadpisana metoda która odswie¿a rzeczy za ka¿dym razem gdy zmieni sie scena w appshell
    protected override void OnAppearing()
    {

        base.OnAppearing();
        WczytajKontakty();
    }

    // Metoda, która daje mo¿liwoœæ u¿ytkownikowi edycje wybranego kontaktu
    private async void listaKontaktow_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (listaKontaktow.SelectedItem != null)
        {
            await Shell.Current.GoToAsync($"{nameof(EdytujKontakt)}?ID= {((Kontakt)listaKontaktow.SelectedItem).KontaktID}");
        }


    }
    //Metoda, która zaznacza kontakt w odpowiedni sposób
    private void listaKontaktow_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        listaKontaktow.SelectedItem = null;
    }

    private void PrzyciskDodaj_Clicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync(nameof(DodajKontakt));
    }

    private void Usun_Clicked(object sender, EventArgs e)
    {
        var menuItem = sender as MenuItem;
        var kontakt = menuItem.CommandParameter as Kontakt;
        RepozytoriumKontaktow.UsunKontakt(kontakt.KontaktID);
        WczytajKontakty();
    }
    private void WczytajKontakty()
    {
        //Tworzenie listy kontaktów z repozytorium
        var listaKontakty = new ObservableCollection<Kontakt>(RepozytoriumKontaktow.GetKontaky());

        //Oznaczenie utowrzonej listy jako Ÿród³a dla znacznika <ListView>
        listaKontaktow.ItemsSource = listaKontakty;
    }
}


