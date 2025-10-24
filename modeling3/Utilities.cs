using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;

namespace lab3
{
    internal class Utilities
    {
        // Сгенерировать список из нулевых значений
        public static List<double> GenerateNullList(int size)
        {
            var values = new List<double>();

            for (var i = 0; i < size; i++)
                values.Add(0.0);

            return values;
        }

        // Сгенерировать случайные вероятности
        public static List<double> GenerateRandomProbabilityList(int size)
        {
            var random = new Random();
            var values = new List<double>();

            double total = 0;
            for (int i = 0; i < size; i++)
            {
                double value = random.NextDouble();
                values.Add(value);
                total += value;
            }

            for (int i = 0; i < size; i++)
            {
                values[i] = Math.Round(values[i] / total, 3);
            }

            return values;
        }

        // Заполнить таблицу значениями матрицы
        public static void SetDataInGrid(DataGrid grid, List<List<double>> data)
        {
            grid.Columns.Clear();

            var size = data.Max(x => x.Count);

            for (var i = 0; i < size; i++)
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = $"P(i,{i + 1})",
                    Binding = new Binding($"[{i}]") });

            grid.ItemsSource = data;
        }

        // Заполнить таблицу значениями вектора
        public static void SetDataInGrid(DataGrid grid, List<double> data)
        {
            grid.Columns.Clear();

            grid.Columns.Add(new DataGridTextColumn
            {
                Header = "P(t,i)",
                Binding = new Binding(".")
            });

            ObservableCollection<double> probabilities = new(data);

            grid.ItemsSource = probabilities;
        }
    }
}
