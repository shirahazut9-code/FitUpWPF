using ApiInterface;
using Model;
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FitUpWPF.Pages
{
    public partial class RegisterPage : Page
    {
        private readonly ApiService service = new ApiService();
        MemberShipTypesList m=new MemberShipTypesList();

        private static readonly Regex PhoneRegex =
            new Regex(@"^05\d{8}$", RegexOptions.Compiled);

        private static readonly Regex EmailRegex =
            new Regex(@"^[\w.-]+@[\w.-]+\.[a-zA-Z]{2,}$", RegexOptions.Compiled);

        private static readonly Regex PasswordRegex =
            new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", RegexOptions.Compiled);

        public  RegisterPage()
        {
            InitializeComponent();
            ShowTypes();



        }
        public async void ShowTypes()
        {
            MemberShipTypesList m = await service.GetMemberShipTypes();
            //   List<string> typeNameList = (List<string>)m.Select(x => x.TypeName);
            var typeNameList = m.Select(x => x.TypeName);
            cmbMembershipType.ItemsSource = typeNameList;
        }

        private async void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            HideError();

            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string phoneText = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password.Trim();
            DateTime? birthDate = dpBirthDate.SelectedDate;


           
            int membershipTypeId = cmbMembershipType.SelectedIndex + 1;

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(phoneText) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                birthDate == null)
            {
                ShowError("יש למלא את כל השדות");
                return;
            }

            if (firstName.Length < 2 || lastName.Length < 2)
            {
                ShowError("שם פרטי ושם משפחה חייבים להכיל לפחות 2 תווים");
                return;
            }

            if (!PhoneRegex.IsMatch(phoneText))
            {
                ShowError("מספר הטלפון חייב להתחיל ב-05 ולהכיל 10 ספרות");
                return;
            }

            if (!EmailRegex.IsMatch(email))
            {
                ShowError("כתובת האימייל אינה תקינה");
                return;
            }

            if (!PasswordRegex.IsMatch(password))
            {
                ShowError("הסיסמה חייבת להכיל לפחות 6 תווים, אות גדולה, אות קטנה וספרה");
                return;
            }

            btnRegister.IsEnabled = false;

            try
            {
                PersonList people = await service.GetPerson();

                if (IsEmailExists(people, email))
                {
                    ShowError("כתובת האימייל כבר קיימת במערכת");
                    return;
                }

                Members newPerson = new Members
                {
                    FirstName = firstName,
                    LastName = lastName,
                    PhonNumber = int.Parse(phoneText),
                    Email = email,
                    Pass = password,
                    BirthDate = birthDate.Value,
                    Active = true,
                    ExpirationDate = DateTime.Now.AddMonths(1),
                    TypeName = m[cmbMembershipType.SelectedIndex]
                };

                int insertedPerson = await service.InsertPerson(newPerson);

                if (insertedPerson <= 0)
                {
                    ShowError("שגיאה בשמירת המשתמש בשרת");
                    return;
                }

                // שליפת ה-ID שנוצר ל-Person החדש כדי להוסיף אותו גם לטבלת Members
                PersonList updatedPeople = await service.GetPerson();
                Person savedPerson = FindByEmail(updatedPeople, email);

                if (savedPerson != null)
                {
                    Members newMember = new Members
                    {
                        Id = savedPerson.Id,
                        TypeName = new MemberShipTypes { Id = membershipTypeId },
                        ExpirationDate = DateTime.Now.AddMonths(1)
                    };

                    await service.InsertMembers(newMember);
                }

                // מעבר לדף של המשתמש
          //      NavigationService?.Navigate(new MamberPage());
            }
            catch (Exception ex)
            {
                ShowError("שגיאה בחיבור לשרת: " + ex.Message);
            }
            finally
            {
                btnRegister.IsEnabled = true;
            }
        }

        private static bool IsEmailExists(PersonList people, string email)
        {
            return FindByEmail(people, email) != null;
        }

        private static Person FindByEmail(PersonList people, string email)
        {
            if (people == null)
            {
                return null;
            }

            foreach (Person person in people)
            {
                if (person?.Email != null &&
                    person.Email.Trim().Equals(email, StringComparison.OrdinalIgnoreCase))
                {
                    return person;
                }
            }

            return null;
        }

        private void GoToLogin_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else if (NavigationService != null)
            {
                NavigationService.Navigate(new LoginPage());
            }
        }

        private void ShowError(string message)
        {
            txtStatus.Text = message;
            txtStatus.Foreground = new SolidColorBrush(Color.FromRgb(190, 24, 93));
            txtStatus.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            txtStatus.Text = string.Empty;
            txtStatus.Visibility = Visibility.Collapsed;
        }
    }
}