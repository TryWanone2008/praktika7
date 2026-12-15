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

namespace praktika7
{
    /// <summary>
    /// Логика взаимодействия для DigitWindow.xaml
    /// </summary>
    public partial class DigitWindow : Window
    {
        public DigitWindow()
        {
            InitializeComponent();
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            int number;

            if (!int.TryParse(tbNumber.Text, out number))
            {
                MessageBox.Show("Введите число!");
                return;
            }

            number = Math.Abs(number);

            if (number < 10 || number > 100)
            {
                MessageBox.Show("Введите двузначное число!");
                return;
            }

            int first = number / 10;
            int second = number % 10;

            if (first == 8 || second == 8)
                tbResult.Text = "Цифра 8 присутствует!";
            else
                tbResult.Text = "Цифра 8 отсутствует!";
        }
    }
}