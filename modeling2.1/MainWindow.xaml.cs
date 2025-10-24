using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Wpf;

namespace lab2._1
{
    // Наименование заявки для вывода
    public static class RequestName
    {
        private static readonly Dictionary<RequestType, string> mTranslations = new()
        {
            { RequestType.CashOutput, "Снятие наличных" },
            { RequestType.CashInput, "Пополнение карты" },
            { RequestType.UtilityPayment, "Оплата коммунальных услуг" },
            { RequestType.CreditConsultation, "Консультация по кредитам" },
            { RequestType.AccountTransfer, "Перевод между счетами" },
            { RequestType.AccountState, "Запрос выписки по счету" },
            { RequestType.CreditRequest, "Заявка на ипотеку" },
            { RequestType.AccountOpening, "Открытие счета" },
            { RequestType.CurrencyExchange, "Операция обмена валюты" },
            { RequestType.AccountClosing, "Запрос на блокировку карты" }
        };

        public static string GetTranslation(RequestType requestType)
        {
            return mTranslations.TryGetValue(requestType, out var translation) ? translation : "Неизвестный запрос";
        }
    }

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        // Реализуем интерфейс INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;

        // Метод для уведомления об изменении свойства
        protected virtual void OnPropertyChanged()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }

        // Таймер для ProgressBar
        private readonly DispatcherTimer mProgressTimer;

        // Графики
        private PlotModel _generateModel = new();
        public PlotModel GenerateModel
        {
            get => _generateModel;
            set
            {
                _generateModel = value;
                OnPropertyChanged();
            }
        }

        private PlotModel _queueModel = new();
        public PlotModel QueueModel
        {
            get => _queueModel;
            set
            {
                _queueModel = value;
                OnPropertyChanged();
            }
        }

        private PlotModel _processedModel = new();
        public PlotModel ProcessedModel
        {
            get => _processedModel;
            set
            {
                _processedModel = value;
                OnPropertyChanged();
            }
        }

        private PlotModel _unprocessedModel = new();
        public PlotModel UnprocessedModel
        {
            get => _unprocessedModel;
            set
            {
                _unprocessedModel = value;
                OnPropertyChanged();
            }
        }

        private PlotModel _averageAgeModel = new();
        public PlotModel AverageAgeModel
        {
            get => _averageAgeModel;
            set
            {
                _averageAgeModel = value;
                OnPropertyChanged();
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            mDuration = [];
            mFrequency = [];
            mLoad = new(new double[10]);

            _ = int.TryParse(InputSpeed.Text, out int speed);

            mProgressTimer = new()
            {
                Interval = TimeSpan.FromMilliseconds(speed)
            };
            mProgressTimer.Tick += UpdateProgress;

            mGeneratorGraphicCounter = 360;
            mGeneratorGraphicValue = 0;

            mQueueGraphicData = [];
            mGeneratorGraphicData = [];
            mProcessedGraphicData = [];
            mUnprocessedGraphicData = [];
            mAverageAgeGraphicData = [];

            GenerateModel = CreateGraphic(mGeneratorGraphicData, OxyColor.FromArgb(255, 255, 0, 0));
            QueueModel = CreateGraphic(mQueueGraphicData, OxyColor.FromArgb(255, 0, 0, 255));
            ProcessedModel = CreateGraphic(mProcessedGraphicData, OxyColor.FromArgb(255, 0, 255, 0));
            UnprocessedModel = CreateGraphic(mUnprocessedGraphicData, OxyColor.FromArgb(255, 255, 165, 0));
            AverageAgeModel = CreateGraphic(mAverageAgeGraphicData, OxyColor.FromArgb(255, 128, 0, 128));
        }

        private void UpdateProgress(object? sender, EventArgs e)
        {
            int loadBar = mOperator != null ? mOperator.mShiftDuration : 0;
            ResultProgress.Value = (int)(loadBar / 36000.0 * 100);

            if (mOperator != null)
            {
                OutputAverageAge.Content = TimeSpan.FromSeconds(mOperator.mAverageAge).ToString(@"hh\:mm\:ss");
                OutputGenerateCount.Content = mOperator.mGenerateCount;
                OutputProcessed.Content = mOperator.mProcessedRequests.Count;
                OutputUnprocessed.Content = mOperator.mUnprocessedRequests.Count;
                OutputQueueStatus.Content = mOperator.mQueuesOfRequests.Sum(queue => queue.Count);

                OutputAbsoluteTime.Content = DateTime.Now.ToString("HH:mm:ss");
                OutputRelativeTime.Content = TimeSpan.FromSeconds(36000 + mOperator.mShiftDuration).ToString(@"hh\:mm\:ss");

                if (mGeneratorGraphicCounter != 0)
                {
                    mGeneratorGraphicCounter--;
                }
                else if (mGeneratorGraphicCounter == 0)
                {
                    mGeneratorGraphicData.Add(mOperator.mGenerateCount - mGeneratorGraphicValue);
                    mGeneratorGraphicValue = mOperator.mGenerateCount;
                    mGeneratorGraphicCounter = 360;
                }

                mQueueGraphicData.Add(mOperator.mQueuesOfRequests.Sum(queue => queue.Count));
                mProcessedGraphicData.Add(mOperator.mProcessedRequests.Count);
                mUnprocessedGraphicData.Add(mOperator.mUnprocessedRequests.Count);
                mAverageAgeGraphicData.Add((int)TimeSpan.FromSeconds(mOperator.mAverageAge).TotalSeconds);

                GenerateModel = CreateGraphic(mGeneratorGraphicData, OxyColor.FromArgb(255, 255, 0, 0));
                QueueModel = CreateGraphic(mQueueGraphicData, OxyColor.FromArgb(255, 0, 0, 255));
                ProcessedModel = CreateGraphic(mProcessedGraphicData, OxyColor.FromArgb(255, 0, 255, 0));
                UnprocessedModel = CreateGraphic(mUnprocessedGraphicData, OxyColor.FromArgb(255, 255, 165, 0));
                AverageAgeModel = CreateGraphic(mAverageAgeGraphicData, OxyColor.FromArgb(255, 128, 0, 128));
            }
        }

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

        private readonly Dictionary<RequestType, double> mDuration;
        private readonly Dictionary<RequestType, double> mFrequency;
        private readonly List<double> mLoad;

        private Generator? mGenerator;

        private Operator? mOperator;

        // Данные для графиков
        public List<int> mGeneratorGraphicData;
        public List<int> mQueueGraphicData;
        public List<int> mAverageAgeGraphicData;
        public List<int> mProcessedGraphicData;
        public List<int> mUnprocessedGraphicData;

        // Статистика генератора
        private int mGeneratorGraphicCounter;
        private int mGeneratorGraphicValue;

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            if (!IsTotalFrequencyValid() || !IsTotalLoadValid())
            {
                if (!IsTotalFrequencyValid())
                    FrequencyLabel.Foreground = Brushes.Red;
                if (!IsTotalLoadValid())
                    LoadLabel.Foreground = Brushes.Red;
            }
            else
            {
                mQueueGraphicData.Clear();
                mGeneratorGraphicData.Clear();
                mProcessedGraphicData.Clear();
                mUnprocessedGraphicData.Clear();
                mAverageAgeGraphicData.Clear();

                // Debug.WriteLine(DateTime.Now + " Кнопка нажата");

                FrequencyLabel.Foreground = Brushes.White;
                LoadLabel.Foreground = Brushes.White;

                // Получение значений для длительности заявок
                mDuration[RequestType.CashOutput] = double.TryParse(InputDuration1.Text, out double result1) ? result1 : 0;
                mDuration[RequestType.CashInput] = double.TryParse(InputDuration2.Text, out double result2) ? result2 : 0;
                mDuration[RequestType.UtilityPayment] = double.TryParse(InputDuration3.Text, out double result3) ? result3 : 0;
                mDuration[RequestType.CreditConsultation] = double.TryParse(InputDuration4.Text, out double result4) ? result4 : 0;
                mDuration[RequestType.AccountTransfer] = double.TryParse(InputDuration5.Text, out double result5) ? result5 : 0;
                mDuration[RequestType.AccountState] = double.TryParse(InputDuration6.Text, out double result6) ? result6 : 0;
                mDuration[RequestType.CreditRequest] = double.TryParse(InputDuration7.Text, out double result7) ? result7 : 0;
                mDuration[RequestType.AccountOpening] = double.TryParse(InputDuration8.Text, out double result8) ? result8 : 0;
                mDuration[RequestType.CurrencyExchange] = double.TryParse(InputDuration9.Text, out double result9) ? result9 : 0;
                mDuration[RequestType.AccountClosing] = double.TryParse(InputDuration10.Text, out double result10) ? result10 : 0;

                // Получение значений для частоты заявок
                mFrequency[RequestType.CashOutput] = double.TryParse(InputFrequency1.Text, out double freq1) ? freq1 : 0.0;
                mFrequency[RequestType.CashInput] = double.TryParse(InputFrequency2.Text, out double freq2) ? freq2 : 0.0;
                mFrequency[RequestType.UtilityPayment] = double.TryParse(InputFrequency3.Text, out double freq3) ? freq3 : 0.0;
                mFrequency[RequestType.CreditConsultation] = double.TryParse(InputFrequency4.Text, out double freq4) ? freq4 : 0.0;
                mFrequency[RequestType.AccountTransfer] = double.TryParse(InputFrequency5.Text, out double freq5) ? freq5 : 0.0;
                mFrequency[RequestType.AccountState] = double.TryParse(InputFrequency6.Text, out double freq6) ? freq6 : 0.0;
                mFrequency[RequestType.CreditRequest] = double.TryParse(InputFrequency7.Text, out double freq7) ? freq7 : 0.0;
                mFrequency[RequestType.AccountOpening] = double.TryParse(InputFrequency8.Text, out double freq8) ? freq8 : 0.0;
                mFrequency[RequestType.CurrencyExchange] = double.TryParse(InputFrequency9.Text, out double freq9) ? freq9 : 0.0;
                mFrequency[RequestType.AccountClosing] = double.TryParse(InputFrequency10.Text, out double freq10) ? freq10 : 0.0;

                // Создаем объект типа Generator
                mGenerator = new Generator(mFrequency, mDuration);

                // Получение значений для нагрузки системы
                mLoad[0] = double.TryParse(InputLoad1.Text, out double load1) ? load1 : 0.0;
                mLoad[1] = double.TryParse(InputLoad2.Text, out double load2) ? load2 : 0.0;
                mLoad[2] = double.TryParse(InputLoad3.Text, out double load3) ? load3 : 0.0;
                mLoad[3] = double.TryParse(InputLoad4.Text, out double load4) ? load4 : 0.0;
                mLoad[4] = double.TryParse(InputLoad5.Text, out double load5) ? load5 : 0.0;
                mLoad[5] = double.TryParse(InputLoad6.Text, out double load6) ? load6 : 0.0;
                mLoad[6] = double.TryParse(InputLoad7.Text, out double load7) ? load7 : 0.0;
                mLoad[7] = double.TryParse(InputLoad8.Text, out double load8) ? load8 : 0.0;
                mLoad[8] = double.TryParse(InputLoad8.Text, out double load9) ? load9 : 0.0;
                mLoad[9] = double.TryParse(InputLoad9.Text, out double load10) ? load10 : 0.0;

                // Количество процессоров
                _ = int.TryParse(InputProcessor.Text, out int procCount);

                // Режим работы очередей
                bool queueMode = InputOneQueue.IsChecked == true;

                // Размер очереди
                _ = int.TryParse(InputQueueSize.Text, out int queueSize);

                // Скорость моделирования
                _ = int.TryParse(InputSpeed.Text, out int speed);

                mOperator = new Operator(mGenerator, mLoad, procCount, queueMode, queueSize, speed);
                mOperator.Start();
                mProgressTimer.Start();
            }
        }

        // Вернуть сумму вероятностей
        private bool IsTotalFrequencyValid()
        {
            double total = 0.0;

            // Суммируем значения полей частоты
            if (double.TryParse(InputFrequency1.Text, out double freq1))
                total += freq1;

            if (double.TryParse(InputFrequency2.Text, out double freq2))
                total += freq2;

            if (double.TryParse(InputFrequency3.Text, out double freq3))
                total += freq3;

            if (double.TryParse(InputFrequency4.Text, out double freq4))
                total += freq4;

            if (double.TryParse(InputFrequency5.Text, out double freq5))
                total += freq5;

            if (double.TryParse(InputFrequency6.Text, out double freq6))
                total += freq6;

            if (double.TryParse(InputFrequency7.Text, out double freq7))
                total += freq7;

            if (double.TryParse(InputFrequency8.Text, out double freq8))
                total += freq8;

            if (double.TryParse(InputFrequency9.Text, out double freq9))
                total += freq9;

            if (double.TryParse(InputFrequency10.Text, out double freq10))
                total += freq10;

            // Сравниваем сумму с 1, учитывая небольшую погрешность
            return Math.Abs(total - 1.0) < 0.0001;
        }

        // Вернуть сумму нагрузки
        private bool IsTotalLoadValid()
        {
            double total = 0.0;

            // Суммируем значения полей частоты
            if (double.TryParse(InputLoad1.Text, out double load1))
                total += load1;

            if (double.TryParse(InputLoad2.Text, out double load2))
                total += load2;

            if (double.TryParse(InputLoad3.Text, out double load3))
                total += load3;

            if (double.TryParse(InputLoad4.Text, out double load4))
                total += load4;

            if (double.TryParse(InputLoad5.Text, out double load5))
                total += load5;

            if (double.TryParse(InputLoad6.Text, out double load6))
                total += load6;

            if (double.TryParse(InputLoad7.Text, out double load7))
                total += load7;

            if (double.TryParse(InputLoad8.Text, out double load8))
                total += load8;

            if (double.TryParse(InputLoad9.Text, out double load9))
                total += load9;

            if (double.TryParse(InputLoad10.Text, out double load10))
                total += load10;

            // Сравниваем сумму с 1, учитывая небольшую погрешность
            return Math.Abs(total - 1.0) < 0.0001;
        }

        private void Stop_Click(object sender, RoutedEventArgs e)
        {
            mOperator?.Stop();
        }
    }

    // Класс оператора
    public class Operator
    {
        // Тиковый таймер для генератора
        private readonly DispatcherTimer mGeneratorTimer;
        // Тиковый таймер для процессоров
        private readonly DispatcherTimer mProcessorsTimer;
        // Генератор заявок
        public Generator mGenerator;
        // Нагрузка системы
        public List<double> mLoad;
        // Процессоры
        public List<Processor> mProcessors;
        // Очередь заявок
        public List<ConcurrentQueue<Request>> mQueuesOfRequests;
        // Размер очереди
        private readonly int mQueueSize;
        // Хранилище необработанных заявок
        public List<Request> mUnprocessedRequests;
        // Хранилище обработанных заявок
        public List<Request> mProcessedRequests;

        // ----- Служебные переменные

        // Продолжительность смены в секундах
        public int mShiftDuration = 0;
        // Продолжительность часа в секундах
        private int mHourDuration = 0;
        // Индекс обращения к нагрузке системы
        private int mLoadIndex = 0;

        // ----- Статистические переменные

        // Количество сгенерированных заявок
        public int mGenerateCount = 0;
        // Среднее время ожидания в очереди
        public double mAverageAge = 0.0;

        // Рандомайзер для генерации заявки
        private readonly Random mRandomizer = new();

        public Operator(Generator generator, List<double> load, int procCount, bool queueMode, int queueSize, int simulationSpeed)
        {
            mGeneratorTimer = new()
            {
                Interval = TimeSpan.FromMilliseconds(simulationSpeed)
            };
            mGeneratorTimer.Tick += Generate;

            mProcessorsTimer = new()
            {
                Interval = TimeSpan.FromMilliseconds(simulationSpeed)
            };
            mProcessorsTimer.Tick += Operate;

            mGenerator = generator;
            mLoad = load;

            mProcessors = [];
            for (var i = 0; i < procCount; i++)
                mProcessors.Add(new Processor());

            if (queueMode)
                mQueuesOfRequests = [new ConcurrentQueue<Request>()];
            else
            {
                mQueuesOfRequests = [];
                for (var i = 0; i < mProcessors.Count; i++)
                    mQueuesOfRequests.Add(new ConcurrentQueue<Request>());
            }

            mQueueSize = queueSize;

            mUnprocessedRequests = [];
            mProcessedRequests = [];
        }

        private void Generate(object? sender, EventArgs e)
        {
            // Debug.WriteLine(DateTime.Now + " + [Generate]");

            mShiftDuration += 10;
            mHourDuration += 10;

            // Debug.WriteLine(DateTime.Now + " --- --- --- [mShiftDuration] = " + mShiftDuration);

            if (mShiftDuration == 36000)
            {
                this.Stop();
            }
            if (mHourDuration == 3600)
            {
                mLoadIndex += mLoadIndex < 9 ? 1 : 0;
                mHourDuration = 0;
            }

            double chance = mRandomizer.NextDouble();
            if (chance <= mLoad[mLoadIndex])
            {
                Request request = mGenerator.Generate();
                mGenerateCount++;
                var smallestQueue = mQueuesOfRequests.OrderBy(q => q.Count).FirstOrDefault();

                smallestQueue ??= mQueuesOfRequests.FirstOrDefault();

                if (smallestQueue?.Count < mQueueSize)
                    smallestQueue.Enqueue(request);
                else
                    mUnprocessedRequests.Add(request);
            }

            // Debug.WriteLine(DateTime.Now + " - [Generate]");
        }

        public void Operate(object? sender, EventArgs e)
        {
            // Debug.WriteLine(DateTime.Now + " + [Operate]");

            // Обработчики обрабатывают заявки
            for (var i = 0; i < mProcessors.Count; i++)
            {
                if (mProcessors[i].mIsFree)
                {
                    if (mProcessors[i].mIsEnd)
                    {
                        Request? processedRequest = mProcessors[i].Get();
                        if (processedRequest != null)
                            mProcessedRequests.Add(processedRequest);
                    }

                    Request? request;
                    if (mQueuesOfRequests.Count == 1)
                        mQueuesOfRequests[0].TryDequeue(out request);
                    else
                        mQueuesOfRequests[i].TryDequeue(out request);

                    if (request != null)
                    {
                        mAverageAge += request.mAge;
                        mAverageAge /= mAverageAge != 0.0 ? 2 : 1;

                        mProcessors[i].Set(request);
                    }
                }
                else
                    mProcessors[i].Process();
            }

            // Возраст заявок в очереди увеличивается
            foreach (var queue in mQueuesOfRequests)
                if (!queue.IsEmpty)
                    foreach (var request in queue)
                        request.mAge += 10;

            // Debug.WriteLine(DateTime.Now + " - [Operate]");
        }

        public void Start()
        {
            // Debug.WriteLine(DateTime.Now + " Симуляция началась");
            mShiftDuration = 0;
            mHourDuration = 0;
            mLoadIndex = 0;
            mGeneratorTimer.Start();
            mProcessorsTimer.Start();
        }

        public void Stop()
        {
            mGeneratorTimer.Stop();
            mProcessorsTimer.Stop();

            // Debug.WriteLine(DateTime.Now + " Симуляция закончилась");
        }
    }

    // Класс обработчика
    public class Processor
    {
        public Request? mCurrentRequest;
        public Request? mLastRequest;
        public double mCurrentDuration;
        public bool mIsFree = true;
        public bool mIsEnd = false;

        public void Set(Request request)
        {
            // Debug.WriteLine(DateTime.Now + " Заявка получена");

            mIsFree = false;
            mCurrentRequest = request;
            mCurrentDuration = (double)request.mDuration;
        }

        public Request? Get()
        {
            if (mLastRequest != null)
            {
                Request outRequest = new(mLastRequest.mRequestType, mLastRequest.mDuration);
                mLastRequest = null;
                mCurrentDuration = 0.0;
                mIsEnd = false;

                // Debug.WriteLine(DateTime.Now + " Заявка обработана");

                return outRequest;
            }
            return null;
        }

        public void Process()
        {
            if (mCurrentRequest != null)
            {
                // Debug.WriteLine(DateTime.Now + " Заявка в обработке: " + mCurrentDuration);
                mCurrentDuration -= 0.10;
                if (Math.Abs(mCurrentDuration) < 0.00001)
                {
                    mIsFree = true;
                    mIsEnd = true;
                    mLastRequest = mCurrentRequest;
                    mCurrentRequest = null;
                    mCurrentDuration = 0.0;
                }
            }
        }
    }

    // Тип заявки
    public enum RequestType
    {
        CashOutput,
        CashInput,
        UtilityPayment,
        CreditConsultation,
        AccountTransfer,
        AccountState,
        CreditRequest,
        AccountOpening,
        CurrencyExchange,
        AccountClosing,
    }

    // Заявка
    public class Request(RequestType requestType, double duration)
    {
        public double mDuration = duration;
        public RequestType mRequestType = requestType;
        public double mAge = 0;
    }

    // Генератор заявок
    public class Generator(Dictionary<RequestType, double> frequency, Dictionary<RequestType, double> duration)
    {
        private readonly Dictionary<RequestType, double> mFrequency = frequency;
        private readonly Dictionary<RequestType, double> mDuration = duration;
        private readonly Random mRandomizer = new();

        // Генерация заявок с помощью кумулятивной вероятности
        public Request Generate()
        {
            double randomValue = mRandomizer.NextDouble();
            double cumulative = 0.0;

            foreach (var item in mFrequency)
            {
                cumulative += item.Value;
                if (randomValue < cumulative)
                {
                    RequestType selectedType = item.Key;
                    double duration = mDuration.TryGetValue(selectedType, out double result) ? (double)result : 0;

                    // Debug.WriteLine(DateTime.Now + " Заявка сгенерирована");

                    return new Request(selectedType, duration);
                }
            }

            return new Request(RequestType.CashInput, mDuration[RequestType.CashInput]);
        }
    }
}