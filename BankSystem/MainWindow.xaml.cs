using System;
using System.Collections.Generic;
using System.Linq;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.IO;

namespace BankSystem
{
    public partial class MainWindow : Window
    {
        private List<BankAccount> accounts = new List<BankAccount>() { new BankAccount(), new BankAccount() };

        public MainWindow()
        {
            InitializeComponent();
            ListAddClients.Items.Add("Клиент 1");
            ListAddClients.Items.Add("Клиент 2");
            ListSubClients.Items.Add("Клиент 1");
            ListSubClients.Items.Add("Клиент 2");
            ListTransferClients.Items.Add("От Клиента 1 Клиенту 2");
            ListTransferClients.Items.Add("От Клиента 2 Клиенту 1");
            ListResetClients.Items.Add("Клиент 1");
            ListResetClients.Items.Add("Клиент 2");
            ListBankruptClients.Items.Add("Клиент 1");
            ListBankruptClients.Items.Add("Клиент 2");

            EnterAccountCreateDate.SelectedDate = DateTime.Now;
        }

        private void CreateClient_Click(object sender, RoutedEventArgs e)
        {
            foreach (UIElement item in InputPanel.Children)
            {
                if (item is TextBox textBox)
                {
                    if (textBox.Text.Equals(string.Empty))
                    {
                        MessageBox.Show("Все поля должны быть заполнены.", Title = "Ошибка", MessageBoxButton.OK);
                        return;
                    }
                }

                if (item is DatePicker datePicker)
                {
                    if (datePicker.SelectedDate == null)
                    {
                        MessageBox.Show("Все поля должны быть заполнены.", Title = "Ошибка", MessageBoxButton.OK);
                        return;
                    }

                }
            }

            if (EnterBirthday.SelectedDate > DateTime.Now.AddYears(-14))
            {
                MessageBox.Show("Введите корректную дату рождения. Клиент должен быть старше 14.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }

            try
            {
                int accNum = Convert.ToInt32(EnterAccountNumber.Text);
                string passNum = EnterPassportNumber.Text;
                string fName = EnterFullName.Text;
                DateTime bday = (DateTime)EnterBirthday.SelectedDate;
                DateTime createDate = (DateTime)EnterAccountCreateDate.SelectedDate;
                double moneyAmount = Convert.ToDouble(EnterMoneyAmount.Text);
                int depTerm = Convert.ToInt32(EnterDepositTerm.Text);

                switch ((sender as Button).Tag)
                {
                    case "CC1":
                        if (accNum == accounts[1].accountNumber)
                        {
                            MessageBox.Show("Счёт с таким номером уже сущетствует.", Title = "Ошибка", MessageBoxButton.OK);
                            return;
                        }
                        accounts[0] = new BankAccount(accNum, createDate, fName, passNum, bday, moneyAmount, depTerm);
                        break;

                    case "CC2":
                        if (accNum == accounts[0].accountNumber)
                        {
                            MessageBox.Show("Счёт с таким номером уже сущетствует.", Title = "Ошибка", MessageBoxButton.OK);
                            return;
                        }
                        accounts[1] = new BankAccount(accNum, createDate, fName, passNum, bday, moneyAmount, depTerm);
                        break;
                }
            }
            catch (System.FormatException)
            {
                MessageBox.Show("Введите корректные данные.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
        }

        private void ShowClient_Click(object sender, RoutedEventArgs e)
        {
            switch ((sender as Button).Tag)
            {
                case "SC1":
                    Output1.Text = "Клиент 1:\n" + accounts[0].OutAccount();
                    break;
                case "SC2":
                    Output2.Text = "Клиент 2:\n" + accounts[1].OutAccount();
                    break;
            }
        }

        private void AddMoney_Click(object sender, RoutedEventArgs e)
        {
            if (ListAddClients.SelectedItem is null)
            {
                MessageBox.Show("Выберите клиента.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            if (EnterClientAdd.Text.Equals(string.Empty))
            {
                MessageBox.Show("Введите количество денег.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            switch (ListAddClients.SelectedItem as string)
            {
                case "Клиент 1":
                    if (!accounts[0].AddMoney(Convert.ToDouble(EnterClientAdd.Text)))
                    {
                        MessageBox.Show("Ошибка пополнения.", Title = "Ошибка", MessageBoxButton.OK);
                        return;
                    }
                    break;
                case "Клиент 2":
                    if (!accounts[1].AddMoney(Convert.ToDouble(EnterClientAdd.Text)))
                    {
                        MessageBox.Show("Ошибка пополнения.", Title = "Ошибка", MessageBoxButton.OK);
                        return;
                    }
                    break;
            }
        }

        private void SubMoney_Click(object sender, RoutedEventArgs e)
        {
            if (ListSubClients.SelectedItem is null)
            {
                MessageBox.Show("Выберите клиента.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            if (EnterClientSub.Text.Equals(string.Empty))
            {
                MessageBox.Show("Введите количество денег.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            switch (ListSubClients.SelectedItem as string)
            {
                case "Клиент 1":
                    if (!accounts[0].SubstractMoney(Convert.ToDouble(EnterClientSub.Text)))
                    {
                        MessageBox.Show("Ошибка снятия.", Title = "Ошибка", MessageBoxButton.OK);
                    }
                    break;
                case "Клиент 2":
                    if (!accounts[1].SubstractMoney(Convert.ToDouble(EnterClientSub.Text)))
                    {
                        MessageBox.Show("Ошибка снятия.", Title = "Ошибка", MessageBoxButton.OK);
                    }
                    break;
            }
        }

        private void TransferMoney_Click(object sender, RoutedEventArgs e)
        {
            if (ListTransferClients.SelectedItem is null)
            {
                MessageBox.Show("Выберите клиента.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            if (EnterClientTransfer.Text.Equals(string.Empty))
            {
                MessageBox.Show("Введите количество денег.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            switch (ListTransferClients.SelectedItem as string)
            {
                case "От Клиента 1 Клиенту 2":
                    if (!accounts[0].Transfer(Convert.ToDouble(EnterClientTransfer.Text), accounts[1]))
                    {
                        MessageBox.Show("Ошибка перевода.", Title = "Ошибка", MessageBoxButton.OK);
                        return;
                    }
                    break;
                case "От Клиента 2 Клиенту 1":
                    if (accounts[1].Transfer(Convert.ToDouble(EnterClientTransfer.Text), accounts[0]))
                    {
                        MessageBox.Show("Ошибка перевода.", Title = "Ошибка", MessageBoxButton.OK);
                        return;
                    }
                    break;
            }
        }

        private void ResetAcc_Click(object sender, RoutedEventArgs e)
        {
            if (ListResetClients.SelectedItem is null)
            {
                MessageBox.Show("Выберите клиента.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            switch (ListResetClients.SelectedItem as string)
            {
                case "Клиент 1":
                    if (!accounts[0].ResetAccount())
                    {
                        MessageBox.Show("Ошибка процедуры.", Title = "Ошибка", MessageBoxButton.OK);
                        return;
                    }
                    break;
                case "Клиент 2":
                    if (!accounts[1].ResetAccount())
                    {
                        MessageBox.Show("Ошибк процедуры.", Title = "Ошибка", MessageBoxButton.OK);
                        return;
                    }
                    break;
            }
        }

        private void BankruptAcc_Click(object sender, RoutedEventArgs e)
        {
            if (ListBankruptClients.SelectedItem is null)
            {
                MessageBox.Show("Выберите клиента.", Title = "Ошибка", MessageBoxButton.OK);
                return;
            }
            switch (ListBankruptClients.SelectedItem as string)
            {
                case "Клиент 1":
                    if (!accounts[0].BankruptAccount())
                    {
                        MessageBox.Show("Ошибка процедуры.", Title = "Ошибка", MessageBoxButton.OK);
                        return;
                    }
                    break;
                case "Клиент 2":
                    if (!accounts[1].BankruptAccount())
                    {
                        MessageBox.Show("Ошибка процедуры.", Title = "Ошибка", MessageBoxButton.OK);
                        return;
                    }
                    break;
            }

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

        private void LoadClients_Click(object sender, RoutedEventArgs e)
        {
            DataContractJsonSerializer jsonFormatter = new DataContractJsonSerializer(typeof(List<BankAccount>));
            FileStream fs = new FileStream("clients.json", FileMode.Open);
            accounts = (List<BankAccount>)jsonFormatter.ReadObject(fs);
            fs.Close();
        }

        private void SaveClients_Click(object sender, RoutedEventArgs e)
        {
            DataContractJsonSerializer jsonFormatter = new DataContractJsonSerializer(typeof(List<BankAccount>));
            FileStream fs = new FileStream("clients.json", FileMode.Create);
            jsonFormatter.WriteObject(fs, accounts);
            fs.Close();
        }
    }
}
