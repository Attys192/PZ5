using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using PZ5.Helpers;

namespace PZ5.Windows
{
    public partial class RegisterWindow : Window
    {
        private WpfShopDBEntities _db = new WpfShopDBEntities();

        public RegisterWindow()
        {
            InitializeComponent();
            Loaded += (s, e) => LoginTextBox.Focus();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;

            // Пустые поля
            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Введите логин");
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Введите email");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите пароль");
                return;
            }

            // Минимальная длина
            if (login.Length < 3)
            {
                MessageBox.Show("Логин должен содержать минимум 3 символа");
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов");
                return;
            }

           
            if (_db.Users.Any(u => u.Username == login))
            {
                MessageBox.Show("Такой логин уже существует");
                return;
            }

            var user = new Users
            {
                Username = login,
                Email = email,
                PasswordHash = PasswordHelper.Hash(password),
                RegistrationDate = DateTime.Now
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            MessageBox.Show("Регистрация успешна");
            this.Close();
        }
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
