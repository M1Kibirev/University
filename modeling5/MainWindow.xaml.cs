using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot;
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
using OxyPlot.Wpf;
using System.Security.RightsManagement;
using System.Windows.Threading;
using System.Diagnostics;
using System.ComponentModel;

namespace lab5
{
    public enum ModelType
    {
        VolterraLotka,
        VerhulstPier
    }

    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        // Реализуем интерфейс INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;

        // Метод для уведомления об изменении свойства
        protected virtual void OnPropertyChanged()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }

        private PlotModel _dynamicModel = new()
        {
            Title = "Динамика роста населения"
        };

        public PlotModel DynamicModel
        {
            get { return _dynamicModel; }
            set
            {
                _dynamicModel = value;
                OnPropertyChanged();
            }
        }

        private PlotModel _workerModel = new()
        {
            Title = "Доходное обеспечение"
        };

        public PlotModel WorkerModel
        {
            get { return _workerModel; }
            set
            {
                _workerModel = value;
                OnPropertyChanged();
            }
        }

        private PlotModel _pensionModel = new()
        {
            Title = "Пенсионное обеспечение"
        };

        public PlotModel PensionModel
        {
            get { return _pensionModel; }
            set
            {
                _pensionModel = value;
                OnPropertyChanged();
            }
        }

        private PlotModel _childModel = new()
        {
            Title = "Обеспечение детей"
        };

        public PlotModel ChildModel
        {
            get { return _childModel; }
            set
            {
                _childModel = value;
                OnPropertyChanged();
            }
        }

        PopulitySimulator? _populitySimulator;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            _populitySimulator = new(this);
            _populitySimulator.Start();
        }

        // Данные для графиков
        public List<long> mDynamicGraphicData = [];
        public List<long> mWorkerGraphicData = [];
        public List<long> mChildGraphicData = [];
        public List<long> mPensionerGraphicData = [];

        public class PopulitySimulator
        {
            private MainWindow _mainWindow;

            private DispatcherTimer _timer;

            private long _populityCount;
            private long _workableCount;
            private long _pensionerCount;
            private long _childCount;

            private double[] _ageDistribution;

            private double _genderDistribution;

            private long _workerSalary;
            private long _pensionSpending;
            private long _childSpending;

            private ModelType _modelType;

            private double _taxSize;

            private double _deathRate;
            private double _birthRate;

            public PopulitySimulator(MainWindow mainWindow)
            {
                _mainWindow = mainWindow;

                // Инициализация значений системы
                _populityCount = long.Parse(_mainWindow.PopulationSizeTextBox.Text);

                _childCount = (long)(_populityCount *
                    (
                    _mainWindow.Population0_10Slider.Value +
                    _mainWindow.Population10_20Slider.Value
                    ) / 100);

                _workableCount = (long)(_populityCount *
                    (
                    _mainWindow.Population20_30Slider.Value +
                    _mainWindow.Population30_40Slider.Value +
                    _mainWindow.Population40_50Slider.Value +
                    _mainWindow.Population50_60Slider.Value
                    ) / 100);

                _pensionerCount = (long)(_populityCount *
                    (
                    _mainWindow.Population60_70Slider.Value +
                    _mainWindow.Population70_80Slider.Value +
                    _mainWindow.Population80_90Slider.Value +
                    _mainWindow.Population90PlusSlider.Value
                    ) / 100);

                _genderDistribution = (int)_mainWindow.GenderSlider.Value;

                _workerSalary = long.Parse(_mainWindow.AverageSalaryTextBox.Text);
                _childSpending = long.Parse(_mainWindow.ChildTextBox.Text);
                _pensionSpending = long.Parse(_mainWindow.PensionTextBox.Text);

                _taxSize = double.Parse(_mainWindow.TaxTextBox.Text);

                _deathRate = double.Parse(_mainWindow.DeathRateTextBox.Text);
                _birthRate = double.Parse(_mainWindow.BirthRateTextBox.Text);

                _timer = new();
                _timer.Interval = TimeSpan.FromSeconds(1);
                _timer.Tick += Update;
            }

            private void Update(object? sender, EventArgs e)
            {
                if (_modelType == ModelType.VolterraLotka)
                {
                    UpdateVolterraLotka();
                }
                else if (_modelType == ModelType.VerhulstPier)
                {
                    UpdateVerhulstPier();
                }
            }

            private void UpdateVolterraLotka()
            {
                _genderDistribution = (int)_mainWindow.GenderSlider.Value;

                _workerSalary = long.Parse(_mainWindow.AverageSalaryTextBox.Text);
                _childSpending = long.Parse(_mainWindow.ChildTextBox.Text);
                _pensionSpending = long.Parse(_mainWindow.PensionTextBox.Text);

                _taxSize = double.Parse(_mainWindow.TaxTextBox.Text);

                _deathRate = double.Parse(_mainWindow.DeathRateTextBox.Text);
                _birthRate = double.Parse(_mainWindow.BirthRateTextBox.Text);

                // Вычисление изменения численности
                double growthRate = (_birthRate * (_genderDistribution / 100) - _deathRate) / 12;
                double change = _populityCount * growthRate;
                long lastPopulity = _populityCount;
                _populityCount = _populityCount + (int)change;

                _childCount = (int)(_populityCount *
                    (
                    _mainWindow.Population0_10Slider.Value +
                    _mainWindow.Population10_20Slider.Value
                    ) / 100);

                _workableCount = (int)(_populityCount *
                    (
                    _mainWindow.Population20_30Slider.Value +
                    _mainWindow.Population30_40Slider.Value +
                    _mainWindow.Population40_50Slider.Value +
                    _mainWindow.Population50_60Slider.Value
                    ) / 100);

                _pensionerCount = (int)(_populityCount *
                    (
                    _mainWindow.Population60_70Slider.Value +
                    _mainWindow.Population70_80Slider.Value +
                    _mainWindow.Population80_90Slider.Value +
                    _mainWindow.Population90PlusSlider.Value
                    ) / 100);

                _mainWindow.PopulitySizeLabel.Content = _populityCount;
                _mainWindow.WorkableSizeLabel.Content = _workableCount;
                _mainWindow.ChildSizeLabel.Content = _childCount;
                _mainWindow.PensionerSizeLabel.Content = _pensionerCount;

                var pensSalary = (long)(_workerSalary * _workableCount * _taxSize / _pensionerCount);

                if (pensSalary < _pensionSpending)
                    _mainWindow.PensionStatusLabel.Foreground = Brushes.Red;
                else
                    _mainWindow.PensionStatusLabel.Foreground = Brushes.Green;

                var childSalary = (long)(_workerSalary * (1 - _taxSize) * _workableCount / _childCount);

                if (childSalary < _childSpending)
                    _mainWindow.ChildStatusLabel.Foreground = Brushes.Red;
                else
                    _mainWindow.ChildStatusLabel.Foreground = Brushes.Green;

                _mainWindow.DynamicSizeLabel.Content = _populityCount - lastPopulity;

                _mainWindow.PensionStatusLabel.Content = pensSalary;
                _mainWindow.ChildStatusLabel.Content = childSalary;

                _mainWindow.FemalePopulityLabel.Content = (int)(_genderDistribution / 100 * _populityCount);
                _mainWindow.MalePopulityLabel.Content = (int)(_populityCount - (_genderDistribution / 100 * _populityCount));

                _mainWindow.mDynamicGraphicData.Add(_populityCount);
                _mainWindow.mWorkerGraphicData.Add((long)(_workerSalary * (1 - _taxSize)));
                _mainWindow.mChildGraphicData.Add(childSalary);
                _mainWindow.mPensionerGraphicData.Add(pensSalary);

                _mainWindow.DynamicModel = CreateGraphic("Динамика населения", _mainWindow.mDynamicGraphicData, OxyColor.FromArgb(255, 255, 0, 0));
                _mainWindow.WorkerModel = CreateGraphic("Доходность граждан", _mainWindow.mWorkerGraphicData, OxyColor.FromArgb(255, 0, 0, 255));
                _mainWindow.ChildModel = CreateGraphic("Обеспечение детей", _mainWindow.mChildGraphicData, OxyColor.FromArgb(255, 0, 255, 0));
                _mainWindow.PensionModel = CreateGraphic("Пенсионное обеспечение", _mainWindow.mPensionerGraphicData, OxyColor.FromArgb(255, 128, 0, 128));

                _mainWindow.DynamicGraphic.InvalidatePlot(true);
                _mainWindow.WorkerGraphic.InvalidatePlot(true);
                _mainWindow.ChildGraphic.InvalidatePlot(true);
                _mainWindow.PensionGraphic.InvalidatePlot(true);
            }

            private static PlotModel CreateGraphic(string title, List<long> values, OxyColor color)
            {
                var plotModel = new PlotModel()
                {
                    Title = title,
                };

                var series = new LineSeries { Color = color };

                for (int i = 0; i < values.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, values[i]));
                }

                plotModel.Series.Add(series);
                return plotModel;
            }

            private void UpdateVerhulstPier()
            {
                _genderDistribution = (int)_mainWindow.GenderSlider.Value;

                _workerSalary = long.Parse(_mainWindow.AverageSalaryTextBox.Text);
                _childSpending = long.Parse(_mainWindow.ChildTextBox.Text);
                _pensionSpending = long.Parse(_mainWindow.PensionTextBox.Text);

                _taxSize = double.Parse(_mainWindow.TaxTextBox.Text);

                _deathRate = double.Parse(_mainWindow.DeathRateTextBox.Text);
                _birthRate = double.Parse(_mainWindow.BirthRateTextBox.Text);

                double carryingCapacity = 100000000;

                // Вычисление изменения численности
                double growthRate = _birthRate * _genderDistribution / 100 / 12;
                double limitationFactor = 1 - (_populityCount / carryingCapacity);
                double change = _populityCount * growthRate * limitationFactor;

                // Обновление численности населения
                long lastPopulity = _populityCount;
                _populityCount = _populityCount + (int)change;

                _childCount = (int)(_populityCount *
                    (
                    _mainWindow.Population0_10Slider.Value +
                    _mainWindow.Population10_20Slider.Value
                    ) / 100);

                _workableCount = (int)(_populityCount *
                    (
                    _mainWindow.Population20_30Slider.Value +
                    _mainWindow.Population30_40Slider.Value +
                    _mainWindow.Population40_50Slider.Value +
                    _mainWindow.Population50_60Slider.Value
                    ) / 100);

                _pensionerCount = (int)(_populityCount *
                    (
                    _mainWindow.Population60_70Slider.Value +
                    _mainWindow.Population70_80Slider.Value +
                    _mainWindow.Population80_90Slider.Value +
                    _mainWindow.Population90PlusSlider.Value
                    ) / 100);

                _mainWindow.PopulitySizeLabel.Content = _populityCount;
                _mainWindow.WorkableSizeLabel.Content = _workableCount;
                _mainWindow.ChildSizeLabel.Content = _childCount;
                _mainWindow.PensionerSizeLabel.Content = _pensionerCount;

                var pensSalary = (long)(_workerSalary * _workableCount * _taxSize / _pensionerCount);

                if (pensSalary < _pensionSpending)
                    _mainWindow.PensionStatusLabel.Foreground = Brushes.Red;
                else
                    _mainWindow.PensionStatusLabel.Foreground = Brushes.Green;

                var childSalary = (long)(_workerSalary * (1 - _taxSize) * _workableCount / _childCount);

                if (childSalary < _childSpending)
                    _mainWindow.ChildStatusLabel.Foreground = Brushes.Red;
                else
                    _mainWindow.ChildStatusLabel.Foreground = Brushes.Green;

                _mainWindow.DynamicSizeLabel.Content = _populityCount - lastPopulity;

                _mainWindow.PensionStatusLabel.Content = pensSalary;
                _mainWindow.ChildStatusLabel.Content = childSalary;

                _mainWindow.FemalePopulityLabel.Content = (int)(_genderDistribution / 100 * _populityCount);
                _mainWindow.MalePopulityLabel.Content = (int)(_populityCount - (_genderDistribution / 100 * _populityCount));

                _mainWindow.mDynamicGraphicData.Add(_populityCount);
                _mainWindow.mWorkerGraphicData.Add((long)(_workerSalary * (1 - _taxSize)));
                _mainWindow.mChildGraphicData.Add(childSalary);
                _mainWindow.mPensionerGraphicData.Add(pensSalary);

                _mainWindow.DynamicModel = CreateGraphic("Динамика населения", _mainWindow.mDynamicGraphicData, OxyColor.FromArgb(255, 255, 0, 0));
                _mainWindow.WorkerModel = CreateGraphic("Доходность граждан", _mainWindow.mWorkerGraphicData, OxyColor.FromArgb(255, 0, 0, 255));
                _mainWindow.ChildModel = CreateGraphic("Обеспечение детей", _mainWindow.mChildGraphicData, OxyColor.FromArgb(255, 0, 255, 0));
                _mainWindow.PensionModel = CreateGraphic("Пенсионное обеспечение", _mainWindow.mPensionerGraphicData, OxyColor.FromArgb(255, 128, 0, 128));
            }

            public void Start() => _timer.Start();

            public void Stop() => _timer.Stop();
        }

        // ----- ----- ----- ----- ----- -----

        // -----
        // -----
        // -----
        // -----
        // -----

        // ----- ----- ----- ----- ----- ----- Обработка элементов окна

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            PopulitySizeLabel.Content = "";
            WorkableSizeLabel.Content = "";
            ChildSizeLabel.Content = "";
            PensionerSizeLabel.Content = "";

            PensionStatusLabel.Content = "";
            ChildStatusLabel.Content = "";

            DynamicSizeLabel.Content = "";

            FemalePopulityLabel.Content = "";
            MalePopulityLabel.Content = "";

            _populitySimulator?.Stop();
            _populitySimulator = null;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Collapse_Click(object sender, RoutedEventArgs e)
        {
            Window window = Window.GetWindow(this);
            if (window != null)
            {
                window.WindowState = WindowState.Minimized;
            }
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            double totalValue = 0;

            Slider[] sliders = [
                Population0_10Slider,
                Population10_20Slider,
                Population20_30Slider,
                Population30_40Slider,
                Population40_50Slider,
                Population50_60Slider,
                Population60_70Slider,
                Population70_80Slider,
                Population80_90Slider,
                Population90PlusSlider
                ];

            foreach (Slider slider in sliders)
            {
                if (slider != null && slider.Value > 0)
                {
                    totalValue += slider.Value;
                }
            }

            while (totalValue > 100)
            {
                foreach (Slider slider in sliders)
                {
                    if (slider.Value > 0)
                    {
                        slider.Value--;
                        totalValue--;
                        if (totalValue == 100)
                            break;
                    }
                }
            }
        }

        private void Progressive_Click(object sender, RoutedEventArgs e)
        {
            Population0_10Slider.Value = 0;
            Population10_20Slider.Value = 0;
            Population20_30Slider.Value = 0;
            Population30_40Slider.Value = 0;
            Population40_50Slider.Value = 0;
            Population50_60Slider.Value = 0;
            Population60_70Slider.Value = 0;
            Population70_80Slider.Value = 0;
            Population80_90Slider.Value = 0;
            Population90PlusSlider.Value = 0;

            Population0_10Slider.Value = 20;
            Population10_20Slider.Value = 18;
            Population20_30Slider.Value = 16;
            Population30_40Slider.Value = 14;
            Population40_50Slider.Value = 10;
            Population50_60Slider.Value = 8;
            Population60_70Slider.Value = 6;
            Population70_80Slider.Value = 4;
            Population80_90Slider.Value = 2;
            Population90PlusSlider.Value = 2;
        }

        private void Stationary_Click(object sender, RoutedEventArgs e)
        {
            Population0_10Slider.Value = 0;
            Population10_20Slider.Value = 0;
            Population20_30Slider.Value = 0;
            Population30_40Slider.Value = 0;
            Population40_50Slider.Value = 0;
            Population50_60Slider.Value = 0;
            Population60_70Slider.Value = 0;
            Population70_80Slider.Value = 0;
            Population80_90Slider.Value = 0;
            Population90PlusSlider.Value = 0;

            Population0_10Slider.Value = 12;
            Population10_20Slider.Value = 12;
            Population20_30Slider.Value = 12;
            Population30_40Slider.Value = 12;
            Population40_50Slider.Value = 12;
            Population50_60Slider.Value = 12;
            Population60_70Slider.Value = 10;
            Population70_80Slider.Value = 8;
            Population80_90Slider.Value = 6;
            Population90PlusSlider.Value = 4;
        }

        private void Regressive_Click(object sender, RoutedEventArgs e)
        {
            Population0_10Slider.Value = 0;
            Population10_20Slider.Value = 0;
            Population20_30Slider.Value = 0;
            Population30_40Slider.Value = 0;
            Population40_50Slider.Value = 0;
            Population50_60Slider.Value = 0;
            Population60_70Slider.Value = 0;
            Population70_80Slider.Value = 0;
            Population80_90Slider.Value = 0;
            Population90PlusSlider.Value = 0;

            Population0_10Slider.Value = 5;
            Population10_20Slider.Value = 6;
            Population20_30Slider.Value = 9;
            Population30_40Slider.Value = 10;
            Population40_50Slider.Value = 13;
            Population50_60Slider.Value = 15;
            Population60_70Slider.Value = 17;
            Population70_80Slider.Value = 15;
            Population80_90Slider.Value = 7;
            Population90PlusSlider.Value = 3;
        }
    }
}