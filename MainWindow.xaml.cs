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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace praktika7
{
    /// <summary>
    /// Главное окно программы
    /// </summary>
    public partial class MainWindow : Window
    {
        // наш автомобиль
        Avtomobil Shtuka = new Avtomobil("Toyota", "Camry", 2028, 90000, "белый");

        /// <summary>
        /// Конструктор окна, сразу показываем информацию
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            Pokazat("Автомобиль создан.");
        }

        /// <summary>
        /// Выводит сообщение и текущую информацию об автомобиле
        /// </summary>
        void Pokazat(string Peremennaya)
        {
            TbVyvod.Text = Peremennaya + "\n\n" + Shtuka.TekushcheeSostoyanie();
        }

        /// <summary>
        /// Кнопка "Текущее состояние"
        /// </summary>
        private void BtnSostoyanie_Click(object sender, RoutedEventArgs e)
        {
            Pokazat("Текущее состояние:");
        }

        /// <summary>
        /// Кнопка "Езда"
        /// </summary>
        private void BtnEzda_Click(object sender, RoutedEventArgs e)
        {
            double Peremennaya;

            if (double.TryParse(TbProbeg.Text, out Peremennaya) == false || Peremennaya < 0)
            {
                MessageBox.Show("Введите пробег числом, не меньше нуля!");
                return;
            }

            string Vesch = Shtuka.Ezda(Peremennaya);
            Pokazat(Vesch);
        }

        /// <summary>
        /// Кнопка "Покраска"
        /// </summary>
        private void BtnPokraska_Click(object sender, RoutedEventArgs e)
        {
            if (TbCvet.Text == "")
            {
                MessageBox.Show("Введите новый цвет!");
                return;
            }

            string Peremennaya = Shtuka.Pokraska(TbCvet.Text);
            Pokazat(Peremennaya);
        }

        /// <summary>
        /// Кнопка "Обслуживание"
        /// </summary>
        private void BtnObsluzhivanie_Click(object sender, RoutedEventArgs e)
        {
            double Peremennaya;

            if (double.TryParse(TbProbeg.Text, out Peremennaya) == false || Peremennaya < 0)
            {
                MessageBox.Show("Введите пробег числом, не меньше нуля!");
                return;
            }

            string Vesch = Shtuka.Obsluzhivanie(Peremennaya);
            Pokazat(Vesch);
        }

        /// <summary>
        /// Кнопка "Мойка"
        /// </summary>
        private void BtnMoyka_Click(object sender, RoutedEventArgs e)
        {
            string Peremennaya = Shtuka.Moyka();
            Pokazat(Peremennaya);
        }

        /// <summary>
        /// Кнопка "Перезагрузка"
        /// </summary>
        private void BtnPerezagruzka_Click(object sender, RoutedEventArgs e)
        {
            string Peremennaya = Shtuka.Perezagruzka();
            Pokazat(Peremennaya);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DigitWindow digitWindow = new DigitWindow();
            digitWindow.Show();
        }
    }
}