using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    [Serializable]
    public class Client
    {
        [DataMember]
        public string fullName { get; set; }
        [DataMember]
        public string passport { get; set; }
        [DataMember]
        public DateTime birthday { get; set; }


        public string OutClient()
        {
            return $"ФИО клиента: {this.fullName}\nНомер паспорта: {this.passport}\nДата рождения: {this.birthday.ToShortDateString()}";
        }

        public Client()
        {
            fullName = string.Empty;
            passport = string.Empty;
            birthday = DateTime.MinValue;
        }

        public Client(string fullName, string passport, DateTime birthday)
        {
            this.fullName = fullName;
            this.passport = passport;
            this.birthday = birthday;
        }
    }
}
