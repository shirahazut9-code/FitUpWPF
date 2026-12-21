//using System;
//using System.Text.RegularExpressions;
//using System.Windows;
//using System.Windows.Controls;
//using System.Windows.Input;
//using System.Windows.Media;
//using APIFitUp;
//using Model;

//namespace FitUpWPF.Pages
//{
//    public partial class LoginPage : Page
//    {

        //ApiService service = new ApiService();

        //private static readonly Regex EmailRegex =
        //    new Regex(@"^[\w.-]+@[\w.-]+\.[a-zA-Z]{2,}$", RegexOptions.Compiled);

        //private static readonly Regex PasswordRegex =
        //    new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", RegexOptions.Compiled);

        //public LoginPage()
        //{
        //    InitializeComponent();
        //}

        //        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        //        {
        //            HideStatus();

        //            string email = txtEmail.Text.Trim();
        //            string password = txtPassword.Password;

        //            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        //            {
        //                ShowError("יש להזין אימייל וסיסמה");
        //                return;
        //            }

        //            if (!EmailRegex.IsMatch(email))
        //            {
        //                ShowError("כתובת האימייל אינה תקינה");
        //                return;
        //            }

        //            if (!PasswordRegex.IsMatch(password))
        //            {
        //                ShowError("הסיסמה חייבת להכיל לפחות 6 תווים: אות גדולה, אות קטנה וספרה");
        //                return;
        //            }

        //            btnLogin.IsEnabled = false;

        //            try
        //            {
        //                PersonList people = await service.GetAllPerson();
        //                Person foundPerson = FindPerson(people, email, password);

        //                if (foundPerson == null)
        //                {
        //                    ShowError("האימייל או הסיסמה שגויים");
        //                    return;
        //                }

        //                ShowSuccess($"שלום {foundPerson.FirstName} {foundPerson.LastName}, התחברת בהצלחה!");
        //            }
        //            catch (Exception ex)
        //            {
        //                ShowError("שגיאה בחיבור לשרת: " + ex.Message);
        //            }
        //            finally
        //            {
        //                btnLogin.IsEnabled = true;
        //            }
        //        }

        //        private Person FindPerson(PersonList people, string email, string password)
        //        {
        //            if (people == null)
        //            {
        //                return null;
        //            }

        //            foreach (Person person in people)
        //            {
        //                if (person?.Email != null &&
        //                    person.Email.Trim().Equals(email, StringComparison.OrdinalIgnoreCase) &&
        //                    person.Pass == password)
        //                {
        //                    return person;
        //                }
        //            }

        //            return null;
        //        }

        //        private void GoToRegister_Click(object sender, RoutedEventArgs e)
        //        {
        //            NavigationService?.Navigate(new RegisterPage());
        //        }

        //        private void GoToRegister_TextClick(object sender, MouseButtonEventArgs e)
        //        {
        //            NavigationService?.Navigate(new RegisterPage());
        //        }

        //        private void ShowError(string message)
        //        {
        //            txtStatus.Text = message;
        //            txtStatus.Foreground = new SolidColorBrush(Color.FromRgb(190, 24, 93));
        //            txtStatus.Visibility = Visibility.Visible;
        //        }

        //        private void ShowSuccess(string message)
        //        {
        //            txtStatus.Text = message;
        //            txtStatus.Foreground = new SolidColorBrush(Color.FromRgb(22, 101, 52));
        //            txtStatus.Visibility = Visibility.Visible;
        //        }

        //        private void HideStatus()
        //        {
        //            txtStatus.Text = string.Empty;
        //            txtStatus.Visibility = Visibility.Collapsed;
        //        }
        //    }
        //}
