using System;
using Xamarin.Forms;

namespace KreditCalc
{
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage()
        {
            InitializeComponent();
        }

        private async void OnSignInClicked(object sender, EventArgs e)
        {
            string lastName = EntryLastName.Text;
            string firstName = EntryFirstName.Text;
            string password = EntryPassword.Text;

            if (string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(password))
            {
                LabelError.Text = "Заполните все поля";
                LabelError.IsVisible = true;
                return;
            }

            if (password.Length < 8)
            {
                LabelError.Text = "Пароль должен содержать минимум 8 символов";
                LabelError.IsVisible = true;
                return;
            }
            foreach (char c in lastName)
            {
                if (!char.IsLetter(c))
                {
                    LabelError.Text = "Фамилия должна содержать только буквы";
                    LabelError.IsVisible = true;
                    return;
                }
            }

            foreach (char c in firstName)
            {
                if (!char.IsLetter(c))
                {
                    LabelError.Text = "Имя должно содержать только буквы";
                    LabelError.IsVisible = true;
                    return;
                }
            }
            LabelError.IsVisible = false;

            MainPage mainPage = new MainPage(lastName);
            await Navigation.PushAsync(mainPage);
        }
        private async void OnIForgotTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Восстановление", "Обратитесь к администратору.", "OK");
        }
    }
}