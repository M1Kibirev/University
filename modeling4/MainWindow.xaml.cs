using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab4
{
    public partial class MainWindow : Window
    {
        private MonteCarlo MonteCarloSimulator;

        public MainWindow()
        {
            InitializeComponent();
            SizeTextBox.Text = "5";
            CountTextBox.Text = "10000";

            Loaded += delegate
            {
                MonteCarloSimulator = new(OutputListView);
            };
        }

        private void LaunchButton_Click(object sender, RoutedEventArgs e)
        {
            MonteCarloSimulator.SetIntervals(int.Parse(SizeTextBox.Text));
            MonteCarloSimulator.Generate(int.Parse(CountTextBox.Text));
        }
    }

    public class MonteCarlo
    {
        private List<(double, double)> _intervals;

        private ListView _listView;

        public MonteCarlo(ListView listView)
        {
            _intervals = [];
            _listView = listView;
        }

        public void SetIntervals(int size)
        {
            var right = 0.00;

            _intervals = [];

            for (var i = 0; i < size; i++)
            {
                _intervals.Add((right, right + ((1 - right) / 2)));
                right = right + ((1 - right) / 2);
                _listView.Items.Add($"Интервал №{i}: {_intervals[i]}");
            }
        }

        public void Generate(int countOfIteration)
        {
            var random = new Random();
            var end = new List<bool>();
            var result = new List<double>();

            for (var k = 0; k < _intervals.Count; k++)
            {
                end.Add(false);
                result.Add(0.00);
            }

            var current = 0.00;

            for (var i = 0; i < countOfIteration; i++)
            {
                current = random.NextDouble();

                for (var j = 0; j < _intervals.Count; j++)
                {
                    if (current > _intervals[j].Item1 && current < _intervals[j].Item2)
                    {
                        end[j] = true;
                        result[j] = current;
                    }
                }

                if (!end.Contains(false))
                    break;
            }

            for (var i = 0; i < result.Count; i++)
            {
                _listView.Items.Add($"Найдено совпадение на №{i}: {result[i]}");
            }
        }
    }
}