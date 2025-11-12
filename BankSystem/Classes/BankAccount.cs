using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    public enum Status { открыт, закрыт, банкрот }

    [Serializable]
    public class BankAccount
    {
        [DataMember]
        public int accountNumber { get; set; }
        [DataMember]
        public DateTime accountCreate { get; set; }
        [DataMember]
        public Client client { get; set; }
        [DataMember]
        public double money { get; set; }
        [DataMember]
        public int depositTerm { get; set; }
        [DataMember]
        public Status status { get; set; }

        private DateTime depositEnd()
        {
            return accountCreate.AddDays(depositTerm);
        }

        private void changeStatus()
        {
            if (DateTime.Now > depositEnd())
            {
                this.status = Status.закрыт;
            }
        }

        public bool AddMoney(double money)
        {
            changeStatus();
            if (this.status == Status.закрыт) return false;
            this.money += money;
            return true;
        }

        public bool SubstractMoney(double money)
        {
            changeStatus();
            if (this.status != Status.открыт || this.money < money) return false;
            this.money -= money;
            return true;
        }

        public bool ResetAccount()
        {
            if (this.status != Status.открыт) return false;
            this.money = 0;
            this.status = Status.закрыт;
            return true;
        }

        public bool BankruptAccount()
        {
            if (this.status != Status.открыт) return false;
            this.money = 0;
            this.status = Status.банкрот;
            return true;
        }


        public bool Transfer(double amount, BankAccount Destination)
        {
            changeStatus();
            Destination.changeStatus();
            if (this.status != Status.открыт || Destination.status != Status.открыт)
            {
                return false;
            }

            if (this.client == Destination.client || Destination.accountNumber == 0 || this.accountNumber == 0)
            {
                return false;
            }


            if (!this.SubstractMoney(amount)) return false;
            Destination.AddMoney(amount);

            this.changeStatus();
            Destination.changeStatus();
            return true;
        }

        public string OutAccount()
        {
            changeStatus();
            return $"Номер счёта: {this.accountNumber}\nДата открытия счёта: {this.accountCreate.ToShortDateString()}\n{this.client.OutClient()}\n" +
                $"Количество денег: {this.money}\nСрок вклада: {this.depositTerm}\nДата закрытия счёта: {depositEnd().ToShortDateString()}\n" +
                $"Счёт закроется через: {(int)(depositEnd()-DateTime.Now).TotalDays} дней\nСтатус счёта: {this.status}\n";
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
