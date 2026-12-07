using System.Windows;

namespace kosul_4_1
{
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();

            var products = new[]
            {
                new { ID = 1, Продавец = "Ромашка", Название = "Хлеб", Цена = 50 },
                new { ID = 2, Продавец = "Вектор", Название = "Молоко", Цена = 80 }
            };
            market.ItemsSource = products;
        }
    }
}