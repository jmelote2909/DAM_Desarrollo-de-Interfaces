namespace UD2_EJ5_INOTIFYPROPERTYCHANGED
{
    public partial class MainPage : ContentPage
    {

        private MatchNames matchname1;
        public MainPage()
        {
            InitializeComponent();

            //CREAR UN OBJETO DE LA CLASE MATCHNAMES
            matchname1 = new MatchNames { Name= "Alberto", LastName= "Lamarca" };
            BindingContext = matchname1;

        }
      
    }
}
