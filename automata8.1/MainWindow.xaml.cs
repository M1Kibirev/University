using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace automata8._1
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

            _isRunning = false;
            _isReset = true;

            _timer = new();
        }


        private void Launch_Click(object sender, RoutedEventArgs e)
        {
            if (!_isRunning)
            {
                _isRunning = true;
                vLaunch.Content = "Остановить";

                if (_isReset)
                {
                    _isReset = false;

                    var loadValues = new List<double>();

                    for (var i = 0; i < 10; i++)
                    {
                        TextBox textBox = (TextBox)FindName("vLoad" + i);
                        loadValues.Add(double.Parse(textBox.Text, CultureInfo.InvariantCulture));
                    }

                    var requestCount = int.Parse(vRequestCount.Text);

                    _simulator = new(loadValues, requestCount);
                    _visualizer = new(vCanvas, _simulator);

                    _timer.Interval = TimeSpan.FromMilliseconds(int.Parse(vInterval.Text));
                    _timer.Tick += _simulator.Update;
                    _timer.Tick += _visualizer.Update;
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

            _timer.Tick -= _simulator.Update;
            _timer.Tick -= _visualizer.Update;

            vCanvas.Children.Clear();
        }
    }

    public class Visualizer
    {
        private class PlaceData
        {
            public Ellipse VisualEllipse;
            public Label VisualLabel;
            public Point Location;
            public Place AssociatedPlace;

            public PlaceData(Canvas canvas, Place place, Point point)
            {
                Location = point;

                AssociatedPlace = place;

                VisualEllipse = new()
                {
                    Width = 50,
                    Height = 50,
                    Stroke = Brushes.Black,
                    StrokeThickness = 2,
                    Fill = Brushes.White
                };

                Canvas.SetLeft(VisualEllipse, point.X - 25);
                Canvas.SetTop(VisualEllipse, point.Y - 25);
                canvas.Children.Add(VisualEllipse);

                VisualLabel = new()
                {
                    Content = $"{AssociatedPlace.Tokens}",
                    VerticalContentAlignment = VerticalAlignment.Center,
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    Width = 50,
                    Height = 50,
                    FontFamily = new FontFamily("Arial"),
                    FontSize = 16,
                    FontWeight = FontWeights.Bold
                };

                Canvas.SetLeft(VisualLabel, point.X - 25);
                Canvas.SetTop(VisualLabel, point.Y - 25);
                canvas.Children.Add(VisualLabel);
            }

            public void Update()
            {
                VisualLabel.Content = $"{AssociatedPlace.Tokens}";
            }
        }

        private class TransitionData
        {
            public Line VisualTransition;
            public Ellipse Trigger;

            public TransitionData(Canvas canvas, Point start, Point end)
            {
                VisualTransition = new()
                {
                    Stroke = Brushes.Black,
                    StrokeThickness = 2,
                    X1 = start.X,
                    Y1 = start.Y,
                    X2 = end.X,
                    Y2 = end.Y
                };

                canvas.Children.Add(VisualTransition);

                Trigger = new()
                {
                    Width = 10,
                    Height = 10,
                    Stroke = Brushes.Black,
                    StrokeThickness = 1,
                    Fill = Brushes.White
                };

                Canvas.SetLeft(Trigger, (start.X + end.X) / 2 - 5);
                Canvas.SetTop(Trigger, (start.Y + end.Y) / 2 - 5);
                canvas.Children.Add(Trigger);
            }

            public async Task Invoke()
            {
                // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Произошёл переход");

                await Trigger.Dispatcher.InvokeAsync(() =>
                {
                    Trigger.Fill = Brushes.Red;
                });

                await Task.Delay(50);

                await Trigger.Dispatcher.InvokeAsync(() =>
                {
                    Trigger.Fill = Brushes.White;
                });
            }
        }

        private Canvas _canvas;
        private Simulator _simulator;

        private PlaceData _start;
        private PlaceData _processed;
        private PlaceData _unprocessed;

        private List<PlaceData> _queues;
        private List<PlaceData> _handlers;

        private List<TransitionData> _transitions;

        public Visualizer(Canvas canvas, Simulator simulator)
        {
            _canvas = canvas;
            _simulator = simulator;

            var width = _canvas.ActualWidth;
            var height = _canvas.ActualHeight;

            var startPos = new Point(width / 5, height - height / 7 * 3);
            var processedPos = new Point(width - width / 3, height / 8);
            var unprocessedPos = new Point(width / 3, height / 8);

            var queuesPos = new List<Point>()
            {
                new(width / 3, height - height / 8),
                new(width / 2, height - height / 8),
                new(width - width / 3, height - height / 8)
            };

            var handlersPos = new List<Point>()
            {
                new(width - width / 6 * 3, height / 24 * 8),
                new(width - width / 6 * 2, height / 24 * 9),
                new(width - width / 6 * 1, height / 24 * 10)
            };

            _transitions = [
                    new(_canvas, startPos, queuesPos[0]),           // 0 - start to queue[0]
                    new(_canvas, startPos, queuesPos[1]),           // 1 - start to queue[1]
                    new(_canvas, startPos, queuesPos[2]),           // 2 - start to queue[2]

                    new(_canvas, startPos, handlersPos[0]),         // 3 - start to handler[0]
                    new(_canvas, startPos, handlersPos[1]),         // 4 - start to handler[1]
                    new(_canvas, startPos, handlersPos[2]),         // 5 - start to handler[2]

                    new(_canvas, startPos, unprocessedPos),         // 6 - start to unprocessed

                    new(_canvas, queuesPos[0], handlersPos[0]),     // 7 - queue[0] to handler[0]
                    new(_canvas, queuesPos[1], handlersPos[1]),     // 8 - queue[1] to handler[1]
                    new(_canvas, queuesPos[2], handlersPos[2]),     // 9 - queue[2] to handler[2]

                    new(_canvas, handlersPos[0], processedPos),     // 10 - handler[0] to processed
                    new(_canvas, handlersPos[1], processedPos),     // 11 - handler[1] to processed
                    new(_canvas, handlersPos[2], processedPos)      // 12 - handler[2] to processed
                ];

            _start = new(_canvas, _simulator.Start, startPos);
            _processed = new(_canvas, _simulator.Processed, processedPos);
            _unprocessed = new(_canvas, _simulator.Unprocessed, unprocessedPos);

            _queues = [
                new(_canvas, _simulator.Queues[0], queuesPos[0]),
                new(_canvas, _simulator.Queues[1], queuesPos[1]),
                new(_canvas, _simulator.Queues[2], queuesPos[2]),
                ];

            _handlers = [
                new(_canvas, _simulator.Handlers[0], handlersPos[0]),
                new(_canvas, _simulator.Handlers[1], handlersPos[1]),
                new(_canvas, _simulator.Handlers[2], handlersPos[2]),
                ];

            _simulator.OnGoInvokeTransitionViewNotify += UpdateTransition;
        }

        public void UpdateTransition(TransitionType type, int index)
        {
            switch (type)
            {
                case TransitionType.StartToQueue:
                    switch (index)
                    {
                        case 0: _transitions[0].Invoke(); break;
                        case 1: _transitions[1].Invoke(); break;
                        case 2: _transitions[2].Invoke(); break;
                    }
                    break;

                case TransitionType.StartToHandler:
                    switch (index)
                    {
                        case 0: _transitions[3].Invoke(); break;
                        case 1: _transitions[4].Invoke(); break;
                        case 2: _transitions[5].Invoke(); break;
                    }
                    break;

                case TransitionType.StartToUnprocessed:
                    _transitions[6].Invoke();
                    break;

                case TransitionType.QueueToHandler:
                    switch (index)
                    {
                        case 0: _transitions[7].Invoke(); break;
                        case 1: _transitions[8].Invoke(); break;
                        case 2: _transitions[9].Invoke(); break;
                    }
                    break;

                case TransitionType.HandlerToProcessed:
                    switch (index)
                    {
                        case 0: _transitions[10].Invoke(); break;
                        case 1: _transitions[11].Invoke(); break;
                        case 2: _transitions[12].Invoke(); break;
                    }
                    break;
            }
        }

        public void Update(object? sender, EventArgs e)
        {
            _start.Update();
            _processed.Update();
            _unprocessed.Update();

            foreach (var queue in _queues)
                queue.Update();

            foreach (var handler in _handlers)
                handler.Update();
        }
    }

    public enum PlaceType
    {
        Start,
        Handler,
        Queue,
        Processed,
        Unprocessed
    }

    public enum TransitionType
    {
        StartToHandler,
        StartToQueue,
        StartToUnprocessed,
        QueueToHandler,
        HandlerToProcessed,
        Process
    }

    public class Place(PlaceType placeType, int tokens, int size, int time)
    {
        public PlaceType Type = placeType;
        public int Tokens = tokens;
        public int Size = size;
        public int Time = time;
    }

    public class Transition(TransitionType type, 
        Func<Simulator, bool> canFire, 
        Action<Simulator> fire)
    {
        public TransitionType Type = type;
        public Func<Simulator, bool> CanFire = canFire;
        public Action<Simulator> Fire = fire;
    }

    public delegate void GoInvokeTransitionViewNotify(TransitionType type, int index);

    public class Simulator
    {
        private List<int> _requests;
        private int _iterator;

        public Place Start;
        public Place Processed;
        public Place Unprocessed;

        public List<Place> Queues;
        public List<Place> Handlers;

        private List<Transition> _outsideTransitions;
        private List<Transition> _insideTransitions;

        public event GoInvokeTransitionViewNotify? OnGoInvokeTransitionViewNotify;

        // private int __фактическихСрабатываний = 0;
        // private int __предполагаемыхСрабатываний = 0;

        public Simulator(List<double> loadValues, int requestCount)
        {
            Set(loadValues, requestCount);
        }

        public void Set(List<double> loadValues, int requestCount)
        {
            _requests = Distribute(loadValues, requestCount);
            // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Сумма заявок: {_requests.Sum()}");
            _iterator = 0;

            Start = new(PlaceType.Start, _requests.Sum(), _requests.Sum(), 1);
            Processed = new(PlaceType.Processed, 0, _requests.Sum(), 1);
            Unprocessed = new(PlaceType.Unprocessed, 0, _requests.Sum(), 1);

            Queues = [
                new(PlaceType.Queue, 0, 5, 1),
                new(PlaceType.Queue, 0, 5, 1),
                new(PlaceType.Queue, 0, 5, 1)
            ];

            Handlers = [
                new(PlaceType.Handler, 0, 1, 5),
                new(PlaceType.Handler, 0, 1, 5),
                new(PlaceType.Handler, 0, 1, 5)
            ];

            _outsideTransitions = [
                new(TransitionType.StartToHandler,
                    func => Start.Tokens > 0 && Handlers.Any(h => h.Tokens < h.Size),
                    func =>
                    {
                        var handler = Handlers.First(h => h.Tokens == 0);
                        OnGoInvokeTransitionViewNotify?.Invoke(TransitionType.StartToHandler, Handlers.IndexOf(handler));

                        Start.Tokens--;
                        // __фактическихСрабатываний++;
                        handler.Tokens++;
                        // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Заявка добавлена в обработку из источника");
                    }),
                new(TransitionType.StartToQueue,
                    func => Start.Tokens > 0 && Handlers.All(h => h.Tokens == h.Size) && Queues.Any(q => q.Tokens < q.Size),
                    func =>
                    {
                        var queue = Queues.OrderBy(q => q.Tokens).First();
                        OnGoInvokeTransitionViewNotify?.Invoke(TransitionType.StartToQueue, Queues.IndexOf(queue));

                        Start.Tokens--;
                        // __фактическихСрабатываний++;
                        Queues.OrderBy(q => q.Tokens).First().Tokens++;
                        // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Заявка добавлена в очередь из источника");
                    }),
                new(TransitionType.StartToUnprocessed,
                    func => Start.Tokens > 0 && Handlers.All(h => h.Tokens == h.Size) && Queues.All(q => q.Tokens == q.Size),
                    func =>
                    {
                        OnGoInvokeTransitionViewNotify?.Invoke(TransitionType.StartToUnprocessed, 0);

                        Start.Tokens--;
                        // __фактическихСрабатываний++;
                        Unprocessed.Tokens++;
                        // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Заявка добавлена в необработанные из источника");
                    }),
            ];

            _insideTransitions = [
                new(TransitionType.Process,
                    func => Handlers.Any(h => h.Tokens == h.Size),
                    func =>
                    {
                        foreach (var handler in Handlers.Where(h => h.Tokens == h.Size))
                        {
                            if (handler.Time > 0) handler.Time--;
                            // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Заявка обрабатывается...");
                        }
                    }),
                new(TransitionType.HandlerToProcessed,
                    func => Handlers.Any(h => h.Tokens == h.Size && h.Time == 0),
                    func =>
                    {
                        foreach (var handler in Handlers.Where(h => h.Tokens == h.Size && h.Time == 0))
                        {
                            OnGoInvokeTransitionViewNotify?.Invoke(TransitionType.HandlerToProcessed, Handlers.IndexOf(handler));

                            handler.Tokens--;
                            handler.Time = 5;
                            Processed.Tokens++;
                            // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Заявка добавлена в обработанные из обработчика");
                        }
                    }),
                new(TransitionType.QueueToHandler,
                    func => Handlers.Any(h => h.Tokens == 0) && Queues.Any(q => q.Tokens > 0),
                    func =>
                    {
                        foreach (var handler in Handlers.Where(h => h.Tokens == 0))
                        {
                            OnGoInvokeTransitionViewNotify?.Invoke(TransitionType.QueueToHandler, Handlers.IndexOf(handler));

                            if (Queues[Handlers.IndexOf(handler)].Tokens > 0)
                            {
                                Queues[Handlers.IndexOf(handler)].Tokens--;
                                handler.Tokens++;
                                // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Заявка добавлена в обработку из очереди");
                            }
                        }
                    }),
            ];
        }

        public void Update(object? sender, EventArgs e)
        {
            if (!IsFinished)
            {
                if (_iterator < 600)
                {
                    var incomingRequests = _requests[_iterator];
                    // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Сгенерированно заявок: {incomingRequests}");
                    // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Итератор системы: {_iterator}");

                    if (incomingRequests > 0)
                    {
                        // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Сгенерированно заявок: {incomingRequests}");

                        for (var i = 0; i <= incomingRequests; i++)
                        {
                            foreach (var transition in _outsideTransitions)
                            {
                                if (transition.CanFire(this))
                                {
                                    // __предполагаемыхСрабатываний++;
                                    transition.Fire(this);
                                    break;
                                }
                            }
                        }
                    }
                }

                foreach (var transition in _insideTransitions)
                {
                    if (transition.CanFire(this))
                    {
                        transition.Fire(this);
                    }
                }

                _iterator++;

                // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: [system] Фактических срабатываний: {__фактическихСрабатываний}");
                // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: [system] Предполагаемых срабатываний: {__предполагаемыхСрабатываний}");
            }
        }

        public bool IsFinished => _iterator >= _requests.Count &&
                              Queues.All(q => q.Tokens == 0) &&
                              Handlers.All(h => h.Tokens == 0);

        public List<int> Distribute(List<double> loadValues, int requestCount)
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