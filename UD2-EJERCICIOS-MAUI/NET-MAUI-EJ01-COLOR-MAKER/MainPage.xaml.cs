namespace NET_MAUI_EJ01_COLOR_MAKER
{
    public partial class MainPage : ContentPage
    {
        private Color color = Colors.Black;

        public MainPage()
        {
            InitializeComponent();
            UpdateColor();
        }

        private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            UpdateColor();
        }

        private void RandomColor_Clicked(object sender, EventArgs e)
        {
            SldRed.Value = Random.Shared.Next(256);
            SldGreen.Value = Random.Shared.Next(256);
            SldBlue.Value = Random.Shared.Next(256);

        }

        private void UpdateColor()
        {
            var red = (int)SldRed.Value;
            var green = (int)SldGreen.Value;
            var blue = (int)SldBlue.Value;

            color = Color.FromRgb(red, green, blue);
            BtnRC.BackgroundColor = color;
            ColorLayout.BackgroundColor = color;
            LblHexColor.Text = $"Hex Color: #{red:X2}{green:X2}{blue:X2}";
        }

    }
}
