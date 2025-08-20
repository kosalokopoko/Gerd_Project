namespace Gerd_Project
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Kontakty), typeof(Kontakty));
            Routing.RegisterRoute(nameof(DodajKontakt), typeof(DodajKontakt));
            Routing.RegisterRoute(nameof(EdytujKontakt), typeof(EdytujKontakt));
            Routing.RegisterRoute(nameof(O_aplikacji), typeof(O_aplikacji));
        }
    }
}
