using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VolumeCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // список значений
            var measureItems = new string[]
            {
                "м.3",
                "мл.",
                "л.",
                "баррелей",
            };

            // привязываем списки значений к каждому комбобоксу
            cmbFirstType.DataSource = new List<string>(measureItems);
            cmbSecondType.DataSource = new List<string>(measureItems);
            cmbResultType.DataSource = new List<string>(measureItems);
        }

        private MeasureType GetMeasureType(ComboBox comboBox)
        {
            MeasureType measureType;
            switch (comboBox.Text)
            {
                case "м.3":
                    measureType = MeasureType.m3;
                    break;
                case "мл.":
                    measureType = MeasureType.ml;
                    break;
                case "л.":
                    measureType = MeasureType.l;
                    break;
                case "баррелей":
                    measureType = MeasureType.ba;
                    break;
                default:
                    measureType = MeasureType.m3;
                    break;
            }
            return measureType;
        }

        private void Calculate()
        {
            try
            {
                // считает значения с полей для ввода и сконвертили в числа
                var firstValue = double.Parse(txtFirst.Text);
                var secondValue = double.Parse(txtSecond.Text);

                MeasureType firstType = GetMeasureType(cmbFirstType);
                MeasureType secondType = GetMeasureType(cmbSecondType);
                MeasureType resultType = GetMeasureType(cmbResultType);

                // на основании значе
                var firstVolume = new Volume(firstValue, firstType);
                var secondVolume = new Volume(secondValue, secondType);

                // заводим неинициализированную переменную под объем
                Volume sumVolume;

                // смотрим что выбрали
                switch (cmbOperation.Text)
                {
                    case "+":
                        // если плюсик выбрали, то складываем
                        sumVolume = firstVolume + secondVolume;
                        break;
                    case "-":
                        // если минус, то вычитаем
                        sumVolume = firstVolume - secondVolume;
                        break;
                    default:
                        // а если что-то другое, то просто 0 выводим,
                        // такое маловероятно, но надо указать иначе не скомпилируется
                        sumVolume = new Volume(0, MeasureType.m3);
                        break;
                }

                txtResult.Text = sumVolume.To(resultType).Verbose();
            }
            catch (FormatException)
            {
                // если тип преобразовать не смогли
            }
        }
        private void txtFirst_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void txtSecond_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void cmbOperation_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void cmbFirstType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void cmbSecondType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void cmbResultType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }
    }
}
