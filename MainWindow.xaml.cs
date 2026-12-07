using System.Windows;

namespace kosul_4_1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Login(object sender, RoutedEventArgs e)
        {
            // Берем текст из полей
            string userLogin = name.Text;
            string pass = password.Password;

            if (userLogin == "admin" && pass == "123123")
            {
                Window1 adminWindow = new Window1("admin");
                adminWindow.Show();
                this.Close(); 
            }
            else if (userLogin == "user" && pass == "123123")
            {
                Window1 userWindow = new Window1("user");
                userWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}