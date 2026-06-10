using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace VolumeCalculator
{
    public enum MeasureType  {m3, ml, l, ba};

    public class Volume
    {
        private double value;
        private MeasureType type;

        public Volume(double value, MeasureType type)
        {
            this.value = value;
            this.type = type;
        }

        // выводит значение в виде (1 m3, 2 ml, 3 l и 4 ba)
        public string Verbose()
        {
            string typeVerbose = "";
            switch (this.type)
            {
                case MeasureType.m3:
                    typeVerbose = "м.3";
                    break;
                case MeasureType.ml:
                    typeVerbose = "мл.";
                    break;
                case MeasureType.l:
                    typeVerbose = "л.";
                    break;
                case MeasureType.ba:
                    typeVerbose = "баррелей";
                    break;
            }
            return String.Format("{0} {1}", this.value, typeVerbose);
        }

        public static Volume operator +(Volume instance, double number)
        {
            // расчитываем новую значение
            var newValue = instance.value + number;
            // создаем новый экземпляр класса, с новый значением и типом как у меры, к которой число добавляем
            var volume = new Volume(newValue, instance.type);
            // возвращаем результат
            return volume;
        }

        // чтобы можно было добавлять число также слева
        public static Volume operator +(double number, Volume instance)
        {
            // вызываем с правильным порядком аргументов, то есть сначала длина потом число
            // для такого порядка мы определили оператор выше
            return instance + number;
        }

        // умножение
        public static Volume operator *(Volume instance, double number)
        {
            // мне лень по три строчки писать, поэтому я сокращаю код до одной строки
            return new Volume(instance.value * number, instance.type); ;
        }

        public static Volume operator *(double number, Volume instance)
        {
            return instance * number;
        }

        // вычитание
        public static Volume operator -(Volume instance, double number)
        {
            return new Volume(instance.value - number, instance.type); ;
        }

        public static Volume operator -(double number, Volume instance)
        {
            return instance - number;
        }

        // деление
        public static Volume operator /(Volume instance, double number)
        {
            return new Volume(instance.value / number, instance.type); ;
        }

        public static Volume operator /(double number, Volume instance)
        {
            return instance / number;
        }

        //новая функция, возвращает тип Length, по имени To, на вход подается тип newType
        public Volume To(MeasureType newType)
        {
            // по умолчанию новое значение совпадает со старым
            var newValue = this.value;
            // если текущий тип -- это метр
            if (this.type == MeasureType.m3)
            {
                // а теперь рассматриваем все другие ситуации
                switch (newType)
                {
                    // если конвертим в метр, то значение не меняем
                    case MeasureType.m3:
                        newValue = this.value;
                        break;
                    // если в мл.
                    case MeasureType.ml:
                        newValue = this.value * 1_000_000;
                        break;
                    // если в  л.
                    case MeasureType.l:
                        newValue = this.value * 1_000;
                        break;
                    // если в баррели
                    case MeasureType.ba:
                        newValue = this.value * 6.289822438312567;
                        break;
                }
            }
            else if (newType == MeasureType.m3) // если новый тип: метр
            {
                switch (this.type) // а тут уже старый тип проверяем
                {
                    case MeasureType.m3:
                        newValue = this.value;
                        break;
                    case MeasureType.ml:
                        newValue = this.value / 1_000_000; // кстати это то же код что и выше, только * заменили на /
                        break;
                    case MeasureType.l:
                        newValue = this.value / 1_000; // и тут * на /
                        break;
                    case MeasureType.ba:
                        newValue = this.value / 6.289822438312567; // и даже тут, просто * на /
                        break;
                }
            }
            else // то есть не в метр и не из метра
            {
                newValue = this.To(MeasureType.m3).To(newType).value;
                // в принципе можно сразу написать 
                // return this.To(MeasureType.m).To(newType);
                // но хорошем тоном считается наличие всего одного return в функции
            }
            return new Volume(newValue, newType);
        }

        // сложение двух длин  
        public static Volume operator +(Volume instance1, Volume instance2)
        {
            // то есть у текущей длине добавляем число 
            // полученное преобразованием значения второй длины в тип первой длины
            // так как у нас определен operator+(Length instance, double number)
            // то это сработает как ожидается
            return instance1 + instance2.To(instance1.type).value;
        }

        // вычитание двух длин
        public static Volume operator -(Volume instance1, Volume instance2)
        {
            // тут все тоже, только с минусом
            return instance1 - instance2.To(instance1.type).value;
        }
        public double Value => value;

    }
}