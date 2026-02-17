using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HorrorPark
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public int CurrentUserId { get; set; }
        public string CurrentUserRole { get; set; }
        public MainWindow()
        {
            InitializeComponent();
        }
        
        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
            txtWelcome.Text = $"Вы: {CurrentUserRole} (ID: {CurrentUserId})";

            if (CurrentUserRole == "Admin")
            {
                btnManageProducts.Visibility = Visibility.Visible;
                btnManageUsers.Visibility = Visibility.Visible;
            }
            else if (CurrentUserRole == "Manager")
                btnManageProducts.Visibility = Visibility.Visible;
        }
        
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
        private void BtnProducts_Click(object sender, RoutedEventArgs e)
        {
            new ProductsWindow(CurrentUserId).ShowDialog();
        }
        private void BtnCart_Click(object sender, RoutedEventArgs e)
        {
            new CartWindow(CurrentUserId).ShowDialog();
        }
        private void BtnHistory_Click(object sender, RoutedEventArgs e)
        {
            new PurchaseHistoryWindow(CurrentUserId).ShowDialog();
        }
        private void btnManageProducts_Click(object sender, RoutedEventArgs e)
        {
            new ManageProductsWindow().ShowDialog();
        }
        private void btnManageUsers_Click(object sender, RoutedEventArgs e)
        {
            new ManageUsersWindow().ShowDialog();
        }

    }
}