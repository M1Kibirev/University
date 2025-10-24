using System.Collections.Concurrent;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace automata7._1
{
    public class ConcurrentList<T>
    {
        private readonly List<T> _list = new List<T>();
        private readonly object _lock = new object();

        public void Add(T item)
        {
            lock (_lock)
            {
                _list.Add(item);
            }
        }

        public bool Remove(T item)
        {
            lock (_lock)
            {
                return _list.Remove(item);
            }
        }

        public void Clear()
        {
            lock (_lock)
            {
                _list.Clear();
            }
        }

        public T this[int index]
        {
            get
            {
                lock (_lock)
                {
                    return _list[index];
                }
            }
            set
            {
                lock (_lock)
                {
                    _list[index] = value;
                }
            }
        }

        public int Count
        {
            get
            {
                lock (_lock)
                {
                    return _list.Count;
                }
            }
        }

        public List<T> ToList()
        {
            lock (_lock)
            {
                return new List<T>(_list);
            }
        }
    }

    public partial class MainWindow : Window
    {
        private const int HOUR_IN_SHIFT = 10;

        // -----

        private DispatcherTimer mTimer;
        private bool mRunning;

        private Simulator? mSimulator;

        private Visualizer mVisualizer;

        public MainWindow()
        {
            InitializeComponent();

            // 200 миллисекунд реального времени = 1 минута виртуального
            mTimer = new() { Interval = TimeSpan.FromMilliseconds(500) };

            mRunning = false;

            List<double> loadValues = [];

            for (var hour = 0; hour < HOUR_IN_SHIFT; hour++)
            {
                TextBox textBox = ((TextBox)FindName("vLoad" + hour));
                loadValues.Add(double.Parse(textBox.Text));
            }

            int requestCount = int.Parse(vRequestCount.Text);

            mSimulator = new(loadValues, requestCount);

            mTimer.Tick += mSimulator.Update;
            mTimer.Tick += mSimulator.Generator.Update;
            mTimer.Tick += MTimer_Tick;

            Loaded += delegate
            {
                mVisualizer = new Visualizer(vCanvas, mSimulator.HandlerCount());
                mSimulator.OnRequestToQueueNotify += mVisualizer.RequestToQueue;
                mSimulator.OnRequestToUnprocessedNotify += mVisualizer.RequestToUnprocessed;
                mSimulator.OnRequestInQueueNotify += mVisualizer.RequestsInQueue;
            };
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            if (!mRunning)
            {
                // 200 миллисекунд реального времени = 1 минута виртуального
                mTimer = new() { Interval = TimeSpan.FromMilliseconds(500) };

                mRunning = false;

                List<double> loadValues = [];

                for (var hour = 0; hour < HOUR_IN_SHIFT; hour++)
                {
                    TextBox textBox = ((TextBox)FindName("vLoad" + hour));
                    loadValues.Add(double.Parse(textBox.Text));
                }

                int requestCount = int.Parse(vRequestCount.Text);

                mSimulator = new(loadValues, requestCount);

                mTimer.Tick += mSimulator.Update;
                mTimer.Tick += mSimulator.Generator.Update;
                mTimer.Tick += MTimer_Tick;

                mVisualizer = new Visualizer(vCanvas, mSimulator.HandlerCount());
                mSimulator.OnRequestToQueueNotify += mVisualizer.RequestToQueue;
                mSimulator.OnRequestToUnprocessedNotify += mVisualizer.RequestToUnprocessed;
                mSimulator.OnRequestInQueueNotify += mVisualizer.RequestsInQueue;

                vStartStop.Content = "Остановить";
                Start();
                mRunning = true;
            }
            else if (mRunning && mSimulator != null)
            {
                vStartStop.Content = "Запустить";
                Stop();
                mRunning = false;
                vCanvas.Children.Clear();
                currentTime = TimeSpan.FromHours(10);
            }
        }

        private TimeSpan currentTime = TimeSpan.FromHours(10);

        private void MTimer_Tick(object? sender, EventArgs e)
        {
            currentTime = currentTime.Add(TimeSpan.FromMinutes(1));
            vTime.Content = $"{currentTime:hh\\:mm}";
        }

        private void Start()
        {
            mTimer.Start();
        }

        private void Stop()
        {
            mTimer.Stop();
        }
    }

    public class Visualizer
    {
        // Параметры графической сцены
        public Canvas mCanvas;
        private double mWidth;
        private double mHeight;

        // Позиции обработчиков
        private List<Point> mHandlersPositions;
        // Позиция начала
        private Point mStartPosition;
        // Позиция для необработанных заявок
        private Point mUnprocessedPosition;

        // Позиции в очереди
        private List<List<Point>> mQueuesPostitions;

        public Visualizer(Canvas canvas, int queueSize)
        {
            mCanvas = canvas;
            mWidth = canvas.ActualWidth;
            mHeight = canvas.ActualHeight;

            mHandlersPositions = SetAndDrawHandlers(queueSize);
            mStartPosition = SetAndDrawStart();
            mUnprocessedPosition = SetAndDrawUnprocessed();
            mQueuesPostitions = SetAndDrawQueues(mHandlersPositions);

            mRequests = new ConcurrentList<Queue<Rectangle>>();
            for (int i = 0; i < queueSize; i++)
            {
                mRequests.Add(new Queue<Rectangle>());
            }
        }

        private Rectangle CreateRequestVisual(Point position)
        {
            Rectangle rectangle = new Rectangle
            {
                Width = 30,
                Height = 30,
                Fill = Brushes.Red
            };
            Canvas.SetLeft(rectangle, position.X - rectangle.Width / 2);
            Canvas.SetTop(rectangle, position.Y - rectangle.Height / 2);
            return rectangle;
        }

        private bool AreAllQueuesFull()
        {
            foreach (var queue in mRequests.ToList())
            {
                if (queue.Count != 5)
                {
                    return false;
                }
            }
            return true;
        }

        private ConcurrentList<Queue<Rectangle>> mRequests;

        // Отрисовка пути заявки до очереди
        public async void RequestToQueue(int queueIndex, int posIndex)
        {
            Rectangle request = CreateRequestVisual(mStartPosition);
            mRequests[queueIndex].Enqueue(request);
            mCanvas.Children.Add(request);

            if (AreAllQueuesFull())
                await MoveRequestAsync(request, new Point(mUnprocessedPosition.X - 15, mUnprocessedPosition.Y - 15));
            else
                await MoveRequestAsync(request, new Point (mHandlersPositions[queueIndex].X - 15, mHandlersPositions[queueIndex].Y - 15 + 50 + (45 * (mRequests[queueIndex].Count - 1))));
            
            if (mProcessingRequest[queueIndex] == null)
                RequestsInQueue(queueIndex);
        }

        private async Task MoveRequestAsync(Rectangle request, Point targetPosition)
        {
            double animationDuration = 200;
            double elapsedTime = 0;

            // Получение начальной позиции
            double startX = Canvas.GetLeft(request);
            double startY = Canvas.GetTop(request);

            // Промежуточное значение для перемещения (разделение координат на 100 шагов)
            const int steps = 100;
            double stepX = (targetPosition.X - startX) / steps;
            double stepY = (targetPosition.Y - startY) / steps;

            // Перемещение прямоугольника шаг за шагом
            for (int i = 0; i < steps; i++)
            {
                // Увеличиваем прошедшее время
                elapsedTime += animationDuration / steps;

                // Устанавливаем новые координаты
                Canvas.SetLeft(request, startX + stepX * i);
                Canvas.SetTop(request, startY + stepY * i);

                // Ждем небольшой промежуток времени перед следующим шагом
                await Task.Delay((int)(animationDuration / steps));
            }

            // Устанавливаем окончательную позицию
            Canvas.SetLeft(request, targetPosition.X);
            Canvas.SetTop(request, targetPosition.Y);
        }

        private Rectangle?[] mProcessingRequest = [null, null, null];

        // Отрисовка пути заявок по очереди
        public async void RequestsInQueue(int queueIndex)
        {
            if (mProcessingRequest?[queueIndex] != null)
                if (Canvas.GetTop(mProcessingRequest[queueIndex]) - mHandlersPositions[queueIndex].Y < 50)
                {
                    await MoveRequestAsync(mProcessingRequest[queueIndex], new Point(mUnprocessedPosition.X - 15, mUnprocessedPosition.Y - 15));
                    mProcessingRequest[queueIndex] = null;
                }

            if (mProcessingRequest[queueIndex] == null)
            {
                if (mRequests[queueIndex].Count != 0)
                {
                    if (Canvas.GetTop(mRequests[queueIndex].Peek()) - mQueuesPostitions[queueIndex][0].Y < 50)
                    {
                        await MoveRequestAsync(mRequests[queueIndex].Peek(), new Point(Canvas.GetLeft(mRequests[queueIndex].Peek()), Canvas.GetTop(mRequests[queueIndex].Peek()) - 50));
                        mRequests[queueIndex].TryDequeue(out mProcessingRequest[queueIndex]);
                    }
                }

                foreach (var item in mRequests[queueIndex].ToList())
                {
                    if (item != null)
                        await MoveRequestAsync(item, new Point(Canvas.GetLeft(item), Canvas.GetTop(item) - 45));
                }
            }
        }

        // Отрисовка ухода заявки в необработанные
        public async void RequestToUnprocessed()
        {
            Rectangle request = CreateRequestVisual(mStartPosition);
            mCanvas.Children.Add(request);

            await MoveRequestAsync(request, new Point(mUnprocessedPosition.X - 15, mUnprocessedPosition.Y - 15));
        }

        // Отрисовка позиций в очередях
        private List<List<Point>> SetAndDrawQueues(List<Point> mHandlersPositions)
        {
            List<List<Point>> points = new List<List<Point>>(mHandlersPositions.Count);

            for (var i = 0; i < mHandlersPositions.Count; i++)
            {
                List<Point> queue = new List<Point>();

                for (var j = 0; j < 5; j++)
                {
                    Point point = new Point(mHandlersPositions[i].X, mHandlersPositions[i].Y + 50 + (45 * j));
                    queue.Add(point);

                    Rectangle square = new Rectangle
                    {
                        Width = 40,
                        Height = 40,
                        Fill = Brushes.LightGray,
                    };

                    double left = point.X - square.Width / 2;
                    double top = point.Y - square.Height / 2;

                    Canvas.SetLeft(square, left);
                    Canvas.SetTop(square, top);

                    mCanvas.Children.Add(square);
                }

                points.Add(queue);
            }

            return points;
        }

        // Отрисовка позиции для необработанных заявок
        private Point SetAndDrawUnprocessed()
        {
            Point point = new(mWidth - 40, 40);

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
            mCanvas.Children.Add(square);

            return point;
        }

        // Отрисовка начальной позиции для необработанных заявок
        private Point SetAndDrawStart()
        {
            Point point = new(mWidth - 40, mHeight - 40);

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
            mCanvas.Children.Add(square);

            return point;
        }

        // Отрисовка позиций обработчиков
        private List<Point> SetAndDrawHandlers(int queueSize)
        {
            List<Point> handlers = [];

            for (var i = 0; i < queueSize; i++)
            {
                Point point = new(60 + (160 * i), mHeight / 3);
                handlers.Add(point);

                Rectangle square = new Rectangle
                {
                    Width = 40,
                    Height = 40,
                    Fill = Brushes.Transparent,
                    Stroke = Brushes.Black,
                    StrokeThickness = 2
                };

                double left = point.X - 20;
                double top = point.Y - 20;

                Canvas.SetLeft(square, left);
                Canvas.SetTop(square, top);
                mCanvas.Children.Add(square);
            }

            return handlers;
        }
    }

    public class FSM(Action? state)
    {
        private Action? mState = state;
        public Action? State { get { return mState; } set { State = value; } }

        public void Set(Action state) { mState = state; }

        public void Update() { mState?.Invoke(); }
    }

    public class Handler
    {
        private const int QUEUE_SIZE = 5;

        // -----

        public ConcurrentQueue<Request> mQueue;

        public Request? mRequest;

        public FSM mFsm;

        public int mIndexOfHandler;

        public Handler(int index)
        {
            mQueue = new();
            mRequest = null;
            mFsm = new(Free);
            mIndexOfHandler = index;
        }

        // Событие окончания обработки
        public delegate void RequestIsProcessedNotify(Request request, int index);

        // Объявление события
        public event RequestIsProcessedNotify? OnRequestIsProcessedNotify;

        public bool TryEnqueue(Request request)
        {
            if (mQueue.Count != QUEUE_SIZE)
            {
                mQueue.Enqueue(request);
                return true;
            }
            else
                return false;
        }

        public void Update()
        {
            mFsm.Update();
        }

        public Action Busy => () =>
        {
            mRequest?.Process();
            if (mRequest?.Duration == 0)
            {
                mFsm.Set(Free);
                OnRequestIsProcessedNotify?.Invoke(mRequest, mIndexOfHandler);
                mRequest = null;
            }
        };

        public Action Free => () =>
        {
            if (mQueue.Count != 0)
            {
                mQueue.TryDequeue(out mRequest);
                mFsm.Set(Busy);
            }
        };
    }

    public class Simulator
    {
        private const int MINUTES_IN_SHIFT = 600;

        // -----

        private Generator mGenerator;
        public Generator Generator { get { return mGenerator; } set { mGenerator = value; } }

        private List<Request> mProcessedRequests;
        private List<Request> mUnprocessedRequest;

        public List<Handler> mHandlers;
        public int HandlerCount() => mHandlers.Count;

        // -----

        // Событие входа в очередь
        public delegate void RequestToQueueNotify(int queueIndex, int positionIndex);

        // Объявление события
        public event RequestToQueueNotify? OnRequestToQueueNotify;

        // Событие ухода в необработанные
        public delegate void RequestToUnprocessedNotify();

        // Объявление события
        public event RequestToUnprocessedNotify? OnRequestToUnprocessedNotify;

        // Событие перемещения заявок по очереди
        public delegate void RequestInQueueNotify(int queueIndex);

        // Объявление события
        public event RequestInQueueNotify? OnRequestInQueueNotify;

        public Simulator(List<double> loadValues, int requestCount)
        {
            mGenerator = new(loadValues, requestCount);

            mProcessedRequests = [];
            mUnprocessedRequest = [];

            mHandlers = [new(0), new(1), new(2)];

            foreach(var handler in mHandlers)
                handler.OnRequestIsProcessedNotify += GoToProcessed;
        }

        public void GoToProcessed(Request request, int index)
        {
            mProcessedRequests.Add(request);
            OnRequestInQueueNotify?.Invoke(index);
        }

        public void Update(object? sender, EventArgs e)
        {
            if (mGenerator.RequestQueue.Count != 0)
            {
                mGenerator.RequestQueue.TryDequeue(out Request? request);

                Handler? handler = GetMinimum();
                if (request != null)
                {
                    if (handler.TryEnqueue(request))
                    {
                        OnRequestToQueueNotify?.Invoke(mHandlers.IndexOf(handler), handler.mQueue.Count);
                    }
                    else
                    {
                        OnRequestToUnprocessedNotify?.Invoke();
                        mUnprocessedRequest.Add(request);
                    }
                }
            }

            foreach (var handler in mHandlers)
                handler.Update();
        }

        public Handler? GetMinimum() =>
            mHandlers.FirstOrDefault(h => h.mQueue.IsEmpty) 
            ?? mHandlers.OrderBy(h => h.mQueue.Count).FirstOrDefault();
    }

    public class Generator
    {
        private const int MINUTES_IN_SHIFT = 600;
        private const int MINUTES_IN_HOUR = 60;

        // -----

        private ConcurrentQueue<Request> mRequestQueue;
        public ConcurrentQueue<Request> RequestQueue { get { return mRequestQueue; } set { mRequestQueue = value; } }

        private int mRequestCount;
        public int RequestCount { get { return mRequestCount; } set { mRequestCount = value; } }

        // -----

        private List<int> mLoadValues;
        private int mLoadIndex;

        // -----

        private readonly Random mRandom;

        public Generator(List<double> loadValues, int requestCount)
        {
            mRequestQueue = [];

            mRandom = new();

            mLoadValues = Distribute(loadValues, requestCount);
            mLoadIndex = 0;

            mRequestCount = requestCount;
        }

        // Распределить заявки
        private List<int> Distribute(List<double> loadValues, int requestCount)
        {
            List<int> load = new(new int[MINUTES_IN_SHIFT]);

            for (int hour = 0; hour < loadValues.Count; hour++)
            {
                int start = hour * MINUTES_IN_HOUR;
                int stop = start + MINUTES_IN_HOUR - 1;
                int requestInHour = (int)(requestCount * loadValues[hour]);

                for (int request = 0; request < requestInHour; request++)
                    load[mRandom.Next(start, stop)]++;
            }

            return load;
        }

        public void Update(object? sender, EventArgs e)
        {
            for (int i = 0; i < mLoadValues[mLoadIndex]; i++)
                mRequestQueue.Enqueue(new Request(mRandom.Next(7, 10)));

            mLoadIndex++;
        }
    }

    public class Request(int duration)
    {
        private int mDuration = duration;
        public int Duration { get { return mDuration; } private set { mDuration = value >= 0 ? value : 0; } }

        public void Process() => mDuration--;
    }
}