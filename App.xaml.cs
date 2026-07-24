namespace schoolEventPlanner
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            
            DatabaseHelper.Initialize();
           
            MainPage = new NavigationPage(new LoginPage());
        }

       
    }
}