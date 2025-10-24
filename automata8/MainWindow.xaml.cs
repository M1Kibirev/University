using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Net.WebSockets;
using System.Security.RightsManagement;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace automata8
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _timer;

        private bool _isRunning;
        private bool _isReset;

        private Simulator _simulator;
        private Visualizer _visualizer;

        public MainWindow()
        {
            InitializeComponent();

            _timer = new();
            _timer.Interval = TimeSpan.FromMilliseconds(int.Parse(vInterval.Text));

            _isRunning = false;
            _isReset = true;

            var loadValues = new List<double>();

            for (var i = 0; i < 10; i++)
            {
                TextBox textBox = ((TextBox)FindName("vLoad" + i));
                loadValues.Add(double.Parse(textBox.Text, CultureInfo.InvariantCulture));
            }

            var requestCount = int.Parse(vRequestCount.Text);

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(100);

            // Инициализация симулятора
            _simulator = new Simulator(loadValues, requestCount); // Предположим, что loadValues и requestCount заданы
                                                                  // Инициализация визуализатора с передачей симулятора
            _visualizer = new Visualizer(vCanvas, _simulator); // vCanvas - это ваш Canvas на интерфейсе
        }

        private void UpdateSimulation(object? sender, EventArgs e)
        {
            _simulator.Update(sender, e); // Обновляем симуляцию

            // Обновляем визуализацию
            _visualizer.Update(); // Обновляем визуализацию, не передавая параметры
        }

        private void Launch_Click(object sender, RoutedEventArgs e)
        {
            if (!_isRunning)
            {
                _isRunning = true;
                vLaunch.Content = "Остановить";

                if (_isReset)
                {
                    var loadValues = new List<double>();

                    for (var i = 0; i < 10; i++)
                    {
                        TextBox textBox = (TextBox)FindName("vLoad" + i);
                        loadValues.Add(double.Parse(textBox.Text, CultureInfo.InvariantCulture));
                    }

                    var requestCount = int.Parse(vRequestCount.Text);

                    _timer.Interval = TimeSpan.FromMilliseconds(100);
                    _timer.Tick += UpdateSimulation;

                    // Инициализация симулятора
                    _simulator = new Simulator(loadValues, requestCount); // Предположим, что loadValues и requestCount заданы
                                                                          // Инициализация визуализатора с передачей симулятора
                    _visualizer = new Visualizer(vCanvas, _simulator);
                }

                _timer.Start();
            }
            else
            {
                _isRunning = false;
                vLaunch.Content = "Запустить";

                _timer.Stop();
            }
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            if (_isRunning)
                _timer.Stop();

            _isReset = true;
            _isRunning = false;

            vLaunch.Content = "Запустить";

            vCanvas.Children.Clear();

            _timer.Tick -= UpdateSimulation;
        }
    }

    public class Visualizer
    {
        private readonly Canvas _canvas;
        private Simulator _simulator; // Поле для хранения ссылки на simulator

        public Visualizer(Canvas canvas, Simulator simulator)
        {
            _canvas = canvas;
            _simulator = simulator; // Инициализация поля
        }

        public void Update()
        {
            _canvas.Children.Clear(); // Очищаем холст перед обновлением

            // Отрисовка стартового места
            DrawPlace(_simulator.StartPlace, 50, 50, "Start");

            // Отрисовка очередей
            for (int i = 0; i < _simulator.Queues.Count; i++)
            {
                DrawPlace(_simulator.Queues[i], 50, 100 + (i * 50), $"Queue {i + 1}");
            }

            // Отрисовка обработчиков
            for (int i = 0; i < _simulator.Handlers.Count; i++)
            {
                DrawPlace(_simulator.Handlers[i], 250, 100 + (i * 50), $"Handler {i + 1}");
            }

            // Отрисовка хранилища обработанных заявок
            DrawPlace(_simulator.ProcessedStorage, 450, 50, "Processed Storage");

            // Отрисовка хранилища необработанных заявок
            DrawPlace(_simulator.UnprocessedStorage, 450, 150, "Unprocessed Storage");
        }

        private void DrawPlace(Place place, double x, double y, string label)
        {
            // Отрисовка места в виде круга
            Ellipse ellipse = new Ellipse
            {
                Width = 50,
                Height = 50,
                Stroke = System.Windows.Media.Brushes.Black,
                Fill = System.Windows.Media.Brushes.LightGray
            };

            Canvas.SetLeft(ellipse, x);
            Canvas.SetTop(ellipse, y);
            _canvas.Children.Add(ellipse);

            // Добавление метки с количеством токенов
            TextBlock textBlock = new TextBlock
            {
                Text = $"{label}\nTokens: {place.Tokens}",
                TextAlignment = TextAlignment.Center
            };

            Canvas.SetLeft(textBlock, x);
            Canvas.SetTop(textBlock, y + 60);
            _canvas.Children.Add(textBlock);
        }
    }


    public enum PlaceType
    {
        Start, Handler, Queue, ProcessedStorage, UnprocessedStorage
    }

    public class Place
    {
        public PlaceType Type { get; }
        public int Tokens { get; set; }

        public Place(PlaceType type, int initialTokens)
        {
            Type = type;
            Tokens = initialTokens;
        }
    }

    public enum TransitionType
    {
        StartToHandler,
        StartToQueue,
        StartToUnprocessedStorage,
        QueueToHandler,
        HandlerToProcessedStorage
    }

    public class Transition
    {
        public TransitionType Type { get; }
        public Func<Simulator, bool> CanFire { get; }
        public Action<Simulator> Fire { get; }

        public Transition(TransitionType type, Func<Simulator, bool> canFire, Action<Simulator> fire)
        {
            Type = type;
            CanFire = canFire;
            Fire = fire;
        }
    }

    public class Simulator
    {
        private List<int> _requests;
        private int _iterator;

        private Place _startPlace;
        public Place StartPlace { get => _startPlace; }

        private List<Place> _queues;
        public List<Place> Queues { get => _queues; }

        private Place _processedStorage;
        public Place ProcessedStorage { get => _processedStorage; }

        private Place _unprocessedStorage;
        public Place UnprocessedStorage { get => _unprocessedStorage; }

        private List<Place> _handlers;
        public List<Place> Handlers { get => _handlers; }

        private List<Transition> _transitions;

        public event Action<TransitionType> OnStatusChanged;

        // to do

        public Simulator(List<double> loadValues, int requestCount)
        {
            Set(loadValues, requestCount);
        }

        public void Set(List<double> loadValues, int requestCount)
        {
            _requests = Distribute(loadValues, requestCount);
            _iterator = 0;

            _startPlace = new(PlaceType.Start, _requests.Sum());
            _queues = [new(PlaceType.Queue, 0), new(PlaceType.Queue, 0), new(PlaceType.Queue, 0)];
            _processedStorage = new(PlaceType.ProcessedStorage, 0);
            _unprocessedStorage = new(PlaceType.UnprocessedStorage, 0);
            _handlers = [new(PlaceType.Handler, 0), new(PlaceType.Handler, 0), new(PlaceType.Handler, 0)];

            InitializeTransitions();
        }

        private void InitializeTransitions()
        {
            _transitions =
            [
                new(TransitionType.StartToHandler,
                    sim => _startPlace.Tokens > 0 && _handlers.Any(h => h.Tokens == 0),
                    sim =>
                    {
                        var handler = _handlers.First(h => h.Tokens == 0);
                        handler.Tokens++;
                        _startPlace.Tokens--;
                        OnStatusChanged?.Invoke(TransitionType.StartToHandler);
                    }),
                new(TransitionType.StartToQueue,
                    sim => _startPlace.Tokens > 0 && _handlers.All(h => h.Tokens > 0 && _queues.Sum(q => q.Tokens) < 3),
                    sim =>
                    {
                        var queue = _queues.OrderBy(q => q.Tokens).First();
                        queue.Tokens++;
                        _startPlace.Tokens--;
                        OnStatusChanged?.Invoke(TransitionType.StartToQueue);
                    }),
                new(TransitionType.StartToUnprocessedStorage,
                    sim => _startPlace.Tokens > 0 && _handlers.All(h => h.Tokens > 0 && _queues.Sum(q => q.Tokens) >= 5),
                    sim =>
                    {
                        _unprocessedStorage.Tokens++;
                        _startPlace.Tokens--;
                        OnStatusChanged?.Invoke(TransitionType.StartToUnprocessedStorage);
                    }),
                new(TransitionType.QueueToHandler,
                    sim => _queues.Any(q => q.Tokens > 0 && _handlers.Any(h => h.Tokens == 0)),
                    sim =>
                    {
                        var queue = _queues.First(q => q.Tokens > 0);
                        var handler = _handlers.First(h => h.Tokens == 0);
                        queue.Tokens--;
                        handler.Tokens++;
                        OnStatusChanged?.Invoke(TransitionType.QueueToHandler);
                    }),
                new(TransitionType.HandlerToProcessedStorage,
                    sim => _handlers.Any(h => h.Tokens > 0),
                    sim =>
                    {
                        var handler = _handlers.First(h => h.Tokens > 0);
                        handler.Tokens--;
                        _processedStorage.Tokens++;
                        OnStatusChanged?.Invoke(TransitionType.HandlerToProcessedStorage);
                    })
            ];
        }

        public void Update(object? sender, EventArgs e)
        {
            if (_iterator < _requests.Count)
            {
                int incomingRequests = _requests[_iterator];

                while (incomingRequests > 0 && _startPlace.Tokens > 0)
                {
                    if (_transitions.First(t => t.Type == TransitionType.StartToHandler).CanFire(this))
                    {
                        int tokensToHandler = Math.Min(incomingRequests, 1);
                        for (int i = 0; i < tokensToHandler; i++)
                        {
                            _transitions.First(t => t.Type == TransitionType.StartToHandler).Fire(this);
                        }
                        incomingRequests -= tokensToHandler;
                        _startPlace.Tokens -= tokensToHandler;
                    }

                    else if (_transitions.First(t => t.Type == TransitionType.StartToQueue).CanFire(this))
                    {
                        int tokensToQueue = Math.Min(incomingRequests, 1);
                        for (int i = 0; i < tokensToQueue; i++)
                        {
                            _transitions.First(t => t.Type == TransitionType.StartToQueue).Fire(this);
                        }
                        incomingRequests -= tokensToQueue;
                        _startPlace.Tokens -= tokensToQueue;
                    }

                    else if (_transitions.First(t => t.Type == TransitionType.StartToUnprocessedStorage).CanFire(this))
                    {
                        int tokensToUnprocessed = Math.Min(incomingRequests, 1);
                        for (int i = 0; i < tokensToUnprocessed; i++)
                        {
                            _transitions.First(t => t.Type == TransitionType.StartToUnprocessedStorage).Fire(this);
                        }
                        incomingRequests -= tokensToUnprocessed;
                        _startPlace.Tokens -= tokensToUnprocessed;
                    }
                }
            }

            bool transitionOccurred;
            do
            {
                transitionOccurred = false;
                foreach (var transition in _transitions)
                {
                    if (transition.CanFire(this))
                    {
                        transition.Fire(this);
                        transitionOccurred = true;
                        break;
                    }
                }
            }
            while (transitionOccurred);

            _iterator++;
        }

        public bool IsFinished => _iterator >= _requests.Count &&
                              _queues.All(q => q.Tokens == 0) &&
                              _handlers.All(h => h.Tokens == 0);

        private static List<int> Distribute(List<double> loadValues, int requestCount)
        {
            var load = new List<int>(new int[600]);

            var random = new Random();

            for (var hour = 0; hour < loadValues.Count; hour++)
            {
                var start = hour * 60;
                var stop = start + 59;
                var requestInHour = (int)(requestCount * loadValues[hour]);

                for (var request = 0; request < requestInHour; request++)
                    load[random.Next(start, stop)]++;
            }

            return load;
        }
    }
}