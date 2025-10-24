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
using static automata7._2.FSM;

namespace automata7._2
{
    public partial class MainWindow : Window
    {
        private Simulator _simulator;

        private Visualizer _visualizer;

        private readonly DispatcherTimer _timer;

        private bool _isRunning;
        private bool _isReset;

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

            _simulator = new Simulator(loadValues, requestCount);

            Loaded += delegate
            {
                _visualizer = new Visualizer(vCanvas, int.Parse(vInterval.Text));
            };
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

                    _simulator.Set(loadValues, requestCount);

                    _timer.Interval = TimeSpan.FromMilliseconds(int.Parse(vInterval.Text));
                    _timer.Tick += _simulator.Update;

                    _visualizer.Set(int.Parse(vInterval.Text));
                    _simulator.OnGoQueueing += _visualizer.GoQueueing;
                    _simulator.OnGoProcessingFromStart += _visualizer.GoProcessingFromStart;
                    _simulator.OnGoProcessingFromQueue += _visualizer.GoProcessingFromQueue;
                    _simulator.OnGoProcessed += _visualizer.GoProcessed;
                    _simulator.OnGoUnprocessed += _visualizer.GoUnprocessed;
                    _simulator.OnMoveQueue += _visualizer.MoveQueue;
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

            _timer.Tick -= _simulator.Update;
            _isReset = true;
            _isRunning = false;

            vLaunch.Content = "Запустить";

            vCanvas.Children.Clear();

