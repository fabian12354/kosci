namespace kosci
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            
            
                Random random = new Random();
                int wynik = random.Next(5, 37);
                wynik1.Text = $"wynik tego losowania: {wynik}";
               
            
        }
        private void OnCounterClicked1(object? sender, EventArgs e)
        {

            int wynik = 0;
            wynik1.Text = $"wynik tego losowania: {wynik}";

        }
    }
}
