using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace FitUpWPF.Pages
{
    public partial class RegisterPage : Page
    {
        private static readonly HttpClient _http = new()
        {
            BaseAddress = new Uri("https://localhost:5011")
        };

        public RegisterPage()
        {
            InitializeComponent();
        }

        private async void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string phoneText = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string pass = txtPassword.Password;
            DateTime? birthDate = dpBirthDate.SelectedDate;
            int membershipTypeId = cmbMembershipType.SelectedIndex + 1;

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(phoneText) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(pass) ||
                birthDate == null)
            {
                ShowStatus("יש למלא את כל שדות החובה.", isError: true);
                return;
            }

            if (!long.TryParse(phoneText, out long phoneNumber))
            {
                ShowStatus("מספר טלפון חייב להכיל ספרות בלבד.", isError: true);
                return;
            }

            btnRegister.IsEnabled = false;
            ShowStatus("בודק אם המשתמש קיים ושומר פרטים...", isError: false);

            try
            {
                var newPerson = new RegisterRequest
                {
                    FirstName = firstName,
                    LastName = lastName,
                    PhonNumber = phoneNumber,
                    Email = email,
                    Pass = pass,
                    BirthDate = birthDate.Value,
                    Active = true,
                    MemberShipTypeID = membershipTypeId
                };

                HttpResponseMessage response = await _http.PostAsJsonAsync("api/auth/register", newPerson);

                if (response.IsSuccessStatusCode)
                {
                    ShowStatus("נרשמת בהצלחה! הפרטים נשמרו במערכת. אפשר לעבור להתחברות.", isError: false);
                }
                else if (response.StatusCode == HttpStatusCode.BadRequest ||
                         response.StatusCode == HttpStatusCode.Conflict)
                {
                    string serverMsg = await response.Content.ReadAsStringAsync();
                    ShowStatus(string.IsNullOrWhiteSpace(serverMsg)
                        ? "משתמש עם האימייל הזה כבר קיים במערכת."
                        : serverMsg, isError: true);
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    ShowStatus(string.IsNullOrWhiteSpace(error) ? "לא ניתן להשלים את ההרשמה." : error, isError: true);
                }
            }
            catch (Exception ex)
            {
                ShowStatus("שגיאת תקשורת מול השרת: " + ex.Message, isError: true);
            }
            finally
            {
                btnRegister.IsEnabled = true;
            }
        }

        private void GoToLogin_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new LoginPage());
        }

        private void GoToLogin_TextClick(object sender, MouseButtonEventArgs e)
        {
            NavigationService?.Navigate(new LoginPage());
        }

        private void ShowStatus(string message, bool isError)
        {
            txtStatus.Text = message;
            txtStatus.Foreground = isError
                ? new SolidColorBrush(Color.FromRgb(190, 24, 93))
                : new SolidColorBrush(Color.FromRgb(22, 101, 52));
        }

        private class RegisterRequest
        {
            public string FirstName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public long PhonNumber { get; set; }
            public string Email { get; set; } = string.Empty;
            public string Pass { get; set; } = string.Empty;
            public DateTime BirthDate { get; set; }
            public bool Active { get; set; }
            public int MemberShipTypeID { get; set; }
        }
    }
}