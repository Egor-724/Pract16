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
using System.Windows.Shapes;
using Практическая_16.ModelsBD;

namespace Практическая_16
{
   
    public partial class AddEditProduct : Window
    {
        SalesContext db = new SalesContext();
        Product product;

        public AddEditProduct()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (Data.product == null)
            {
                this.Title = "Добавление записи";
                btnAddEdit.Content = "Добавить";

                product = new Product()
                {
                    DateOfReceipt = DateTime.Now
                };
            }
            else
            {
                this.Title = "Редактирование записи";
                btnAddEdit.Content = "Изменить";

                product = db.Products.Find(Data.product.Id);
            }

            this.DataContext = product;
        }

        private void btn_AddEdit_Click(object sender, RoutedEventArgs e)
        {
            if (tbProductName.Text.Length == 0 || tbPrice.Text.Length == 0)
            {
                MessageBox.Show("Заполните обязательные поля");
                return;
            }

            if (Data.product == null)
                db.Products.Add(product);

            db.SaveChanges();

            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
