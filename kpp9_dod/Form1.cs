using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kpp9_dod
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Створюємо "контейнер" - букет на 5 квіток
            FlowerBouquet мійБукет = new FlowerBouquet(5);

            // 2. Створюємо декілька екземплярів квітів
            Flower квітка1 = new Flower("Троянда", "Гран-прі", "Червоний");
            Flower квітка2 = new Flower("Лілія", "Марлен", "Білий");
            Flower квітка3 = new Flower("Тюльпан", "Стронг Голд", "Жовтий");

            // Створимо "неправильну" квітку, якої немає у списку дозволених
            Flower квітка4 = new Flower("Ромашка", "Польова", "Білий");

            // Ще одна правильна квітка
            Flower квітка5 = new Flower("Хризантема", "Анастасія", "Зелений");

            // 3. Накопичуємо інформацію про хід роботи програми у змінній sMessage
            string sMessage = "Результати додавання квітів у букет:\n";

            // 4. Додаємо квіти в букет за допомогою індексатора
            // Після кожної операції перевіряємо код помилки

            мійБукет[0] = квітка1; // Правильне додавання
            if (мійБукет.ErrorCode > 0)
                sMessage += $"Помилка при додаванні '{квітка1.Name}': {мійБукет.GetErrorMessage()}\n";
            else
                sMessage += $"Квітка '{квітка1.Name}' успішно додана на позицію 1.\n";

            мійБукет[1] = квітка2; // Правильне додавання
            if (мійБукет.ErrorCode > 0)
                sMessage += $"Помилка при додаванні '{квітка2.Name}': {мійБукет.GetErrorMessage()}\n";
            else
                sMessage += $"Квітка '{квітка2.Name}' успішно додана на позицію 2.\n";

            мійБукет[2] = квітка4; // Неправильний тип квітки
            if (мійБукет.ErrorCode > 0)
                sMessage += $"Помилка при додаванні '{квітка4.Name}': {мійБукет.GetErrorMessage()}\n";
            else
                sMessage += $"Квітка '{квітка4.Name}' успішно додана на позицію 3.\n";

            мійБукет[3] = квітка5; // Правильне додавання
            if (мійБукет.ErrorCode > 0)
                sMessage += $"Помилка при додаванні '{квітка5.Name}': {мійБукет.GetErrorMessage()}\n";
            else
                sMessage += $"Квітка '{квітка5.Name}' успішно додана на позицію 4.\n";

            мійБукет[5] = квітка3; // Помилка: індекс за межами масиву (букет на 5 квіток має індекси 0-4)
            if (мійБукет.ErrorCode > 0)
                sMessage += $"Помилка при додаванні '{квітка3.Name}': {мійБукет.GetErrorMessage()}\n";
            else
                sMessage += $"Квітка '{квітка3.Name}' успішно додана на позицію 6.\n";

            // 5. Виводимо лог операцій у першу мітку
            label1.Text = sMessage;

            // 6. Формуємо фінальний склад букета і виводимо у другу мітку
            string bouquetContent = "Вміст букета:\n";
            for (int i = 0; i < мійБукет.Capacity; i++)
            {
                // Використовуємо індексатор для отримання даних
                Flower f = мійБукет[i];
                if (f != null)
                {
                    bouquetContent += (i + 1) + ". " + f.ToString() + "\n";
                }
            }
            label2.Text = bouquetContent;
        }
    }

    public class Flower
    {
        public string Name { get; set; }  // Назва квітки (Троянда, Лілія)
        public string Sort { get; set; }  // Сорт (Гран-прі)
        public string Color { get; set; } // Колір

        public Flower(string name, string sort, string color)
        {
            Name = name;
            Sort = sort;
            Color = color;
        }

        // Перевизначений метод для гарного текстового представлення об'єкта
        public override string ToString()
        {
            return $"Квітка: {Name}, Сорт: {Sort}, Колір: {Color}";
        }
    }

    public class FlowerBouquet
    {
        private Flower[] flowers; // Масив для зберігання квітів
        private string[] validFlowerTypes; // Список "дозволених" квітів

        public int Capacity { get; private set; } // Ємність букета (розмір масиву)
        public int ErrorCode { get; private set; } // Код помилки: 0 - все добре, 1 - невірний індекс, 2 - невірний тип квітки

        public FlowerBouquet(int size)
        {
            Capacity = size;
            flowers = new Flower[size];
            // Ініціалізуємо список квітів, які можна додавати в букет
            validFlowerTypes = new string[] { "Троянда", "Лілія", "Тюльпан", "Хризантема", "Гвоздика" };
        }

        public Flower this[int index]
        {
            get
            {
                if (index >= 0 && index < Capacity)
                {
                    ErrorCode = 0;
                    return flowers[index];
                }
                ErrorCode = 1; // Невірний індекс
                return null;
            }
            set
            {
                // Перевірка 1: Чи входить індекс у допустимі межі
                if (index < 0 || index >= Capacity)
                {
                    ErrorCode = 1; // Невірний індекс
                    return;
                }

                // Перевірка 2: Чи є такий тип квітки у нашому списку дозволених
                if (!validFlowerTypes.Contains(value.Name))
                {
                    ErrorCode = 2; // Невірний тип квітки
                    return;
                }

                // Якщо всі перевірки пройдено
                flowers[index] = value;
                ErrorCode = 0; // Операція успішна
            }
        }

        // Допоміжний метод для отримання тексту помилки
        public string GetErrorMessage()
        {
            switch (ErrorCode)
            {
                case 1: return "Неправильний індекс. Спроба доступу за межами букета.";
                case 2: return "Такого типу квітки немає в нашому магазині.";
                default: return "Невідома помилка.";
            }
        }
    }
}
