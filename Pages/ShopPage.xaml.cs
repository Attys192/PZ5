using PZ5.Helpers;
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

namespace PZ5.Pages
{
    /// <summary>
    /// Логика взаимодействия для ShopPage.xaml
    /// </summary>
    public partial class ShopPage : Page
    {
        private WpfShopDBEntities _db = new WpfShopDBEntities();

        public ShopPage()
        {
            InitializeComponent();
            LoadCategories();
            LoadProducts();
        }

        private void LoadCategories()
        {
            CategoryComboBox.Items.Add("Все");

            var categories = _db.Categories.ToList();
            foreach (var category in categories)
            {
                CategoryComboBox.Items.Add(category.Name);
            }

            CategoryComboBox.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            var products = _db.Products.ToList();

           
            if (CategoryComboBox.SelectedIndex > 0)
            {
                string selectedCategory = CategoryComboBox.SelectedItem.ToString();
                products = products
                    .Where(p => p.Categories.Name == selectedCategory)
                    .ToList();
            }

       
            if (SortComboBox.SelectedItem != null)
            {
                string sort = ((ComboBoxItem)SortComboBox.SelectedItem).Content.ToString();

                if (sort == "По названию")
                    products = products.OrderBy(p => p.Name).ToList();

                if (sort == "По цене")
                    products = products.OrderBy(p => p.Price).ToList();
            }

            ProductsItemsControl.ItemsSource = products;
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadProducts();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadProducts();
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsAuthorized)
            {
                MessageBox.Show("Для добавления в корзину необходимо войти");
                return;
            }

            var product = (Products)((Button)sender).DataContext;

            int userId = Session.UserId.Value;

            var cartItem = _db.Carts
                .FirstOrDefault(c => c.UserId == userId && c.ProductId == product.Id);

            if (cartItem == null)
            {
                _db.Carts.Add(new Carts
                {
                    UserId = userId,
                    ProductId = product.Id,
                    Quantity = 1
                });
            }
            else
            {
                cartItem.Quantity++;
            }

            _db.SaveChanges();
        }


    }
}
