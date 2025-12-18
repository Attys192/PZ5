using PZ5.Helpers;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PZ5.Pages
{
    public partial class OrdersPage : Page
    {
        private WpfShopDBEntities _db = new WpfShopDBEntities();

        public OrdersPage()
        {
            InitializeComponent();

            if (!Session.IsAuthorized)
                return;

            LoadOrders();
        }

        private void LoadOrders()
        {
            int userId = Session.UserId.Value;

            var orders = _db.Orders
                .Include("OrderStatus")
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.Id,
                    o.OrderDate,
                    o.TotalAmount,
                    StatusName = o.OrderStatus.Name,
                    ItemsCount = o.OrderItems.Count
                })
                .ToList();

            OrdersItemsControl.ItemsSource = orders;
        }

        private void OrderDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int orderId)
            {
                NavigationService.Navigate(new OrderDetailsPage(orderId));
            }
        }
    }
}