            _simulator.OnGoQueueing -= _visualizer.GoQueueing;
            _simulator.OnGoProcessingFromStart -= _visualizer.GoProcessingFromStart;
            _simulator.OnGoProcessingFromQueue -= _visualizer.GoProcessingFromQueue;
            _simulator.OnGoProcessed -= _visualizer.GoProcessed;
            _simulator.OnGoUnprocessed -= _visualizer.GoUnprocessed;
            _simulator.OnMoveQueue -= _visualizer.MoveQueue;
        }
    }

    public class Visualizer
    {
        public Canvas _canvas;
        private double _width;
        private double _height;

        private List<Point> _handlers;
        private List<List<Point>> _queues;
        private Point _start;
        private Point _processed;
        private Point _unprocessed;

        private List<Queue<Request?>> _queueing;
        private List<Request?> _processing;

        private int _animationTime;

        private SemaphoreSlim _queueSemaphore = new(1, 1);

        public class Request(Rectangle rectangle)
        {
            public Rectangle View = rectangle;
            public SemaphoreSlim Semaphore = new(1, 1);
        }

        public Visualizer(Canvas canvas, int time)
        {
            _canvas = canvas;
            _width = canvas.ActualWidth;
            _height = canvas.ActualHeight;

            _handlers = SetHandlers();
            _queues = SetQueues();
            _start = SetStart();
            _processed = SetProcessed();
            _unprocessed = SetUnprocessed();

            _queueing = [];
            for (int i = 0; i < 3; i++)
                _queueing.Add(new Queue<Request?>());

            _processing = [];
            for (int i = 0; i < 3; i++)
                _processing.Add(null);

            _animationTime = time;
        }

        public void Set(int time)
        {
            _animationTime = time;

            _handlers = SetHandlers();
            _queues = SetQueues();
            _start = SetStart();
            _processed = SetProcessed();
            _unprocessed = SetUnprocessed();

            for (int i = 0; i < 3; i++)
                _queueing[i] = new Queue<Request?>();

            for (int i = 0; i < 3; i++)
                _processing[i] = null;
        }

        private Rectangle New(Point position)
        {
            var rectangle = new Rectangle
            {
                Width = 30,
                Height = 30,
                Fill = Brushes.Red
            };

            Canvas.SetLeft(rectangle, position.X - rectangle.Width / 2);
            Canvas.SetTop(rectangle, position.Y - rectangle.Height / 2);
            _canvas.Children.Add(rectangle);
            return rectangle;
        }

        private async Task Move(Request request, Point target)
        {
            await request.Semaphore.WaitAsync(); 

            try
            {
                double elapsedTime = 0;

                double startX = Canvas.GetLeft(request.View);
                double startY = Canvas.GetTop(request.View);

                const int steps = 100;
                double stepX = (target.X - 15 - startX) / steps;
                double stepY = (target.Y - 15 - startY) / steps;

                for (int i = 0; i < steps; i++)
                {
                    elapsedTime += _animationTime / steps;

                    Canvas.SetLeft(request.View, startX + stepX * i);
                    Canvas.SetTop(request.View, startY + stepY * i);

                    await Task.Delay(_animationTime / steps);
                }

                Canvas.SetLeft(request.View, target.X - 15);
                Canvas.SetTop(request.View, target.Y - 15);
            }
            finally
            {
                request.Semaphore.Release();
            }
        }

        public async void GoProcessingFromStart(int index)
        {
            Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: [canvas] Заявка добавлена в обработку из источника");
            _processing[index] = new Request(New(_start));
            await Move(_processing[index], _handlers[index]);
        }

        public async void GoProcessingFromQueue(int index)
        {
            Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: [canvas] Заявка добавлена в обработку из очереди");
            _processing[index] = _queueing[index].Peek();
            await Move(_queueing[index].Dequeue(), _handlers[index]);
        }

        public async void GoQueueing(int index)
        {
            Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: [canvas] Заявка добавлена в очередь");
            var request = new Request(New(_start));
            _queueing[index].Enqueue(request);
            await Move(_queueing[index].Last(), _queues[index][_queueing[index].Count - 1]);
        }

        public async void GoProcessed(int index)
        {
            Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: [canvas] Заявка обработана");
            await Move(_processing[index], _processed);
        }

        public async void GoUnprocessed()
        {
            Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: [canvas] Заявка не обработана");
            var request = new Request(New(_start));
            await Move(request, _unprocessed);
        }

        public async void MoveQueue(int index)
        {
            await _queueSemaphore.WaitAsync();

            try
            {
                Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: [canvas] Очередь перемещается");
                foreach (var item in _queueing[index].ToList())
                    await Move(item, new Point(_handlers[index].X, Canvas.GetTop(item.View) - 45));
            }
            finally
            {
                _queueSemaphore.Release();
            }
        }

        private List<List<Point>> SetQueues()
        {
            var points = new List<List<Point>>();

            for (var i = 0; i < 3; i++)
            {
                var queue = new List<Point>();

                for (var j = 0; j < 5; j++)
                {
                    var point = new Point(_handlers[i].X, _handlers[i].Y + 50 + (45 * j));
                    queue.Add(point);

                    var square = new Rectangle
                    {
                        Width = 40,
                        Height = 40,
                        Fill = Brushes.LightGray,
                    };

                    var left = point.X - square.Width / 2;
                    var top = point.Y - square.Height / 2;

                    Canvas.SetLeft(square, left);
                    Canvas.SetTop(square, top);

                    _canvas.Children.Add(square);
                }

                points.Add(queue);
            }

            return points;
        }

        private List<Point> SetHandlers()
        {
            var points = new List<Point>();

            for (var i = 0; i < 3; i++)
            {
                var point = new Point(_width / 4 + (110 * i), _height / 4);
                points.Add(point);

                var square = new Rectangle
                {
                    Width = 40,
                    Height = 40,
                    Fill = Brushes.Transparent,
                    Stroke = Brushes.Black,
                    StrokeThickness = 2
                };

                var left = point.X - 20;
                var top = point.Y - 20;

                Canvas.SetLeft(square, left);
                Canvas.SetTop(square, top);
                _canvas.Children.Add(square);
            }

            return points;
        }

        private Point SetStart()
        {
            Point point = new(_width - 40, _height - 40);

            Rectangle square = new()
            {
                Width = 40,
                Height = 40,
                Fill = Brushes.LightGray,
            };

            var left = point.X - 20;
            var top = point.Y - 20;

            Canvas.SetLeft(square, left);
            Canvas.SetTop(square, top);
            _canvas.Children.Add(square);

            return point;
        }

        private Point SetUnprocessed()
        {
            var point = new Point(_width - 40, 40);

            var square = new Rectangle()
            {
                Width = 40,
                Height = 40,
                Fill = Brushes.LightGray,
            };

            var left = point.X - 20;
            var top = point.Y - 20;

            Canvas.SetLeft(square, left);
            Canvas.SetTop(square, top);
            _canvas.Children.Add(square);

            return point;
        }

        private Point SetProcessed()
        {
            Point point = new(40, 40);

            Rectangle square = new()
            {
                Width = 40,
                Height = 40,
                Fill = Brushes.LightGray,
            };

            double left = point.X - 20;
            double top = point.Y - 20;

            Canvas.SetLeft(square, left);
            Canvas.SetTop(square, top);
            _canvas.Children.Add(square);

            return point;
        }
    }

    public delegate void GoProcessingFromStartNotify(int index);

    public delegate void GoProcessingFromQueueNotify(int index);

    public delegate void GoQueueNotify(int index);

    public delegate void GoProcessedNotify(int index);

    public delegate void GoUnprocessedNotify();

    public delegate void MoveQueueNotify(int index);

    public class FSM
    {
        public enum State { Processing, Queueing, Processed, Unprocessed }

        public class Request(State state)
        {
            public State State = state;
            public int Duration = 5;
        }

        private List<Queue<Request?>> _queueingRequests;
        private List<Request?> _processingRequest;

        public event GoProcessingFromStartNotify? OnGoProcessingFromStart;
        public event GoProcessingFromQueueNotify? OnGoProcessingFromQueue;
        public event GoQueueNotify? OnGoQueueing;
        public event GoProcessedNotify? OnGoProcessed;
        public event GoUnprocessedNotify? OnGoUnprocessed;
        public event MoveQueueNotify? OnMoveQueue;

        public FSM()
        {
            _queueingRequests = [
                new Queue<Request?>(5),
                new Queue<Request?>(5),
                new Queue<Request?>(5)
                ];

            _processingRequest = new List<Request?>(3);
            for (var i = 0; i < 3; i++)
                _processingRequest.Add(null);
        }
        
        private void Push()
        {
            var i = _processingRequest.FindIndex(request => request == null);

            if (i != -1)
            {
                _processingRequest[i] = new Request(State.Processing);
                OnGoProcessingFromStart?.Invoke(i);
                Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Заявка добавлена в обработку");
            }
            else
            {
                i = _queueingRequests
                    .Select((queue, index) => new { Index = index, queue.Count })
                    .Where(x => x.Count < 5)
                    .OrderBy(x => x.Count)
                    .FirstOrDefault()?.Index ?? -1;

                if (i != -1)
                {
                    _queueingRequests[i].Enqueue(new Request(State.Queueing));
                    OnGoQueueing?.Invoke(i);
                    Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Заявка добавлена в очередь");
                }
                else
                {
                    OnGoUnprocessed?.Invoke();
                    Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Заявка не обработана");
                }
            }
        }

        public void Update(int requestCount)
        {
            for (var i = 0; i < requestCount; i++)
            {
                Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Заявка добавлена в систему");
                Push();
            }

            for (var i = 0; i < _processingRequest.Count; i++)
            {
                if (_processingRequest[i] != null)
                {
                    _processingRequest[i].Duration--;

                    if (_processingRequest[i].Duration == 0)
                    {
                        OnGoProcessed?.Invoke(i);
                        Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Заявка обработана");

                        if (_queueingRequests[i].Count > 0)
                        {
                            _processingRequest[i] = _queueingRequests[i].Dequeue();
                            OnGoProcessingFromQueue?.Invoke(i);
                            OnMoveQueue?.Invoke(i);
                            Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Заявка добавлена в обработку");
                        }
                        else
                        {
                            _processingRequest[i] = null;
                            Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Обработчик освободился");
                        }
                    }
                }
            }
        }

        public void Reset()
        {
            foreach (var queue in _queueingRequests)
                queue.Clear();

            for (int i = 0; i < _processingRequest.Count; i++)
                _processingRequest[i] = null;
        }
    }

    public class Simulator
    {
        private List<int> _requests;
        private int _iterator;
        private FSM _fsm;

        public event GoProcessingFromStartNotify? OnGoProcessingFromStart
        {
            add { _fsm.OnGoProcessingFromStart += value; }
            remove { _fsm.OnGoProcessingFromStart -= value; }
        }

        public event GoProcessingFromQueueNotify? OnGoProcessingFromQueue
        {
            add { _fsm.OnGoProcessingFromQueue += value; }
            remove { _fsm.OnGoProcessingFromQueue -= value; }
        }

        public event GoQueueNotify? OnGoQueueing
        {
            add { _fsm.OnGoQueueing += value; }
            remove { _fsm.OnGoQueueing -= value; }
        }

        public event GoProcessedNotify? OnGoProcessed
        {
            add { _fsm.OnGoProcessed += value; }
            remove { _fsm.OnGoProcessed -= value; }
        }

        public event GoUnprocessedNotify? OnGoUnprocessed
        {
            add { _fsm.OnGoUnprocessed += value; }
            remove { _fsm.OnGoUnprocessed -= value; }
        }

        public event MoveQueueNotify? OnMoveQueue
        {
            add { _fsm.OnMoveQueue += value; }
            remove { _fsm.OnMoveQueue -= value; }
        }

        public Simulator(List<double> loadValues, int requestCount)
        {
            _requests = Distribute(loadValues, requestCount);
            _iterator = 0;
            _fsm = new FSM();
        }

        public void Set(List<double> loadValues, int requestCount)
        {
            _requests = Distribute(loadValues, requestCount);
            _iterator = 0;
            _fsm.Reset();
        }

        public void Update(object? sender, EventArgs e)
        {
            // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Автомат на итерации № {_iterator}");
            _fsm.Update(_requests[_iterator++]);
        }

        private List<int> Distribute(List<double> loadValues, int requestCount)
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