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
using Практическая_16.ModelsBD;

namespace Практическая_16
{
   
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDBInDataGrid();
            using (SalesContext _db = new SalesContext())
            {
                var tableRroduct = _db.Products.ToList();
            }

        }


        void LoadDBInDataGrid()
        {

            using (SalesContext _db = new SalesContext())
            {
                int selectedIndex = DataGrid1.SelectedIndex;
                DataGrid1.ItemsSource = _db.Products.ToList();
                if (selectedIndex != -1)
                {
                    if (selectedIndex >= DataGrid1.Items.Count)
                        selectedIndex = DataGrid1.Items.Count - 1;
                    DataGrid1.SelectedIndex = selectedIndex;
                    DataGrid1.ScrollIntoView(DataGrid1.SelectedItem);
                }
                DataGrid1.Focus();
            }

        }

        private void btn_add_Click(object sender, RoutedEventArgs e)
        {
            Data.product = null;
            AddEditProduct f = new AddEditProduct();
            f.Owner = this;
            f.ShowDialog();
            LoadDBInDataGrid();
        }

        private void btn_edit_Click(object sender, RoutedEventArgs e)
        {
            if (DataGrid1.SelectedItem != null)
            {
                Data.product = (Product)DataGrid1.SelectedItem;
                AddEditProduct f = new AddEditProduct();
                f.Owner = this;
                f.ShowDialog();
                LoadDBInDataGrid();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result;
            result = MessageBox.Show("Удалить запись?", "Удаление записи",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {

                try
                {
                    Product row = (Product)DataGrid1.SelectedItem;
                    if (row != null)
                    {
                        using (SalesContext _db = new SalesContext())
                        {
                            _db.Products.Remove(row);
                            _db.SaveChanges();
                        }
                        LoadDBInDataGrid();
                    }
                }
                catch
                {
                    MessageBox.Show("Ошибка удаления");
                }

            }
            else DataGrid1.Focus();
        }
        private void btnFind_Click(object sender, RoutedEventArgs e)
        {
            // Получаем коллекцию элементов из DataGrid
            List<Product> listItem = (List<Product>)DataGrid1.ItemsSource;

            // Фильтрация по названию
            var filtered = listItem.Where(p => p.ProductName.Contains(tbFind.Text));


            if (filtered.Count() > 0)
            {
                // Берём первый 
                var item = filtered.First();

                // Выделяем его 
                DataGrid1.SelectedItem = item;

                // Прокручиваем таблицу 
                DataGrid1.ScrollIntoView(item);

                DataGrid1.Focus();
            }
            else
            {
                MessageBox.Show("Ничего не найдено");
            }
        }
            private void btnFiltered_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(tbFiltered.Text))
            {
                using (SalesContext _db = new SalesContext())
                {
                    // Фильтрация по названию продукта
                    var filtered = _db.Products
                        .Where(p => p.ProductName.StartsWith(tbFiltered.Text));

                    // Отображаем результат
                    DataGrid1.ItemsSource = filtered.ToList();
                }
            }
            else
            {
                // Если поле пустое — загрузить всю таблицу
                LoadDBInDataGrid();
            }
        }
    }
  }


