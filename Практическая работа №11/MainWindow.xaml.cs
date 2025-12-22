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

namespace Практическая_работа__11
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string s1 = "2+3 223 2223";
            string s2 = "aa aba abba abbba abbbba abbbbba";

            string pattern1 = @"\b2\+3\b";
            string pattern2 = @"ab{2,4}a";

            var matches1 = Regex.Matches(s1, pattern1);
            var matches2 = Regex.Matches(s2, pattern2);

            Output.Text = "=== Задача 1 ===\n";
            Output.Text += "Строка: " + s1 + "\n";
            Output.Text += "Совпадения: ";

            foreach (Match m in matches1) Output.Text += m.Value + " ";

            Output.Text += "\n\n=== Задача 2 ===\n";
            Output.Text += "Строка: " + s2 + "\n";
            Output.Text += "Совпадения: ";

            foreach (Match m in matches2) Output.Text += m.Value + " ";





        }
    }
}
