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

namespace BankSystem.View
{
    /// <summary>
    /// Логика взаимодействия для Autorization.xaml
    /// </summary>
    
    public partial class Autorization : Window
    {
        private string destination;
        public Autorization(string dest)
        {
            InitializeComponent();

            destination = dest;
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void autorization(object sender, RoutedEventArgs e)
        {
            if (EnterLogin.Text.Equals(string.Empty) || EnterPassword.Password.Equals(string.Empty))
            {
                MessageBox.Show("Поля не должны быть пустыми.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (EnterLogin.Text == "1" && EnterPassword.Password == "1")
            {
                switch (destination)
                {
                    case "employee":
                        View.Employee employee = new View.Employee();
                        this.Hide();
                        employee.ShowDialog();
                        this.Close();
                        break;
                    case "sysadmin":
                        View.SysAdmin admin = new View.SysAdmin();
                        this.Hide();
                        admin.ShowDialog();
                        this.Close();
                        break;
                }
            }
            else MessageBox.Show("Введены неверные данные.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);

        }
    }
}
