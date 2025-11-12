using BankSystem.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Security.Principal;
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
    /// Логика взаимодействия для SysAdmin.xaml
    /// </summary>
    public partial class SysAdmin : Window
    {

        ListOfAccounts accounts = new ListOfAccounts();
        BankAccount account;

        public SysAdmin()
        {
            InitializeComponent();

            accounts.getListOfAccs();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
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
            if (EnterAccNumber.Text.Equals(string.Empty)) { MessageBox.Show("Введите номер счёта", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
            if (!accfound || numchanged)
            {
                account = accounts.FindAcc(Convert.ToInt32(EnterAccNumber.Text));
                if (account == null) return;
                numchanged = false;
                accfound = true;
            }

            Display.Text = account.OutAccount();
        }

        private void AddAccbtn_Click(object sender, RoutedEventArgs e)
        {
            View.AddClient addClient = new View.AddClient();
            this.Hide();
            addClient.ShowDialog();
            this.Show();
            accounts.getListOfAccs();
        }

        private void DelAccbtn_Click(object sender, RoutedEventArgs e)
        {
            if (EnterAccNumber.Text.Equals(string.Empty)) { MessageBox.Show("Введите номер счёта", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
            if (MessageBox.Show("Вы уверены, что хотите объявить владельца счёта банкротом?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question).Equals(MessageBoxResult.Yes)) accounts.Remove(account);
            numchanged = true;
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
