using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<MenuItem> MenuItems { get; set; }
        public ObservableCollection<Order> Orders { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            MenuItems = new ObservableCollection<MenuItem>()
            {
                new MenuItem { Item="Burger", Category="Food", Price=5 },
                new MenuItem { Item="Pizza", Category="Food", Price=8 },
                new MenuItem { Item="Coke", Category="Drink", Price=2 },
                new MenuItem { Item="Coffee", Category="Drink", Price=3 }
            };

            Orders = new ObservableCollection<Order>();

            MenuGrid.ItemsSource = MenuItems;
            OrdersGrid.ItemsSource = Orders;
            cmbItem.ItemsSource = MenuItems;
            cmbItem.DisplayMemberPath = "Item";
        }

        private void cmbItem_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbItem.SelectedItem is MenuItem selected)
            {
                txtCategory.Text = selected.Category;
            }
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (cmbItem.SelectedItem is MenuItem selected && int.TryParse(txtQuantity.Text, out int qty))
            {
                Orders.Add(new Order
                {
                    Customer = txtCustomer.Text,
                    Item = selected.Item,
                    Category = selected.Category,
                    Quantity = qty,
                    TotalPrice = qty * selected.Price
                });

                txtCustomer.Clear();
                txtQuantity.Clear();
            }
            else
            {
                MessageBox.Show("Please enter valid data.");
            }
        }

        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersGrid.SelectedItem is Order selected)
            {
                Orders.Remove(selected);
            }
        }
    }

    public class MenuItem
    {
        public string Item { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
    }

    public class Order
    {
        public string Customer { get; set; }
        public string Item { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public double TotalPrice { get; set; }
    }
}