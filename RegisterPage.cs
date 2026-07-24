using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace schoolEventPlanner
{
    public class RegisterPage: ContentPage
    {
        // UI elements for the registration page
        Entry nameEntry, emailEntry, passwordEntry, surnameEntry,phoneNumberEntry,confirmPasswordEntry;
        Label outputLabel, welcomeLabel;
        Image logoImage;

        public RegisterPage()
        {
            logoImage = new Image
            {
                
                Source = "salonlogo.jpg", 
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Start,
                HeightRequest = 100
            };

            //title of the page
            Title = "Register";

            // Welcome label
            welcomeLabel = new Label { Text = "First time here, Welcome! ", TextColor= Color.FromArgb("#000000"), FontAttributes = FontAttributes.Bold, FontSize = 16, HorizontalTextAlignment = TextAlignment.Center };


            // Initialize UI elements
            nameEntry = new Entry { Placeholder = "Name", TextColor = Color.FromArgb("#000000") };
            surnameEntry = new Entry { Placeholder = "Surname", TextColor = Color.FromArgb("#000000") };
            phoneNumberEntry = new Entry { Placeholder = "Phone Number", TextColor = Color.FromArgb("#000000") };
            emailEntry = new Entry { Placeholder = "Email" , TextColor = Color.FromArgb("#000000") };
            passwordEntry = new Entry { Placeholder = "Password", IsPassword = true, TextColor = Color.FromArgb("#000000") };
            confirmPasswordEntry = new Entry { Placeholder = "Re-enter Password", IsPassword = true, TextColor = Color.FromArgb("#000000") };
            outputLabel = new Label { TextColor = Color.FromArgb("#000000") , FontAttributes = FontAttributes.Bold};

            var registerButton = new Button { Text = "Register" };
            registerButton.Clicked += RegisterButton_Clicked;

            Content = new StackLayout
            {
                Padding = 20,
                Spacing = 10,
                BackgroundColor = Color.FromArgb("#f0f0f0"),
                Children = { logoImage, welcomeLabel, nameEntry,surnameEntry,phoneNumberEntry, emailEntry, passwordEntry,confirmPasswordEntry, registerButton, outputLabel }
            };
        }

        private async void RegisterButton_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameEntry.Text) || string.IsNullOrWhiteSpace(surnameEntry.Text)||string.IsNullOrWhiteSpace(phoneNumberEntry.Text) || string.IsNullOrWhiteSpace(emailEntry.Text) || string.IsNullOrWhiteSpace(passwordEntry.Text) || string.IsNullOrWhiteSpace(confirmPasswordEntry.Text))
            {
                await DisplayAlert("Missing Information", "Please fill in all fields.", "OK");
                return;
            }

            if (passwordEntry.Text != confirmPasswordEntry.Text)
            {
                await DisplayAlert("Password Mismatch", "Passwords do not match. Please try again.", "OK");
                return;
            }

            var user = new User
            {
                Name = nameEntry.Text,
                Surname = surnameEntry.Text,
                PhoneNumber = phoneNumberEntry.Text,
                Email = emailEntry.Text,
                Password = passwordEntry.Text
            };

            DatabaseHelper.AddUser(user);
            await DisplayAlert("Success", "Registration successful. You will now be redirected to Login.", "OK");

            // Navigate back to the login page
            await Navigation.PopAsync();
            
        }
    }
}
