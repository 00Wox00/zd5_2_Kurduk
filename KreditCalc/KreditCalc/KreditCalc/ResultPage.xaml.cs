using System;
using Xamarin.Forms;

namespace KreditCalc
{
    public partial class ResultPage : ContentPage
    {
        public ResultPage(string vid, string opisanie, double maxSlider)
        {
            InitializeComponent();
            LabelVid.Text = "Вид платежа: " + vid;
            LabelOpis.Text = opisanie;
            LabelSlider.Text = "Макс. значение слайдера: " + maxSlider + "%";
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}