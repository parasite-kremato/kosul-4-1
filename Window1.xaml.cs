using System.Collections.Generic;
using System.Windows;

namespace kosul_4_1
{
    public partial class Window1 : Window
    {
        // Список пользователей (наша "база")
        private List<User> usersList = new List<User>
        {
            new User { Id = 1, Логин = "admin", Роль = "admin", Заблокирован = 0 },
            new User { Id = 2, Логин = "user", Роль = "user", Заблокирован = 0 }
        };

        public Window1()
        {
            InitializeComponent();
            upravlenie.ItemsSource = usersList;
        }

        public Window1(string role) : this()
        {
            if (role != "admin")
            {
                perexod.Visibility = Visibility.Collapsed;
                dataGridUsers.Visibility = Visibility.Collapsed;
            }
        }
        private void btnUnblock_Click(object sender, RoutedEventArgs e)
        {
            User selected = upravlenie.SelectedItem as User;

            if (selected != null)
            {
                selected.Заблокирован = 0; 
                upravlenie.Items.Refresh();
                MessageBox.Show("Пользователь разблокирован!");
            }
            else
            {
                MessageBox.Show("Выберите пользователя в таблице!");
            }
        }
    }

    public class User
    {
        public int Id { get; set; } 
        public string Логин { get; set; }
        public string Роль { get; set; }
        public int Заблокирован { get; set; }
    }
}