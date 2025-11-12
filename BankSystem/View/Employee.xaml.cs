using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для Employee.xaml
    /// </summary>
    public partial class Employee : Window
    {
        List<BankAccount> accounts;
        BankAccount account;

        public Employee()
        {
            InitializeComponent();

            getListOfAccs();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void getListOfAccs()
        {
            DataContractJsonSerializer jsonFormatter = new DataContractJsonSerializer(typeof(List<BankAccount>));
            FileStream fs = new FileStream(Environment.CurrentDirectory+@"\clients.json", FileMode.Open);
            accounts = (List<BankAccount>)jsonFormatter.ReadObject(fs);
            fs.Close();
        }

        private BankAccount FindAcc(int id)
        {
            BankAccount acc = accounts.FirstOrDefault(p => p.accountNumber == id);
            if (acc == null) { MessageBox.Show("Неверный номер счёта.", Title = "Ошибка", MessageBoxButton.OK); return new BankAccount(); }
            return acc;
        }

        private void Save()
        {
            DataContractJsonSerializer jsonFormatter = new DataContractJsonSerializer(typeof(List<BankAccount>));
            FileStream fs = new FileStream(Environment.CurrentDirectory + @"\clients.json", FileMode.Create);
            jsonFormatter.WriteObject(fs, accounts);
            fs.Close();
        }

        private bool accfound = false;
        private bool numchanged = false;
        private void accnumchanged(object sender, RoutedEventArgs e)
        {
            numchanged = true;

            Save();
        }

        private void ShowAcc(object sender, RoutedEventArgs e)
        {
            if (!accfound || numchanged)
            {
                account = FindAcc(Convert.ToInt32(EnterAccNumber.Text));
                if (account == null) return;
                numchanged = false;
                accfound = true;
            }

            Display.Text = account.OutAccount();
        }


        private void ResetAccbtn_Click(object sender, RoutedEventArgs e)
        {
            if (account == null) { MessageBox.Show("Счёт не выбран", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            if (MessageBox.Show("Вы уверены, что хотите обнулить счёт?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question).Equals(MessageBoxResult.Yes)) account.ResetAccount();
            Save();
        }

        private void BankruptAccbtn_Click(object sender, RoutedEventArgs e)
        {
            if (account == null) { MessageBox.Show("Счёт не выбран", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            if (MessageBox.Show("Вы уверены, что хотите объявить владельца счёта банкротом?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question).Equals(MessageBoxResult.Yes)) account.BankruptAccount();
            Save();
        }

        private void numinpt(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void numkdwn(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space) e.Handled = true;
            if (e.Key == Key.V && Keyboard.Modifiers == ModifierKeys.Control)
            {
                string clipboardText = Clipboard.GetText();
                if (!Regex.IsMatch(clipboardText, "^[0-9]+$"))
                    e.Handled = true;
            }
        }

        private void moneyinpt(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+(,[0-9]+)?$");
        }

        private void moneykdwn(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space) e.Handled = true;
            if (e.Key == Key.V && Keyboard.Modifiers == ModifierKeys.Control)
            {
                string clipboardText = Clipboard.GetText();
                if (!Regex.IsMatch(clipboardText, "^[0-9]+(,[0-9]+)?$"))
                    e.Handled = true;
            }
        }
    }
}
