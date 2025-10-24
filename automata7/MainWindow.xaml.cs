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


namespace automata7
{
    // Тип заявки
    public enum RequestType
    {
        CashOutput, CashInput, UtilityPayment, CreditConsultation, AccountTransfer,
        AccountState, CreditRequest, AccountOpening, CurrencyExchange, AccountClosing
    }

    // Состояние заявки
    public enum RequestStatus
    {
        Created, InQueue, InProcessing, Processed, Unprocessed
    }

    // Класс конечного автомата
    public class FSM
    {
        private Action? mState;
        public FSM() => mState = null;
        public void Set(Action? state) => mState = state;
        public void Update() => mState?.Invoke();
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

        // Частота генерации заявок
        private readonly Dictionary<RequestType, double> mFrequencyValues = [];
        // Длительность генерируемых зявок
        private readonly Dictionary<RequestType, double> mDurationValues = [];
        // Нагрузка генерации на интервал времени
        private readonly List<double> mLoadValues = new(new double[10]);

        // Количество обработчиков
        private int mRequestHandlerCount;
        // Размер очереди/-ей
        private int mRequestQueueSize;
        // Режим работы очередей
        private bool mIsSingleQueueMode;
        // Скорость моделирования
        private int mSimulationSpeed;

        // Тиковый таймер системы
        private DispatcherTimer mTimer;

        // СМО
        private QueuingSystem mQueuingSystem;

        // Конструктор окна
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            // Получение значений для длительности заявок
            mDurationValues[RequestType.CashOutput] = double.TryParse(InputDuration1.Text, out double result1) ? result1 : 0;
            mDurationValues[RequestType.CashInput] = double.TryParse(InputDuration2.Text, out double result2) ? result2 : 0;
            mDurationValues[RequestType.UtilityPayment] = double.TryParse(InputDuration3.Text, out double result3) ? result3 : 0;
            mDurationValues[RequestType.CreditConsultation] = double.TryParse(InputDuration4.Text, out double result4) ? result4 : 0;
            mDurationValues[RequestType.AccountTransfer] = double.TryParse(InputDuration5.Text, out double result5) ? result5 : 0;
            mDurationValues[RequestType.AccountState] = double.TryParse(InputDuration6.Text, out double result6) ? result6 : 0;
            mDurationValues[RequestType.CreditRequest] = double.TryParse(InputDuration7.Text, out double result7) ? result7 : 0;
            mDurationValues[RequestType.AccountOpening] = double.TryParse(InputDuration8.Text, out double result8) ? result8 : 0;
            mDurationValues[RequestType.CurrencyExchange] = double.TryParse(InputDuration9.Text, out double result9) ? result9 : 0;
            mDurationValues[RequestType.AccountClosing] = double.TryParse(InputDuration10.Text, out double result10) ? result10 : 0;

            // Получение значений для частоты заявок
            mFrequencyValues[RequestType.CashOutput] = double.TryParse(InputFrequency1.Text, out double freq1) ? freq1 : 0.0;
            mFrequencyValues[RequestType.CashInput] = double.TryParse(InputFrequency2.Text, out double freq2) ? freq2 : 0.0;
            mFrequencyValues[RequestType.UtilityPayment] = double.TryParse(InputFrequency3.Text, out double freq3) ? freq3 : 0.0;
            mFrequencyValues[RequestType.CreditConsultation] = double.TryParse(InputFrequency4.Text, out double freq4) ? freq4 : 0.0;
            mFrequencyValues[RequestType.AccountTransfer] = double.TryParse(InputFrequency5.Text, out double freq5) ? freq5 : 0.0;
            mFrequencyValues[RequestType.AccountState] = double.TryParse(InputFrequency6.Text, out double freq6) ? freq6 : 0.0;
            mFrequencyValues[RequestType.CreditRequest] = double.TryParse(InputFrequency7.Text, out double freq7) ? freq7 : 0.0;
            mFrequencyValues[RequestType.AccountOpening] = double.TryParse(InputFrequency8.Text, out double freq8) ? freq8 : 0.0;
            mFrequencyValues[RequestType.CurrencyExchange] = double.TryParse(InputFrequency9.Text, out double freq9) ? freq9 : 0.0;
            mFrequencyValues[RequestType.AccountClosing] = double.TryParse(InputFrequency10.Text, out double freq10) ? freq10 : 0.0;

