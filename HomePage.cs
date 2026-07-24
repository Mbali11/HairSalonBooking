using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace schoolEventPlanner
{
    public class HomePage : ContentPage
    {
        private User _currentUser;
        private Entry hairstyleEntry;
        private DatePicker datePicker;
        private TimePicker timePicker;
        private Label confirmationLabel;
        private Button logoutButton;
        private Image logoImage;

        public HomePage(User user)
        {
            logoImage = new Image
            {

                Source = "salonlogo.jpg",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Start,
                HeightRequest = 100
            };

            _currentUser = user;
            Title = "Book an appointment";
            hairstyleEntry = new Entry
            {
                Placeholder = "Enter Hairstyle Name"
            };
            datePicker = new DatePicker
            {
                MinimumDate = DateTime.Today
            };
            timePicker = new TimePicker();
            var bookButton = new Button
            {
                Text = "Book the Appointment"
            };
            bookButton.Clicked += BookButton_Clicked;

            confirmationLabel = new Label
            {
                TextColor = Colors.Green,
                FontAttributes = FontAttributes.Bold,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                FontSize= 16

            };

            logoutButton = new Button
            {
                Text = "Log out"
            };
            logoutButton.Clicked += LogoutButton_Clicked;

            Content = new StackLayout
            {
                Padding = 20,
                Spacing = 15,
                Children =
                {
                    logoImage,
                    new Label { Text = $"Welcome, {_currentUser.Name}!", FontSize = 18, FontAttributes = FontAttributes.Bold },
                    hairstyleEntry,
                    datePicker,
                    timePicker,
                    bookButton,
                    confirmationLabel,
                    logoutButton
                }
            };


        }


        private async void BookButton_Clicked(object sender, EventArgs e)
        {
            string hairstyle = hairstyleEntry.Text;
            DateTime date = datePicker.Date;
            TimeSpan time = timePicker.Time;

            if (string.IsNullOrWhiteSpace(hairstyle))
            {
                await DisplayAlert("Missing Info", "Please enter a hairstyle name.", "OK");
                return;
            }

            bool confirm = await DisplayAlert("Confirm booking", $"Do you want to book '{hairstyle}' on {date:MMM dd, yyyy} at {time:hh\\:mm}?", "Yes", "No");

            if (confirm)
            {
                var booking = new Booking
                {
                    UserId = _currentUser.Id,
                    HairstyleName = hairstyle,
                    Date = date.ToString("yyyy-MM-dd"),
                    Time = time.ToString(@"hh\:mm")
                };
                DatabaseHelper.AddBooking(booking);
                confirmationLabel.Text = $"Appoimtment booked for {hairstyle} on {date:MMM dd, yyyy} at {time:hh\\:mm}.";
            }
            else
            {
                confirmationLabel.Text = "Booking cancelled.";
            }

        }

        private async void LogoutButton_Clicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Confirm Logout", "Are you sure you want to log out?", "Yes", "No");
            if (confirm)
            {
                _currentUser = null; // Clear the current user
                Application.Current.MainPage = new NavigationPage(new LoginPage());// Navigate back to the login page
            }

        }
    }
}
