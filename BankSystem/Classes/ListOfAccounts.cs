using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BankSystem.Classes
{
    internal class ListOfAccounts
    {
        public List<BankAccount> accounts;


        public void getListOfAccs()
        {
            DataContractJsonSerializer jsonFormatter = new DataContractJsonSerializer(typeof(List<BankAccount>));
            FileStream fs = new FileStream(Environment.CurrentDirectory + @"\clients.json", FileMode.Open);
            this.accounts = (List<BankAccount>)jsonFormatter.ReadObject(fs);
            fs.Close();
        }

        public BankAccount FindAcc(int id)
        {
            BankAccount acc = this.accounts.FirstOrDefault(p => p.accountNumber == id);
            if (acc == null) { MessageBox.Show("Неверный номер счёта.", "Ошибка", MessageBoxButton.OK); return null; }
            return acc;
        }

        public void Add(int accnum, DateTime acccreate, string name, string pass, DateTime bday, double mon, int dt)
        {
            this.accounts.Add(new BankAccount(accnum, acccreate, name, pass, bday, mon, dt));
        }

        public void Remove(BankAccount acc)
        {
            this.accounts.Remove(acc);
        }

        public void Save()
        {
            DataContractJsonSerializer jsonFormatter = new DataContractJsonSerializer(typeof(List<BankAccount>));
            FileStream fs = new FileStream(Environment.CurrentDirectory + @"\clients.json", FileMode.Create);
            jsonFormatter.WriteObject(fs, this.accounts);
            fs.Close();
        }

        public ListOfAccounts()
        {
            getListOfAccs();
        }
    }
}
