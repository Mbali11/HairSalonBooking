using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace schoolEventPlanner
{
    //Reset password page for users who forgot their password
    public class ForgotPasswordPage : ContentPage

    {
        // UI elements for the Forgot Password page
        Entry emailEntry;
        Entry newPasswordEntry;
        Entry confirmPasswordEntry;
        Label messageLabel;

        public ForgotPasswordPage()
        {
            // Title of the page
            Title = "Reset Password";

            // Initialize UI elements
            emailEntry = new Entry { Placeholder = "Enter your email" };// Placeholder text for email entry
            newPasswordEntry = new Entry { Placeholder = "New Password", IsPassword = true };// Placeholder text for new password entry
            confirmPasswordEntry = new Entry { Placeholder = "Confirm Password", IsPassword = true };// Placeholder text for confirm password entry
            messageLabel = new Label();

            var resetButton = new Button { Text = "Reset Password" };// Button to trigger password reset
            resetButton.Clicked += OnResetClicked;// Event handler for button click

            // Layout for the page
            Content = new StackLayout
            {
                Padding = 20,
                Children = {// StackLayout to arrange UI elements vertically
                    emailEntry,// Entry for user email input
                    newPasswordEntry,// Entry for new password input
                    confirmPasswordEntry,// Entry for confirming new password input
                    resetButton,// Button to reset password
                    messageLabel// Label to display messages to the user
                }
            };
        }

        private async void OnResetClicked(object sender, EventArgs e)
        {
            // Event handler for reset button click
            var email = emailEntry.Text?.Trim();
            var newPassword = newPasswordEntry.Text?.Trim();
            var confirmPassword = confirmPasswordEntry.Text?.Trim();

            // Validate inputs
            if (string.IsNullOrEmpty(email))
            {
                messageLabel.Text = "Please enter your email.";
                return;
            }

            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
            {
                messageLabel.Text = "Password must be at least 6 characters.";
                return;
            }

            if (newPassword != confirmPassword)
            {
                messageLabel.Text = "Passwords do not match.";
                return;
            }

            var user = DatabaseHelper.FindUserByEmail(email);
            if (user == null)
            {
                messageLabel.Text = "No account found with that email.";
                return;
            }

            bool confirmReset = await DisplayAlert("Confirm Reset", "Are you sure you want to reset your password?", "Yes", "No");
            if (!confirmReset)
            {
                messageLabel.Text = "Password reset cancelled.";
                return;
            }

            // Update the user's password in the database
            bool success = DatabaseHelper.UpdatePassword(email, newPassword);

            if (success)
            {
                messageLabel.Text = "Password updated successfully! Please log in with your new password.";// Message for successful password update
                Application.Current.MainPage = new NavigationPage(new LoginPage());// Redirect to login page after successful password reset


            }else
            {
                // Message for failed password update
                messageLabel.TextColor = Color.FromArgb("#FF0000");// Set text color to red for error messages
                messageLabel.Text = "Error updating password.";


                //messageLabel.Text = success ? "Password updated successfully!" : "Error updating password.";



            }
        }
    }
}
