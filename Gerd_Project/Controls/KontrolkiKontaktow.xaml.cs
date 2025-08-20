namespace Gerd_Project.Controls;

    

public partial class KontrolkiKontaktow : ContentView
{
    public event EventHandler<string> OnError;
    public event EventHandler<EventArgs> OnZapisz;
    public event EventHandler<EventArgs> OnCofnij;
    public KontrolkiKontaktow()
	{
		InitializeComponent();
	}
    public string Nazwa
    {
        get
        {
            return wpiszNazwe.Text;
        }
        set
        {
            wpiszNazwe.Text = value;
        }
    }
    public string Numer
    {
        get
        {
            return wpiszNumer.Text;
        }
        set
        {
            wpiszNumer.Text = value;
        }
    }
    public string Adres
    {
        get
        {
            return wpiszAdres.Text;
        }
        set
        {
            wpiszAdres.Text = value;
        }
    }
    public string Pseudonim
    {
        get
        {
            return wpiszPseudo.Text;
        }
        set
        {
            wpiszPseudo.Text = value;
        }
    }

    private void PrzyciskZapisz_Clicked(object sender, EventArgs e)
    {
        if (SprawdzanieNazwy.IsNotValid)
        {
            OnError?.Invoke(sender, "Imie jest wymagane");
            return;
        }
        if (SprawdzanieNumeru.IsNotValid)
        {
            foreach (var blad in SprawdzanieNumeru.Errors)
            {
                OnError?.Invoke(sender, blad.ToString());
            }
            return;
        }
        OnZapisz?.Invoke(sender, e);
    }

    private void PrzyciskCofnij_Clicked(object sender, EventArgs e)
    {
        OnCofnij?.Invoke(sender, e);
    }
}