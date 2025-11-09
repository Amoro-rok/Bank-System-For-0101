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

namespace BankSystem
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private BankAccount[] accounts;
        public MainWindow()
        {
            InitializeComponent();

        }

        private void CreateClient1_Click(object sender, RoutedEventArgs e)
        {

            foreach (TextBox item in InputPanel.Children)
            {
                if (item.Text.Equals(string.Empty))
                {
                    MessageBox.Show("Все поля должны быть заполнены.", Title="Ошибка", MessageBoxButton.OK);
                    return;
                }
            }

            int accNum = Convert.ToInt32(EnterAccountNumber.Text);
            string fName = EnterFullName.Text;
            string passNum = EnterPassportNumber.Text;
            DateTime bday = (DateTime)EnterBirthday.SelectedDate;
            DateTime createDate = DateTime.Now;
            double moneyAmount = Convert.ToDouble(EnterMoneyAmount.Text);
            int depTerm = Convert.ToInt32(EnterDepositTerm.Text);

            accounts[0] = new BankAccount(accNum, createDate, fName, passNum, bday, moneyAmount, depTerm);
        }

        private void CreateClient2_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ShowClient1_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ShowClient2_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
