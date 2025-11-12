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
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.IO;
using System.Text.RegularExpressions;
using BankSystem.Classes;


namespace BankSystem.View
{
    /// <summary>
    /// Логика взаимодействия для ClientWindow.xaml
    /// </summary>
    public partial class ClientWindow : Window
    {

        ListOfAccounts accounts = new ListOfAccounts();
        BankAccount account;
        public ClientWindow()
        {
            InitializeComponent();
            accounts.getListOfAccs();
        }

        

        private bool accfound = false;
        private bool numchanged = false;
        private void accnumchanged(object sender, RoutedEventArgs e)
        {
            numchanged = true;

            accounts.Save();
        }
        
        private void ShowAcc(object sender, RoutedEventArgs e)
        {
            if (!accfound || numchanged) 
            { 
                account = accounts.FindAcc(Convert.ToInt32(EnterAccNumber.Text)); 
                if (account == null) return;
                numchanged = false; 
                accfound = true; 
            }
            
            MoneyDisplay.Text = $"Количество денег: {account.money}";
            StatusDisplay.Text = $"Статус: {account.status}";
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MoneyAddbtn_Click(object sender, RoutedEventArgs e)
        {
            if (account == null) { MessageBox.Show("Счёт не выбран", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            if (EnterAccAdd.Text.Equals(string.Empty))
            {
                MessageBox.Show("Введите количество денег.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            if (!account.AddMoney(Convert.ToDouble(EnterAccAdd.Text)))
            {
                MessageBox.Show("Ошибка операции.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            accounts.Save();
        }

        private void MoneySubbtn_Click(object sender, RoutedEventArgs e)
        {
            if (account == null) { MessageBox.Show("Счёт не выбран", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            if (EnterAccSub.Text.Equals(string.Empty))
            {
                MessageBox.Show("Введите количество денег.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            if (!account.SubstractMoney(Convert.ToDouble(EnterAccAdd.Text)))
            {
                MessageBox.Show("Ошибка операции.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            accounts.Save();
        }

        private void Transferbtn_Click(object sender, RoutedEventArgs e)
        {
            if (account == null) { MessageBox.Show("Счёт не выбран", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); return; }

            if (EnterAccTransferNum.Text.Equals(string.Empty))
            {
                MessageBox.Show("Введите номер счёта.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            if (EnterAccTransferMoney.Text.Equals(string.Empty))
            {
                MessageBox.Show("Введите количество денег.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            if (!account.Transfer(Convert.ToDouble(EnterAccTransferMoney.Text), accounts.FindAcc(Convert.ToInt32(EnterAccTransferNum.Text))))
            {
                MessageBox.Show("Ошибка перевода.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            accounts.Save();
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
