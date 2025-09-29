namespace inf04_paletargb
{
    public partial class MainPage : ContentPage
    {
        int R = 0;
        int G = 0;
        int B = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        private void OnSliderChanged(object sender, ValueChangedEventArgs e)
        {
            R = (int)RedSlider.Value;
            ColorBox.BackgroundColor = Color.FromRgb(R, G, B);
        }
        private void OnSliderChanged1(object sender, ValueChangedEventArgs e)
        {
            G = (int)GreenSlider.Value;
            ColorBox.BackgroundColor = Color.FromRgb(R, G, B);
        }
        private void OnSliderChanged2(object sender, ValueChangedEventArgs e)
        {
            B = (int)BlueSlider.Value;
            ColorBox.BackgroundColor = Color.FromRgb(R, G, B);
        }
        private void Pobierz_Clicked(object sender, EventArgs e)
        {
            Zwrocona.Text = R.ToString() + ", " + G.ToString() + ", " + B.ToString();
        }

    }
}
