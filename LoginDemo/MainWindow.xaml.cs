using System.Windows;
using LoginDemo.Views;

namespace LoginDemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainContent.Content = new LoginControl();
        }
        public void SwitchToAdmin()
        {
            MainContent.Content = new AdminControl();
        }
        public void SwitchToUser()
        {
            MainContent.Content = new UsersControl();
        }
        public void SwitchToLogin()
        {
            MainContent.Content = new LoginControl();
        }
    }
}