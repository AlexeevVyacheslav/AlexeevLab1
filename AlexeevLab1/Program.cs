using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlexeevLab1
{
    class Program
    {
        public static void Main()
        {
            Box b = new Box();
            b.Hight = 2;   // задаем значение для свойства Hight 
            b.Width = 3;  // задаем значение для свойства Width
            b.Length = 5;  // задаем значение для свойства Length
            b.Show();
            double v = b.Volume();
            Console.WriteLine($"Объём = {v}.");
            Console.ReadKey();
        }
    }

    class Box
    {
        // поля
        private double hight;
        private double width;
        private double length;

        // свойства – доступ к полям класса
        public double Hight //  доступ к полю hight
        {
            get
            {
                return hight;
            }
            set
            {
                if (value > 0) hight = value;
            }
        }
        public double Width //  доступ к полю width
        {
            get
            {
                return width;
            }
            set
            {  // в переменной value хранится задаваемое значение
                if (value > 0) width = value;
            }
        }
        public double Length //  доступ к полю length
        {
            get
            {
                return length;
            }
            set
            {  // в переменной value хранится задаваемое значение
                if (value > 0) length = value;
            }
        }
        // конструкторы
        public Box()   // конструктор без параметров
        {
            Hight = 0;
            Width = 0;
            Length = 0;
        }

        public Box(double a, double b, double c)
        {
            Hight = a;
            Width = b;
            Length = c;
        }

        // вычислительные методы
        public double Volume()  // расчет объёма
        {
            double Volume = hight * width * length;
            return Volume;
        }
        public void Show()  // показать свойства коробки
        {
            Console.WriteLine($"Высота = {Hight}, ширина = {Width}, длина = {Length}");
            return;
        }
    }
}
