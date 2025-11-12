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
    /// Логика взаимодействия для AddClient.xaml
    /// </summary>
    public partial class AddClient : Window
    {
        List<BankAccount> accounts;

        public AddClient()
        {
            InitializeComponent();

            getListOfAccs();
        }

        private void Registerbtn_Click(object sender, RoutedEventArgs e)
        {
            foreach (UIElement item in Input.Children)
            {
                if (item is TextBox && (item as TextBox).Text.Equals(string.Empty))
                {
                    MessageBox.Show("Все поля должны быть заполнены.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (item is DatePicker && (item as DatePicker).SelectedDate.Value.Equals(null))
                {
                    MessageBox.Show("Все поля должны быть заполнены.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;

                }
            }

            if (FindAcc(Convert.ToInt32(EnterAccNumber.Text)) != null)
            {
                MessageBox.Show("Счёт с таким номером уже существует.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (EnterAccBday.SelectedDate.Value >= DateTime.Now.AddYears(-14))
            {
                MessageBox.Show("Клиент должен быть старше 14 лет.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите добавить счёт?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question).Equals(MessageBoxResult.Yes))
                accounts.Add(new BankAccount(Convert.ToInt32(EnterAccNumber.Text), EnterAccDate.SelectedDate.Value, EnterAccName.Text, Convert.ToInt32(EnterAccPass.Text), 
                EnterAccBday.SelectedDate.Value, Convert.ToDouble(EnterAccMoney.Text), Convert.ToInt32(EnterAccDepTerm.Text)));
            MessageBox.Show($"Пользователь успешно добавлен!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
            Save();
            View.SysAdmin sysAdmin = new View.SysAdmin();
            sysAdmin.Show();
            this.Close();
        }

        private void getListOfAccs()
        {
            DataContractJsonSerializer jsonFormatter = new DataContractJsonSerializer(typeof(List<BankAccount>));
            FileStream fs = new FileStream(Environment.CurrentDirectory + @"\clients.json", FileMode.Open);
            accounts = (List<BankAccount>)jsonFormatter.ReadObject(fs);
            fs.Close();
        }

        private BankAccount FindAcc(int id)
        {
            BankAccount acc = accounts.FirstOrDefault(p => p.accountNumber == id);
            return acc;
        }

        private void Save()
        {
            DataContractJsonSerializer jsonFormatter = new DataContractJsonSerializer(typeof(List<BankAccount>));
            FileStream fs = new FileStream(Environment.CurrentDirectory + @"\clients.json", FileMode.Create);
            jsonFormatter.WriteObject(fs, accounts);
            fs.Close();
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

        private void nameinpt(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[А-Яа-яA-Za-z\- ]+$");
        }

        private void namekdwn(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.V && Keyboard.Modifiers == ModifierKeys.Control)
            {
                string clipboardText = Clipboard.GetText();
                if (!Regex.IsMatch(clipboardText, @"^[А-Яа-яA-Za-z\- ]+$"))
                    e.Handled = true;
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            View.SysAdmin sysAdmin = new View.SysAdmin();
            sysAdmin.Show();
            this.Close();
        }
    }
}
