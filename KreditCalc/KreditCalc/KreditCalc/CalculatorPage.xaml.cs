using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace KreditCalc
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CalculatorPage : ContentPage
    {
        public CalculatorPage()
        {
            InitializeComponent();
            sliderStavka.ValueChanged -= OnStavkaChanged;
            sliderStavka.Maximum = 30;
            sliderStavka.Minimum = 1;
            sliderStavka.Value = 5;
            sliderStavka.ValueChanged += OnStavkaChanged;
            pickerVid.SelectedIndex = 0;
        }

        private void OnStavkaChanged(object sender, ValueChangedEventArgs e)
        {
            double stavka = Math.Round(e.NewValue, 1);
            labelStavka.Text = "Процентная ставка: " + stavka + "%";
        }

        private void OnVidChanged(object sender, EventArgs e)
        {
            frameResult.IsVisible = false;
            labelError.IsVisible = false;
        }

        private void OnRaschitat(object sender, EventArgs e)
        {
            frameResult.IsVisible = false;
            labelError.IsVisible = false;

            string summaTekst = entrySumma.Text;
            if (string.IsNullOrWhiteSpace(summaTekst))
            {
                ShowError("Введите сумму кредита.");
                return;
            }
            summaTekst = summaTekst.Replace(",", ".");

            double summa;
            if (!double.TryParse(summaTekst,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out summa) || summa <= 0)
            {
                ShowError("Сумма должна быть положительным числом.");
                return;
            }

            if (summa > 100000000)
            {
                ShowError("Сумма не может превышать 100 000 000.");
                return;
            }

            string srokTekst = entrySrok.Text;
            if (string.IsNullOrWhiteSpace(srokTekst))
            {
                ShowError("Введите срок кредита.");
                return;
            }
            srokTekst = srokTekst.Replace(",", ".");

            int srok;
            if (!int.TryParse(srokTekst,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out srok) || srok <= 0)
            {
                ShowError("Срок должен быть целым положительным числом.");
                return;
            }

            if (srok > 360)
            {
                ShowError("Срок не может превышать 360 месяцев.");
                return;
            }

            if (pickerVid.SelectedIndex == -1)
            {
                ShowError("Выберите вид платежа.");
                return;
            }

            double stavkaGod = Math.Round(sliderStavka.Value, 1);
            double stavkaMes = stavkaGod / 100.0 / 12.0;
            string vid = pickerVid.Items[pickerVid.SelectedIndex];

            if (vid == "Аннуитетный")
            {
                double ezhemes;
                if (stavkaMes == 0)
                {
                    ezhemes = summa / srok;
                }
                else
                {
                    double koef = stavkaMes * Math.Pow(1 + stavkaMes, srok)
                                  / (Math.Pow(1 + stavkaMes, srok) - 1);
                    ezhemes = summa * koef;
                }

                double obshaya = ezhemes * srok;
                double pereplata = obshaya - summa;

                labelEzhemes.Text = "Ежемесячный платёж: " + Math.Round(ezhemes, 2) + " руб.";
                labelEzhemes.IsVisible = true;
                labelObshaya.Text = "Общая сумма: " + Math.Round(obshaya, 2) + " руб.";
                labelPereplata.Text = "Переплата: " + Math.Round(pereplata, 2) + " руб.";
            }
            else if (vid == "Дифференцированный")
            {
                double osnovnoy = summa / srok;
                double obshaya = 0;
                double ostatok = summa;

                for (int i = 0; i < srok; i++)
                {
                    double protsenty = ostatok * stavkaMes;
                    obshaya += osnovnoy + protsenty;
                    ostatok -= osnovnoy;
                }

                double pereplata = obshaya - summa;

                labelEzhemes.IsVisible = false;
                labelObshaya.Text = "Общая сумма: " + Math.Round(obshaya, 2) + " руб.";
                labelPereplata.Text = "Переплата: " + Math.Round(pereplata, 2) + " руб.";
            }
            else if (vid == "Буллетный")
            {
                double ezhmesProtsenty = summa * stavkaMes;
                double obshaya = ezhmesProtsenty * srok + summa;
                double pereplata = obshaya - summa;

                labelEzhemes.Text = "Ежемес. (проценты): " + Math.Round(ezhmesProtsenty, 2) + " руб.\n"
                                  + "Последний платёж: " + Math.Round(ezhmesProtsenty + summa, 2) + " руб.";
                labelEzhemes.IsVisible = true;
                labelObshaya.Text = "Общая сумма: " + Math.Round(obshaya, 2) + " руб.";
                labelPereplata.Text = "Переплата: " + Math.Round(pereplata, 2) + " руб.";
            }

            frameResult.IsVisible = true;
        }

        private void ShowError(string tekst)
        {
            labelError.Text = tekst;
            labelError.IsVisible = true;
        }
        private async void OnStaticClicked(object sender, EventArgs e)
        {
            if (pickerVid.SelectedIndex == -1)
            {
                ShowError("Выберите вид платежа.");
                return;
            }

            string vid = pickerVid.Items[pickerVid.SelectedIndex];
            double maxSlider = sliderStavka.Maximum;

            string opisanie = "";
            if (vid == "Аннуитетный")
            {
                opisanie = "Равные ежемесячные платежи на весь срок кредита.";
            }
            else if (vid == "Дифференцированный")
            {
                opisanie = "Уменьшающиеся платежи: основной долг равными частями + проценты на остаток.";
            }
            else if (vid == "Буллетный")
            {
                opisanie = "Ежемесячно только проценты, основной долг — в конце срока.";
            }

            ResultPage resultPage = new ResultPage(vid, opisanie, maxSlider);
            await Navigation.PushAsync(resultPage);
        }
    }
}