using ApiInterface;
using Model;
using System;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FitUpWPF.Pages
{
    public partial class LoginPage : Page
    {
        private readonly ApiService service = new ApiService();

        private static readonly Regex EmailRegex =
            new Regex(@"^[\w.-]+@[\w.-]+\.[a-zA-Z]{2,}$", RegexOptions.Compiled);

        private static readonly Regex PasswordRegex =
            new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", RegexOptions.Compiled);

        public LoginPage()
        {
            InitializeComponent();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            HideStatus();

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("יש להזין אימייל וסיסמה");
                return;
            }

            if (!EmailRegex.IsMatch(email))
            {
                ShowError("כתובת האימייל אינה תקינה");
                return;
            }

            if (!PasswordRegex.IsMatch(password))
            {
                ShowError("הסיסמה חייבת להכיל לפחות 6 תווים: אות גדולה, אות קטנה וספרה");
                return;
            }

            btnLogin.IsEnabled = false;

            try
            {
                PersonList people = await service.GetPerson();
                Person foundPerson = FindPerson(people, email, password);

                if (foundPerson == null)
                {
                    ShowError("האימייל או הסיסמה שגויים");
                    return;
                }

                await NavigateByRole(foundPerson);//לבדוק מה קרה כאן 
            }
            catch (Exception ex)
            {
                ShowError("שגיאה בחיבור לשרת: " + ex.Message);
            }
            finally
            {
                btnLogin.IsEnabled = true;
            }
        }

        private async System.Threading.Tasks.Task NavigateByRole(Person person)//  
        {
            if ( person == null)
            {
                return;
            }

            // בדיקה אם הוא מנהל
            ManagerList managers = await service.GetManager();

            Manager m=managers.Find(x => person.Id == x.Id);
            if (m != null)
            {               
                        NavigationService.Navigate(new ManagerPage(m));
                        return;
                    
                
            }

            // בדיקה אם הוא מאמן
            TrainersList trainers = await service.GetTrainers();
            if (trainers != null)
            {
                Trainers t = trainers.Find(x => person.Id == x.Id);
                    if (t!=null)
                    {
                        NavigationService.Navigate(new TrainerPage(t));
                        return;
                    }
                
            }

            //בדיקה אם הוא מתאמן במכון 
            MembersList member = await service.GetMembers();
            if(member!=null)
            {
                Members ms = member.Find(X => person.Id == X.Id);
                if (ms != null)
                {
                    NavigationService.Navigate(new MamberPage(ms));
                    return;
                }
            }

            
        }

        private static Person? FindPerson(PersonList people, string email, string password)
        {
            if (people == null)
            {
                return null;
            }

            foreach (Person person in people)
            {
                if (person?.Email != null &&
                    person.Email.Trim().Equals(email, StringComparison.OrdinalIgnoreCase) &&
                    person.Pass == password)
                {
                    return person;
                }
            }

            return null;
        }

        private void GoToRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegisterPage());
        }

        private void ShowError(string message)
        {
            txtStatus.Text = message;
            txtStatus.Foreground = new SolidColorBrush(Color.FromRgb(190, 24, 93));
            txtStatus.Visibility = Visibility.Visible;
        }

        private void HideStatus()
        {
            txtStatus.Text = string.Empty;
            txtStatus.Visibility = Visibility.Collapsed;
        }
    }
}