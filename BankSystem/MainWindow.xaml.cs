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

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            App.Current.Shutdown();
        }

        private void Client_btn_Click(object sender, RoutedEventArgs e)
        {
            View.ClientWindow clientWindow = new View.ClientWindow();
            this.Hide();
            clientWindow.ShowDialog();
            this.Show();
        }

        private void Employee_btn_Click(object sender, RoutedEventArgs e)
        {
            View.Autorization autorization = new View.Autorization("employee");
            this.Hide();
            autorization.ShowDialog();
            this.Show();
        }

        private void SysAdmin_btn_Click(object sender, RoutedEventArgs e)
        {
            View.Autorization autorization = new View.Autorization("sysadmin");
            this.Hide();
            autorization.ShowDialog();
            this.Show();
        }
    }
}
