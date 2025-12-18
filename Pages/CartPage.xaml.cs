using PZ5.Helpers;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PZ5.Pages
{
    public partial class CartPage : Page
    {
        private WpfShopDBEntities _db = new WpfShopDBEntities();

        public CartPage()
        {
            InitializeComponent();

            if (!Session.IsAuthorized)
                return;

            LoadCart();
        }

        private void LoadCart()
        {
            int userId = Session.UserId.Value;

            var cartItems = _db.Carts
                .Include("Products")
                .Where(c => c.UserId == userId)
                .ToList();

            CartItemsControl.ItemsSource = cartItems;

            ItemsCountText.Text = cartItems.Count.ToString();
            TotalSumText.Text = cartItems
                .Sum(c => c.Products.Price * c.Quantity)
                .ToString("0.00") + " ₽";
        }


        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var item = (dynamic)((Button)sender).DataContext;
            var cart = item.Cart;

            _db.Carts.Remove(cart);
            _db.SaveChanges();

            LoadCart();
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsAuthorized)
                return;

            int userId = Session.UserId.Value;

            var cartItems = _db.Carts
                .Where(c => c.UserId == userId)
                .ToList();

            if (!cartItems.Any())
            {
                MessageBox.Show("Корзина пуста");
                return;
            }

            decimal totalAmount = cartItems.Sum(c => c.Products.Price * c.Quantity);

           
            var order = new Orders
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                TotalAmount = totalAmount,
                Status = 1
            };

            _db.Orders.Add(order);
            _db.SaveChanges(); 

            foreach (var item in cartItems)
            {
                _db.OrderItems.Add(new OrderItems
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    PriceAtOrder = item.Products.Price
                });
            }

            _db.Carts.RemoveRange(cartItems);
            _db.SaveChanges();

            MessageBox.Show("Заказ успешно оформлен");

            LoadCart();
        }

    }
}