            // Получение значений для нагрузки системы
            mLoadValues[0] = double.TryParse(InputLoad1.Text, out double load1) ? load1 : 0.0;
            mLoadValues[1] = double.TryParse(InputLoad2.Text, out double load2) ? load2 : 0.0;
            mLoadValues[2] = double.TryParse(InputLoad3.Text, out double load3) ? load3 : 0.0;
            mLoadValues[3] = double.TryParse(InputLoad4.Text, out double load4) ? load4 : 0.0;
            mLoadValues[4] = double.TryParse(InputLoad5.Text, out double load5) ? load5 : 0.0;
            mLoadValues[5] = double.TryParse(InputLoad6.Text, out double load6) ? load6 : 0.0;
            mLoadValues[6] = double.TryParse(InputLoad7.Text, out double load7) ? load7 : 0.0;
            mLoadValues[7] = double.TryParse(InputLoad8.Text, out double load8) ? load8 : 0.0;
            mLoadValues[8] = double.TryParse(InputLoad9.Text, out double load9) ? load9 : 0.0;
            mLoadValues[9] = double.TryParse(InputLoad10.Text, out double load10) ? load10 : 0.0;

            // Получение количества обрабочиков
            _ = int.TryParse(InputHandlerCount.Text, out mRequestHandlerCount);

            // Получение размера очереди
            _ = int.TryParse(InputQueueSize.Text, out mRequestQueueSize);

            // Получение режима работы очередей
            mIsSingleQueueMode = InputSingleQueueMode.IsChecked == true;

            // Получение скорости симуляции
            _ = int.TryParse(InputSpeed.Text, out mSimulationSpeed);

            // Инициализация СМО
            mQueuingSystem = new(mFrequencyValues, mDurationValues, mLoadValues, mRequestHandlerCount,
                mRequestQueueSize, mIsSingleQueueMode);

            // Инициализация таймера
            mTimer = new();
        }

