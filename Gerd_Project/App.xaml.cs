namespace Gerd_Project
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var StronaGlowna = new NavigationPage(MainPage);
            return new Window(new AppShell());

        }
    }
}