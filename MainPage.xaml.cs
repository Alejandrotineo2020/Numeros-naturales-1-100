namespace numero8
{
    public partial class MainPage : ContentPage
    {
       public List<int> MisNumeros { get; set; }

        public MainPage()
        {
            InitializeComponent();
            GenerarNumeros();


        }
        private void GenerarNumeros()
        {
            List<int> listaNumeros = new List<int>();

            for (int i = 1; i <= 100; i++)
            {
                listaNumeros.Add(i);
            }

            MisNumeros = listaNumeros;


            NumerosListView.ItemsSource = listaNumeros;
        }








    }
}
