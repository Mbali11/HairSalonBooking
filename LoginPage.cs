using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace schoolEventPlanner
{
    public class LoginPage: ContentPage
    {
        //declarations
        Entry emailEntry, passwordEntry;
        Label outputLabel, registerHintLabel;
        Image logoImage;

        public LoginPage()
        {
            logoImage = new Image
            {
                Source = "salonlogo.jpg", // Ensure you have a logo.png in your resources
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Start,
                HeightRequest = 100
            };

            //title of page
            Title = "Login";

            //Entries
            emailEntry = new Entry { Placeholder = "Email", TextColor = Color.FromArgb("#000000") };
            passwordEntry = new Entry { Placeholder = "Password", IsPassword = true, TextColor = Color.FromArgb("#000000" )};
            outputLabel = new Label { TextColor = Color.FromArgb("#000000")};
            registerHintLabel = new Label
            {
                Text = "Don't have an account? Register now!",
                TextColor = Color.FromArgb("#000000"),
                HorizontalTextAlignment = TextAlignment.Center,
                FontSize = 13
            };
            var loginButton = new Button { Text = "Login" }; 
            loginButton.Clicked += LoginButton_Clicked;//eventhandler for login button

            var registerButton = new Button { Text = "Register" };
            registerButton.Clicked += (s, e) => Navigation.PushAsync(new RegisterPage());//Navigate to registration page
            var forgotPasswordButton = new Button { Text = "Forgot Password?" };
            forgotPasswordButton.Clicked += (s, e) => Navigation.PushAsync(new ForgotPasswordPage());//Naavigate to ForgotPassword page

            Content = new StackLayout
            {
                //page layout
                Padding = 20,
                Spacing = 10,
                BackgroundColor =Color.FromArgb("#f0f0f0"),
                Children = { logoImage ,registerHintLabel, emailEntry, passwordEntry, loginButton, registerButton, forgotPasswordButton, outputLabel,}
            };
        }

        private async void LoginButton_Clicked(object sender, EventArgs e)
        {

            var user = DatabaseHelper.GetUser(emailEntry.Text, passwordEntry.Text);

            //validation
            if (user != null)
            {
                await Navigation.PushAsync(new HomePage(user));//navigate to home page
            }
            else
            {
                await DisplayAlert("Login failed", "Please check your email and password are valid", "OK");
                return;
            }
        }
    }
}
