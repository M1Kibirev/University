using MathNet.Numerics.LinearAlgebra;
using OxyPlot;
using OxyPlot.Series;
using System.ComponentModel;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;

namespace lab3
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        // Реализуем интерфейс INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;

        // Метод для уведомления об изменении свойства
        protected virtual void OnPropertyChanged()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }

        private List<List<double>> _transitionMatrix;

        private List<double> _transitionVector;

        private DispatcherTimer _timer;

        private int _currentState;

        private Random _random;

        private int _timePoint = 0;

        private int _stepPoint = 0;

        private PlotModel _plotModel = new();
        
        public PlotModel Model
        {
            get => _plotModel;
            set
            {
                _plotModel = value;
                OnPropertyChanged();
            }
        }

        private List<int> _statesData = [];

        private static PlotModel CreateGraphic(List<int> values, OxyColor color)
        {
            var plotModel = new PlotModel();
            var series = new LineSeries { Color = color };

            for (int i = 0; i < values.Count; i++)
            {
                series.Points.Add(new DataPoint(i, values[i]));
            }

            plotModel.Series.Add(series);
            return plotModel;
        }

        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;

            _timer = new DispatcherTimer();
            _timer.Tick += Update;

            _random = new Random();

            wInput.Text = "6";
            wSteps.Text = "10";
            wSpeed.Text = "500";

            _transitionMatrix = [];
            _transitionVector = [];

            wRandomMatrix.IsChecked = true;

            wMatrix.CanUserAddRows = false;
            wMatrix.CanUserDeleteRows = false;
            wMatrix.CanUserResizeRows = false;
            wMatrix.CanUserSortColumns = false;
            wMatrix.AutoGenerateColumns = false;

            Model = CreateGraphic(_statesData, OxyColor.FromArgb(255, 255, 0, 0));

            wOutput.Items.Add("Добро пожаловать в программу демонстрации работы цепей Маркова!");
        }

        private void CreateMatrix_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(wInput.Text, out var countOfStates) && countOfStates > 0)
            {
                // ----- ----- ----- ----- ----- Генерация матрицы переходных вероятностей

                _transitionMatrix = [];

                for (var column = 0; column < countOfStates; column++)
                {
                    if (wRandomMatrix.IsChecked == false)
                        _transitionMatrix.Add(Utilities.GenerateNullList(countOfStates));
                    else
                        _transitionMatrix.Add(Utilities.GenerateRandomProbabilityList(countOfStates));
                }

                if (wRandomMatrix.IsChecked == false)
                    wOutput.Items.Add($"Сгенерирована пустая матрица переходных вероятностей размерности: {countOfStates}");
                else
                    wOutput.Items.Add($"Сгенерирована случайная матрица переходных вероятностей размерности: {countOfStates}");

                if (wNull.IsChecked == true && wRandomMatrix.IsChecked == true)
                {
                    var random = new Random();
                    var number = random.Next(0, countOfStates - 1);
                    
                    for (var i = 0; i < countOfStates; i++)
                    {
                        _transitionMatrix[number][i] = 0.0;
                    }

                    wOutput.Items.Add($"Сгенерировано конечное состояние под номером: {number}");
                }

                Utilities.SetDataInGrid(wMatrix, _transitionMatrix);

                // ----- ----- ----- ----- ----- Генерация вектора распределения вероятностей

                _transitionVector = [];

                for (var column = 0; column < countOfStates; column++)
                {
                    if (wRandomMatrix.IsChecked == false)
                        _transitionVector = Utilities.GenerateNullList(countOfStates);
                    else
                        _transitionVector = Utilities.GenerateRandomProbabilityList(countOfStates);
                }

                if (wRandomMatrix.IsChecked == false)
                    wOutput.Items.Add($"Сгенерирован пустой вектор распределения вероятностей размерности: {countOfStates}");
                else
                    wOutput.Items.Add($"Сгенерирован случайный вектор распределения вероятностей размерности: {countOfStates}");

                Utilities.SetDataInGrid(wVector, _transitionVector);
            }
            else
            {
                MessageBox.Show("Введите корректную размерность (n > 0)", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool _isRunning = false;

        private void Launch_Click(object sender, RoutedEventArgs e)
        {
            if (_isRunning)
            {
                _isRunning = false;
                _timer.Stop();
                wLaunch.Content = "Запустить";
            }
            else
            {
                _timer.Interval = TimeSpan.FromMilliseconds(int.Parse(wSpeed.Text));
                _isRunning = true;
                _timer.Start();
                wLaunch.Content = "Остановить";
            }
        }

        private void Update(object? sender, EventArgs e)
        {
            if (_stepPoint < int.Parse(wSteps.Text))
            {
                _stepPoint++;

                var newProbabilities = new List<double>(new double[_transitionVector.Count]);

                for (var i = 0; i < _transitionMatrix.Count; i++)
                {
                    for (var j = 0; j < _transitionMatrix[i].Count; j++)
                    {
                        newProbabilities[j] += _transitionVector[i] * _transitionMatrix[i][j];
                    }
                }

                _transitionVector = newProbabilities;

                var cumulativeProbability = 0.0;
                var randomValue = _random.NextDouble();

                for (var i = 0; i < _transitionVector.Count; i++)
                {
                    cumulativeProbability += _transitionVector[i];
                    if (randomValue <= cumulativeProbability)
                    {
                        _currentState = i;
                        break;
                    }
                }

                wOutput.Items.Add($"({_timePoint}, {_currentState})");
                _timePoint++;
                _statesData.Add(_currentState);

                Model = CreateGraphic(_statesData, OxyColor.FromArgb(255, 255, 0, 0));
            }
            else
            {
                _isRunning = false;
                _timer.Stop();
                wLaunch.Content = "Запустить";
                _stepPoint = 0;
            }
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            _transitionMatrix.Clear();
            _transitionVector.Clear();

            wVector.ItemsSource = null;
            wMatrix.ItemsSource = null;

            _statesData.Clear();

            _currentState = 0;

            if (_isRunning)
            {
                _timer.Stop();
                _isRunning = false;
                wLaunch.Content = "Запустить";
            }

            Model = CreateGraphic(_statesData, OxyColor.FromArgb(255, 255, 0, 0));
        }
    }
}