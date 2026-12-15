using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika7
{

    public class Avtomobil
    {
        public string Marka { get; set; }
        public string Model { get; set; }
        public int GodVypuska { get; set; }
        public double Probeg { get; set; }
        public string Cvet { get; set; }
        public double Sostoyanie { get; set; }

        /// <summary>
        /// Конструктор, задаёт начальные значения автомобиля
        /// </summary>
        public Avtomobil(string Peremennaya, string Shtuka, int God, double Probeg1, string Cvet1)
        {
            Marka = Peremennaya;
            Model = Shtuka;
            GodVypuska = God;
            Probeg = Probeg1;
            Cvet = Cvet1;
            Sostoyanie = 100;
        }

        /// <summary>
        /// Текущее состояние - выводит всю информацию по автомобилю
        /// </summary>
        public string TekushcheeSostoyanie()
        {
            string Peremennaya = "Марка: " + Marka + "\n";
            Peremennaya = Peremennaya + "Модель: " + Model + "\n";
            Peremennaya = Peremennaya + "Год выпуска: " + GodVypuska + "\n";
            Peremennaya = Peremennaya + "Пробег: " + Math.Round(Probeg, 1) + " км\n";
            Peremennaya = Peremennaya + "Цвет: " + Cvet + "\n";
            Peremennaya = Peremennaya + "Состояние: " + Math.Round(Sostoyanie, 1) + " %";
            return Peremennaya;
        }

        /// <summary>
        /// Езда - увеличивает пробег, если пробег больше 100 тыс. км, то год выпуска +1
        /// </summary>
        public string Ezda(double Peremennaya)
        {
            Probeg = Probeg + Peremennaya;

            if (Probeg > 100000)
            {
                GodVypuska = GodVypuska + 1;
                return "Проехали " + Peremennaya + " км. Пробег больше 100 тыс. км, год выпуска +1";
            }

            return "Проехали " + Peremennaya + " км.";
        }

        /// <summary>
        /// Покраска - новый цвет, пробег меньше на 1%, марка становится "Авто"
        /// </summary>
        public string Pokraska(string Peremennaya)
        {
            Cvet = Peremennaya;
            Probeg = Probeg - Probeg * 0.01;
            Marka = "Авто";
            return "Автомобиль покрасили в цвет: " + Peremennaya;
        }

        /// <summary>
        /// Перезагрузка - заводские настройки
        /// </summary>
        public string Perezagruzka()
        {
            Marka = "Авто";
            Model = "седан";
            GodVypuska = 2023;
            Probeg = 0;
            Cvet = "серебристый";
            Sostoyanie = 100;
            return "Установлены заводские настройки.";
        }

        /// <summary>
        /// Обслуживание - пробег растёт, состояние падает на 0,5%, после 150 тыс. км нужен капремонт
        /// </summary>
        public string Obsluzhivanie(double Peremennaya)
        {
            Probeg = Probeg + Peremennaya;
            Sostoyanie = Sostoyanie - 0.5;

            if (Sostoyanie < 0)
            {
                Sostoyanie = 0;
            }

            if (Probeg > 150000)
            {
                return "Пробег больше 150 тыс. км, автомобиль требует капитального ремонта!";
            }

            return "Обслуживание выполнено.";
        }

        /// <summary>
        /// Мойка - пробег меньше на 100 км, состояние лучше на 5%
        /// </summary>
        public string Moyka()
        {
            Probeg = Probeg - 100;

            if (Probeg < 0)
            {
                Probeg = 0;
            }

            Sostoyanie = Sostoyanie + 5;

            if (Sostoyanie > 100)
            {
                Sostoyanie = 100;
            }

            return "Автомобиль помыли.";
        }
    }
}