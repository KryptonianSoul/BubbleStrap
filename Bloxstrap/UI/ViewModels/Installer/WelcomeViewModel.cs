namespace Bloxstrap.UI.ViewModels.Installer
{
    public class WelcomeViewModel : NotifyPropertyChangedViewModel
    {
        // formatting is done here instead of in xaml, it's just a bit easier
        public string MainText => String.Format(
            Strings.Installer_Welcome_MainText,
            "[Fishstrap](https://github.com/fishstrap/fishstrap)",
            "[Bloxstrap](https://github.com/bloxstraplabs/bloxstrap)"
        );

        public bool CanContinue { get; set; } = false;
    }
}
