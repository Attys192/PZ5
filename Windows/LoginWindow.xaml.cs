using System.Linq;
using System.Windows;
using System.Windows.Input;
using PZ5.Helpers;

namespace PZ5.Windows
{
    public partial class LoginWindow : Window
    {
        private WpfShopDBEntities _db = new WpfShopDBEntities();

        public LoginWindow()
        {
            InitializeComponent();

            // Фокус на поле логина при открытии
            Loaded += (s, e) => LoginTextBox.Focus();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            // Валидация
            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Введите логин");
                LoginTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите пароль");
                PasswordBox.Focus();
                return;
            }

            string passwordHash = PasswordHelper.Hash(password);

            var user = _db.Users
                .FirstOrDefault(u => u.Username == login && u.PasswordHash == passwordHash);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                PasswordBox.Focus();
                PasswordBox.SelectAll();
                return;
            }

            Session.Login(user.Id, user.Username);

            this.DialogResult = true;
            this.Close();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            var result = registerWindow.ShowDialog();

            if (result == true)
            {
                this.DialogResult = true;
                this.Close();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

      
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }
    }
}