        private void Update(object? sender, EventArgs e)
        {
            int loadBar = mQueuingSystem != null ? mQueuingSystem.mSecondsInSimulation : 0;
            ResultProgress.Value = (int)(loadBar / 36000.0 * 100);

            if (mQueuingSystem != null)
            {
                OutputAverageAge.Content = TimeSpan.FromSeconds(mQueuingSystem.mAverageAge).ToString(@"hh\:mm\:ss");
                OutputGenerateCount.Content = mQueuingSystem.mGenerator.mGeneratedRequestCount;
                OutputProcessed.Content = mQueuingSystem.mProcessedRequest.Count;
                OutputUnprocessed.Content = mQueuingSystem.mUnprocessedRequest.Count;
                OutputQueueStatus.Content = mQueuingSystem.mRequestQueues.Sum(queue => queue.Count);

                OutputAbsoluteTime.Content = DateTime.Now.ToString("HH:mm:ss");
                OutputRelativeTime.Content = TimeSpan.FromSeconds(36000 + mQueuingSystem.mSecondsInSimulation).ToString(@"hh\:mm\:ss");

                GenerateModel = CreateGraphic(mQueuingSystem.mGenerator_GraphData, OxyColor.FromArgb(255, 255, 0, 0));
                QueueModel = CreateGraphic(mQueuingSystem.mQueue_GraphData, OxyColor.FromArgb(255, 0, 0, 255));
                ProcessedModel = CreateGraphic(mQueuingSystem.mProcessed_GraphData, OxyColor.FromArgb(255, 0, 255, 0));
                UnprocessedModel = CreateGraphic(mQueuingSystem.mUnprocessed_GraphData, OxyColor.FromArgb(255, 255, 165, 0));
                AverageAgeModel = CreateGraphic(mQueuingSystem.mAverageAge_GraphData, OxyColor.FromArgb(255, 128, 0, 128));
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
                FrequencyLabel.Foreground = Brushes.White;
                LoadLabel.Foreground = Brushes.White;

                // Получение значений для длительности заявок
                mDurationValues[RequestType.CashOutput] = double.TryParse(InputDuration1.Text, out double result1) ? result1 : 0;
                mDurationValues[RequestType.CashInput] = double.TryParse(InputDuration2.Text, out double result2) ? result2 : 0;
                mDurationValues[RequestType.UtilityPayment] = double.TryParse(InputDuration3.Text, out double result3) ? result3 : 0;
                mDurationValues[RequestType.CreditConsultation] = double.TryParse(InputDuration4.Text, out double result4) ? result4 : 0;
                mDurationValues[RequestType.AccountTransfer] = double.TryParse(InputDuration5.Text, out double result5) ? result5 : 0;
                mDurationValues[RequestType.AccountState] = double.TryParse(InputDuration6.Text, out double result6) ? result6 : 0;
                mDurationValues[RequestType.CreditRequest] = double.TryParse(InputDuration7.Text, out double result7) ? result7 : 0;
                mDurationValues[RequestType.AccountOpening] = double.TryParse(InputDuration8.Text, out double result8) ? result8 : 0;
                mDurationValues[RequestType.CurrencyExchange] = double.TryParse(InputDuration9.Text, out double result9) ? result9 : 0;
                mDurationValues[RequestType.AccountClosing] = double.TryParse(InputDuration10.Text, out double result10) ? result10 : 0;

                // Получение значений для частоты заявок
                mFrequencyValues[RequestType.CashOutput] = double.TryParse(InputFrequency1.Text, out double freq1) ? freq1 : 0.0;
                mFrequencyValues[RequestType.CashInput] = double.TryParse(InputFrequency2.Text, out double freq2) ? freq2 : 0.0;
                mFrequencyValues[RequestType.UtilityPayment] = double.TryParse(InputFrequency3.Text, out double freq3) ? freq3 : 0.0;
                mFrequencyValues[RequestType.CreditConsultation] = double.TryParse(InputFrequency4.Text, out double freq4) ? freq4 : 0.0;
                mFrequencyValues[RequestType.AccountTransfer] = double.TryParse(InputFrequency5.Text, out double freq5) ? freq5 : 0.0;
                mFrequencyValues[RequestType.AccountState] = double.TryParse(InputFrequency6.Text, out double freq6) ? freq6 : 0.0;
                mFrequencyValues[RequestType.CreditRequest] = double.TryParse(InputFrequency7.Text, out double freq7) ? freq7 : 0.0;
                mFrequencyValues[RequestType.AccountOpening] = double.TryParse(InputFrequency8.Text, out double freq8) ? freq8 : 0.0;
                mFrequencyValues[RequestType.CurrencyExchange] = double.TryParse(InputFrequency9.Text, out double freq9) ? freq9 : 0.0;
                mFrequencyValues[RequestType.AccountClosing] = double.TryParse(InputFrequency10.Text, out double freq10) ? freq10 : 0.0;

                // Получение значений для нагрузки системы
                mLoadValues[0] = double.TryParse(InputLoad1.Text, out double load1) ? load1 : 0.0;
                mLoadValues[1] = double.TryParse(InputLoad2.Text, out double load2) ? load2 : 0.0;
                mLoadValues[2] = double.TryParse(InputLoad3.Text, out double load3) ? load3 : 0.0;
                mLoadValues[3] = double.TryParse(InputLoad4.Text, out double load4) ? load4 : 0.0;
                mLoadValues[4] = double.TryParse(InputLoad5.Text, out double load5) ? load5 : 0.0;
                mLoadValues[5] = double.TryParse(InputLoad6.Text, out double load6) ? load6 : 0.0;
                mLoadValues[6] = double.TryParse(InputLoad7.Text, out double load7) ? load7 : 0.0;
                mLoadValues[7] = double.TryParse(InputLoad8.Text, out double load8) ? load8 : 0.0;
                mLoadValues[8] = double.TryParse(InputLoad9.Text, out double load9) ? load9 : 0.0;
                mLoadValues[9] = double.TryParse(InputLoad10.Text, out double load10) ? load10 : 0.0;

                // Получение количества обрабочиков
                _ = int.TryParse(InputHandlerCount.Text, out mRequestHandlerCount);

                // Получение размера очереди
                _ = int.TryParse(InputQueueSize.Text, out mRequestQueueSize);

                // Получение режима работы очередей
                mIsSingleQueueMode = InputSingleQueueMode.IsChecked == true;

                // Получение скорости симуляции
                _ = int.TryParse(InputSpeed.Text, out mSimulationSpeed);

                // Инициализация СМО
                mQueuingSystem = new(mFrequencyValues, mDurationValues, mLoadValues, mRequestHandlerCount,
                    mRequestQueueSize, mIsSingleQueueMode);

                // Инициализация таймера системы
                mTimer = new()
                {
                    Interval = TimeSpan.FromMilliseconds(mSimulationSpeed)
                };
                mTimer.Tick += mQueuingSystem.Update;
                mTimer.Tick += Update;
                mTimer.Start();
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
            mTimer.Stop();
        }

        public class QueuingSystem
        {
            // Данные для графиков
            public List<int> mGenerator_GraphData;
            public List<int> mQueue_GraphData;
            public List<int> mAverageAge_GraphData;
            public List<int> mProcessed_GraphData;
            public List<int> mUnprocessed_GraphData;

            // Количество секунд в одной симуляции
            public int mSecondsInSimulation;
            // Количество секунд в одном часу
            public int mSecondsInHour;

            // Очереди заявок
            public List<Queue<Request>> mRequestQueues;
            // Размер очереди
            public int mQueueSize;
            // Среднее время ожидания в очереди
            public double mAverageAge;
            // Обрабатываемые заявки
            public List<Request> mProcessingRequest;
            // Количество обработчиков
            public int mHandlerCount;
            // Хранилище обработанных заявок
            public List<Request> mProcessedRequest;
            // Хранилище необработанных заявок
            public List<Request> mUnprocessedRequest;

            // Генератор заявок
            public Generator mGenerator;

            // Конструктор системы массового обслуживания
            public QueuingSystem(Dictionary<RequestType, double> frecuency,
                Dictionary<RequestType, double> duration, List<double> load,
                int handlerCount, int queueSize, bool queueMode)
            {
                mGenerator_GraphData = [];
                mQueue_GraphData = [];
                mAverageAge_GraphData = [];
                mProcessed_GraphData = [];
                mUnprocessed_GraphData = [];

                mSecondsInSimulation = 0;
                mSecondsInHour = 0;

                mGenerator = new(frecuency, duration, load);

                mProcessingRequest = [];
                mProcessedRequest = [];
                mUnprocessedRequest = [];

                mQueueSize = queueSize;
                mHandlerCount = handlerCount;
                mAverageAge = 0.0;

                mRequestQueues = [];

                if (queueMode)
                    mRequestQueues.Add(new Queue<Request>());
                else
                    for (int i = 0; i < handlerCount; i++)
                        mRequestQueues.Add(new Queue<Request>());
            }

            // Симуляровать
            public void Update(object? sender, EventArgs e)
            {
                mSecondsInSimulation += 10;
                if (mSecondsInSimulation != 36000)
                {
                    // Обновляем состояние всех заявок в очереди
                    foreach (var queue in mRequestQueues)
                        foreach (var item in queue)
                            item.Update();

                    // Обновляем состояние всех обрабатываемых заявок
                    foreach (var item in mProcessingRequest)
                        item.Update();

                    // Добавляем новую заявку в очередь или в хранилище необработанных заявок
                    Request? request = mGenerator.Generate();

                    // Если заявка сгенерирована
                    if (request != null)
                    {
                        // Вернуть наименьшую очередь
                        var smallestQueue = mRequestQueues.OrderBy(q => q.Count).FirstOrDefault();
                        // Если все очереди пусты, вернуть первую очередь
                        smallestQueue ??= mRequestQueues.FirstOrDefault();

                        if (smallestQueue?.Count < mQueueSize)
                        {
                            request.Set(request.InQueue);
                            request.mStatus = RequestStatus.InQueue;
                            smallestQueue.Enqueue(request);
                        }
                        else
                            mUnprocessedRequest.Add(request);
                    }

                    // Добавляем заявки в обработку
                    while (mProcessingRequest.Count < mHandlerCount && mRequestQueues.Sum(queue => queue.Count) != 0)
                    {
                        var biggestQueue = mRequestQueues.OrderBy(q => q.Count).LastOrDefault();

                        if (biggestQueue != null)
                        {
                            biggestQueue.TryDequeue(out Request? item);

                            if (item != null)
                            {
                                // Вычисление среднего времени ожидания
                                mAverageAge += item.mAge;
                                mAverageAge /= mAverageAge != 0.0 ? 2 : 1;

                                item.Set(item.InProcessing);
                                item.mStatus = RequestStatus.InProcessing;
                                mProcessingRequest.Add(item);
                            }
                        }
                    }

                    // Проверяем наличие обработанных заявок среди обрабатываемых
                    for (var i = 0; i < mProcessingRequest.Count; i++)
                    {
                        if (mProcessingRequest[i].mStatus == RequestStatus.Processed)
                        {
                            mProcessedRequest.Add(mProcessingRequest[i]);

                            var smallestQueue = mRequestQueues.OrderBy(q => q.Count).FirstOrDefault();

                            if (smallestQueue != null)
                            {
                                smallestQueue.TryDequeue(out Request? item);

                                if (item != null)
                                {
                                    // Вычисление среднего времени ожидания
                                    mAverageAge += item.mAge;
                                    mAverageAge /= mAverageAge != 0.0 ? 2 : 1;

                                    item.Set(item.InProcessing);
                                    item.mStatus = RequestStatus.InProcessing;
                                    mProcessingRequest[i] = item;
                                }
                                else
                                {
                                    mProcessedRequest.Remove(mProcessingRequest[i]);
                                }
                            }
                        }
                    }

                    // Заполняем данные для графиков
                    mSecondsInHour += 10;
                    if (mSecondsInHour == 3600)
                    {
                        mGenerator_GraphData.Add(mGenerator.mGeneratedRequestCount - mGenerator.mGeneratedRequestRelativeCount);
                        mGenerator.mGeneratedRequestRelativeCount = mGenerator.mGeneratedRequestCount;
                        mSecondsInHour = 0;
                    }

                    mQueue_GraphData.Add(mRequestQueues.Sum(queue => queue.Count));
                    mProcessed_GraphData.Add(mProcessedRequest.Count);
                    mUnprocessed_GraphData.Add(mUnprocessedRequest.Count);
                    mAverageAge_GraphData.Add((int)TimeSpan.FromSeconds(mAverageAge).TotalSeconds);
                }
            }
        }

        public class Generator(Dictionary<RequestType, double> frecuency,
            Dictionary<RequestType, double> duration, List<double> load)
        {
            // Частота генерации заявок
            private readonly Dictionary<RequestType, double> mFrecuencyValues = frecuency;
            // Длительность заявки
            private readonly Dictionary<RequestType, double> mDurationValues = duration;

            // Значения нагрузки системы по часам
            private readonly List<double> mLoadValues = load;
            // Текущая нагрузка
            private int mCurrentLoadIndex = 0;

            // Количество секунд в одном часу
            private int mSecondsInHour = 3600;

            // Количество сгенерированных заявок
            public int mGeneratedRequestCount = 0;
            // Количество сгенерированных заявок за час
            public int mGeneratedRequestRelativeCount = 0;
            // Рандомайзер
            private readonly Random mRandom = new();

            // Сгенерировать заявку
            public Request? Generate()
            {
                mSecondsInHour += 10;
                if (mSecondsInHour == 3600)
                {
                    mCurrentLoadIndex += mCurrentLoadIndex < (mLoadValues.Count - 1) ? 1 : 0;
                    mSecondsInHour = 0;
                }

                double chance = mRandom.NextDouble();
                if (chance <= mLoadValues[mCurrentLoadIndex])
                {
                    double randomValue = mRandom.NextDouble();
                    double cumulative = 0.0;

                    foreach (var item in mFrecuencyValues)
                    {
                        cumulative += item.Value;
                        if (randomValue < cumulative)
                        {
                            RequestType selectedType = item.Key;
                            double duration = mDurationValues.TryGetValue(selectedType, out double result) ? (double)result : 0;

                            mGeneratedRequestCount++;
                            return new Request(selectedType, duration);
                        }
                    }

                    mGeneratedRequestCount++;
                    return new Request(RequestType.CashInput, mDurationValues[RequestType.CashInput]);
                }
                else
                    return null;
            }
        }
        
        public class Request(RequestType type, double duration)
        {
            // Длительность обработки заявки
            public double mDuration = duration * 60;
            // Тип заявки
            public RequestType mType = type;
            // Длительность нахождения в очереди
            public double mAge = 0.0;
            // Состояние заявки
            public RequestStatus mStatus = RequestStatus.Created;

            // Конечный автомат
            public FSM mFsm = new();

            // Установить состояние заявки
            public void Set(Action state)
            {
                mFsm.Set(state);
            }

            // Обновить состояние заявки
            public void Update()
            {
                mFsm.Update();
            }

            // Заявка в очереди
            public Action InQueue => () =>
            {
                mAge += 10;
            };

            // Заявка в обработке
            public Action InProcessing => () =>
            {
                mDuration -= 10;
                if (mDuration <= 1e-10)
                {
                    mFsm.Set(Processed);
                    mStatus = RequestStatus.Processed;
                }
            };

            // Заявка обработана
            public static Action Processed => () => { };
        }
    }
}