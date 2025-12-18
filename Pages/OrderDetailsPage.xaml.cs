using PZ5.Helpers;
using System;
using System.Linq;
using System.Windows.Controls;

namespace PZ5.Pages
{
    public partial class OrderDetailsPage : Page
    {
        private WpfShopDBEntities _db = new WpfShopDBEntities();
        private int _orderId;

        public OrderDetailsPage(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            LoadOrderDetails();
        }

        private void LoadOrderDetails()
        {
           
            var order = _db.Orders
                .Include("OrderStatus")
                .FirstOrDefault(o => o.Id == _orderId);

            if (order != null)
            {
                OrderIdText.Text = order.Id.ToString();
                OrderDateText.Text = order.OrderDate.ToString("dd.MM.yyyy HH:mm");
                OrderTotalText.Text = order.TotalAmount.ToString("N2") + " ₽";
                OrderStatusText.Text = order.OrderStatus?.Name ?? "Неизвестно";
            }

            
            var items = _db.OrderItems
                .Include("Products")
                .Where(i => i.OrderId == _orderId)
                .ToList()
                .Select(i => new
                {
                    ProductName = i.Products?.Name ?? "Товар не найден",
                    PriceAtOrder = i.PriceAtOrder,
                    Quantity = i.Quantity,
                    Total = i.PriceAtOrder * i.Quantity,
                    ProductImage = i.Products?.ImgPath
                })
                .ToList();

            OrderItemsControl.ItemsSource = items;
        }
    }
}