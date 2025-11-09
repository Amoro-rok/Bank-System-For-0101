using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    public enum Status { открыт, закрыт, банкрот }

    internal class BankAccount
    {
        private int accountNumber { get; set; }
        private DateTime accountCreate { get; set; }
        private Client client { get; set; }
        private double money { get; set; }
        private int depositTerm { get; set; }
        private Status status { get; set; }

        private DateTime depositEnd()
        {
            return accountCreate.AddDays(depositTerm);
        }

        private void changeStatus()
        {
            if (money > 0) this.status = Status.открыт;
            else if (money == 0) this.status = Status.закрыт;
            else this.status = Status.банкрот;
        }

        public void AddMoney(double money)
        {
            if (money <= 0) { return; }
            this.money += money;
        }

        public void SubstractMoney(double money)
        {
            if (money <= 0 || this.money < money) return;
            this.money -= money;
        }

        public void Transfer(double amount, BankAccount Destination)
        {
            if (this.status != Status.открыт || Destination.status != Status.открыт)
            {
                return;
            }

            if (amount < this.money)
            {
                return;
            }

            if (this.client == Destination.client)
            {
                return;
            }


            this.money -= amount;
            Destination.money += amount;

            this.changeStatus();
            Destination.changeStatus();
        }

        public BankAccount()
        {
            accountNumber = 0;
            accountCreate = DateTime.MinValue;
            client = new Client();
            money = 0;
            depositTerm = 0;
            changeStatus();
        }

        public BankAccount(int accountNumber, DateTime accountCreate, string fullName, string passport, DateTime birthday, double money, int depositTerm)
        {
            this.accountNumber = accountNumber;
            this.accountCreate = accountCreate;
            this.client = new Client(fullName, passport, birthday);
            this.money = money;
            this.depositTerm = depositTerm;
            changeStatus();
        }
    }
}
