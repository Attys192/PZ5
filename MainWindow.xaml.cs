using PZ5.Helpers;
using PZ5.Pages;
using PZ5.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PZ5
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Session.Load();
            UpdateUserUI();
            MainFrame.Navigate(new ShopPage());
        }

        private void ShopButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ShopPage());
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Pages.CartPage());
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsAuthorized)
            {
                MessageBox.Show("Необходимо войти");
                return;
            }

            MainFrame.Navigate(new Pages.OrdersPage());
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();

            if (loginWindow.ShowDialog() == true)
            {
                MessageBox.Show($"Вы вошли как {Session.Username}");
                UpdateUserUI();
            }
            UserTextBlock.Text = Session.Username;

        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Session.Logout();

            MessageBox.Show("Вы вышли из системы");

            UserTextBlock.Text = "";
            UpdateUserUI();
            MainFrame.Navigate(new Pages.ShopPage());
        }
        private void UpdateUserUI()
        {
            if (Session.IsAuthorized)
            {
                UserTextBlock.Text = Session.Username;
                LogoutButton.Visibility = Visibility.Visible;
            }
            else
            {
                UserTextBlock.Text = "";
                LogoutButton.Visibility = Visibility.Collapsed;
            }
        }

    }
}
