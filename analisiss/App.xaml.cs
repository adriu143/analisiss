using analisiss.Views;

namespace analisiss
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new firstPage());
        }

        
    }
}