using System.CodeDom;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Reflection;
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

namespace automata9
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Simulator _simulator;

        public MainWindow()
        {
            InitializeComponent();

            Loaded += delegate
            {
                _simulator = new(vCanvas);
            };
        }

        private void Launch_Click(object sender, MouseButtonEventArgs e)
        {
            // Debug.WriteLine($"{DateTime.Now:hh:mm:ss}: Левая кнопка нажата");
        }

        private void Reset_Click(object sender, MouseButtonEventArgs e)
        {
            // Debug.WriteLine($"{DateTime.Now:hh:mm:ss}: Правая кнопка нажата");
        }
    }

    public class Simulator
    {
        private List<Point> _eatingSagesPositions = [];
        private List<Point> _thinkingSagePositions = [];
        private List<Point> _chopsticksPositions = [];

        private List<Place> _eatingSages = [];
        private List<Place> _thinkingSages = [];
        private List<Place> _chopsticks = [];

        private List<Transition> _transitions = [];

        private Random _random = new();

        public Simulator(Canvas canvas)
        {
            Set(canvas);
        }

        public void Set(Canvas canvas)
        {
            var width = canvas.ActualWidth;
            var height = canvas.ActualHeight;

            _eatingSagesPositions = [
                new Point(width / 2, height / 4 - 40),                      // Верхний
                new Point(width / 4, height - height / 4 - 40),             // Левый
                new Point(width - width / 4, height - height / 4 - 40)      // Правый
                ];

            _thinkingSagePositions = [
                new Point(width / 2, height / 4 + 100 - 40),                           // Верхний
                new Point(width / 4 + 80, height - height / 4 - 60 - 40),              // Левый
                new Point(width - width / 4 - 80, height - height / 4 - 60 - 40)       // Правый
                ];

            _chopsticksPositions = [
                new Point((_eatingSagesPositions[0].X + _eatingSagesPositions[1].X) / 2 - 100,
                            (_eatingSagesPositions[0].Y + _eatingSagesPositions[1].Y) / 2 - 30 - 40),       // Левый
                new Point((_eatingSagesPositions[0].X + _eatingSagesPositions[2].X) / 2 + 100,
                            (_eatingSagesPositions[0].Y + _eatingSagesPositions[2].Y) / 2 - 30 - 40),       // Правый
                new Point((_eatingSagesPositions[1].X + _eatingSagesPositions[2].X) / 2,
                            (_eatingSagesPositions[2].Y + _eatingSagesPositions[2].Y) / 2 + 100 - 40),      // Нижний
                ];

            _eatingSages = [
                new Place(canvas, _eatingSagesPositions[0], PlaceType.SageIsEating, 0),
                new Place(canvas, _eatingSagesPositions[1], PlaceType.SageIsEating, 0),
                new Place(canvas, _eatingSagesPositions[2], PlaceType.SageIsEating, 0)
                ];

            _thinkingSages = [
                new Place(canvas, _thinkingSagePositions[0], PlaceType.SageIsThinking, 1),
                new Place(canvas, _thinkingSagePositions[1], PlaceType.SageIsThinking, 1),
                new Place(canvas, _thinkingSagePositions[2], PlaceType.SageIsThinking, 1)
                ];

            _chopsticks = [
                new Place(canvas, _chopsticksPositions[0], PlaceType.Chopstick, 1),
                new Place(canvas, _chopsticksPositions[1], PlaceType.Chopstick, 1),
                new Place(canvas, _chopsticksPositions[2], PlaceType.Chopstick, 1)
                ];

            _transitions = [
                new(canvas, new Point(_eatingSagesPositions[0].X - 10, _eatingSagesPositions[0].Y),
                    new Point(_thinkingSagePositions[0].X - 10, _thinkingSagePositions[0].Y), TransitionType.ThinkingToEating,
                    func => _thinkingSages[0].IsBusy() && _chopsticks[0].IsBusy() && _chopsticks[1].IsBusy() && _random.Next(1, 5) == 1,
                    func =>
                    {
                        _chopsticks[0]--;
                        _chopsticks[1]--;
                        _thinkingSages[0]--;
                        _eatingSages[0]++;
                    }), // 1-й монах думал и начал кушать
                new(canvas, new Point(_eatingSagesPositions[0].X + 10, _eatingSagesPositions[0].Y),
                    new Point(_thinkingSagePositions[0].X + 10, _thinkingSagePositions[0].Y), TransitionType.EatingToThinking,
                    func => _eatingSages[0].IsBusy() && _random.Next(1, 5) == 1,
                    func =>
                    {
                        _chopsticks[0]++;
                        _chopsticks[1]++;
                        _thinkingSages[0]++;
                        _eatingSages[0]--;
                    }), // 1-й монах кушал и начал думать
                new(canvas, new Point(_eatingSagesPositions[1].X - 10, _eatingSagesPositions[1].Y - 10),
                    new Point(_thinkingSagePositions[1].X - 10, _thinkingSagePositions[1].Y - 10), TransitionType.ThinkingToEating,
                    func => _thinkingSages[1].IsBusy() && _chopsticks[0].IsBusy() && _chopsticks[2].IsBusy() && _random.Next(1, 5) == 1,
                    func =>
                    {
                        _chopsticks[0]--;
                        _chopsticks[2]--;
                        _thinkingSages[1]--;
                        _eatingSages[1]++;
                    }), // 2-й монах думал и начал кушать
                new(canvas, new Point(_eatingSagesPositions[1].X + 10, _eatingSagesPositions[1].Y + 10),
                    new Point(_thinkingSagePositions[1].X + 10, _thinkingSagePositions[1].Y + 10), TransitionType.EatingToThinking,
                    func => _eatingSages[0].IsBusy() && _random.Next(1, 5) == 1,
                    func =>
                    {
                        _chopsticks[0]++;
                        _chopsticks[2]++;
                        _thinkingSages[1]++;
                        _eatingSages[1]--;
                    }), // 2-й монах кушал и начал думать
                new(canvas, new Point(_eatingSagesPositions[2].X - 10, _eatingSagesPositions[2].Y + 10),
                    new Point(_thinkingSagePositions[2].X - 10, _thinkingSagePositions[2].Y + 10), TransitionType.ThinkingToEating,
                    func => _thinkingSages[0].IsBusy() && _chopsticks[1].IsBusy() && _chopsticks[2].IsBusy() && _random.Next(1, 5) == 1,
                    func =>
                    {
                        _chopsticks[1]--;
                        _chopsticks[2]--;
                        _thinkingSages[2]--;
                        _eatingSages[2]++;
                    }), // 3-й монах думал и начал кушать
                new(canvas, new Point(_eatingSagesPositions[2].X + 10, _eatingSagesPositions[2].Y - 10),
                    new Point(_thinkingSagePositions[2].X + 10, _thinkingSagePositions[2].Y - 10), TransitionType.EatingToThinking,
                    func => _eatingSages[0].IsBusy() && _random.Next(1, 5) == 1,
                    func =>
                    {
                        _chopsticks[1]++;
                        _chopsticks[2]++;
                        _thinkingSages[2]++;
                        _eatingSages[2]--;
                    }), // 3-й монах кушал и начал думать)
                ];

            foreach (var item in _eatingSages)
                item.UpdateView(canvas);

            foreach (var item in _thinkingSages)
                item.UpdateView(canvas);

            foreach (var item in _chopsticks)
                item.UpdateView(canvas);
        }
    }

    public enum TransitionType
    {
        EatingToThinking,
        ThinkingToEating,
        ChopstickToEating,
        EatingToChopstick
    }

    public class Transition
    {
        public TransitionType Type;
        public Func<Simulator, bool> CanFire;
        public Action<Simulator> Fire;

        private Line _line;
        private Ellipse _trigger;

        public Transition(Canvas canvas, Point start, Point end, TransitionType type,
            Func<Simulator, bool> canFire, Action<Simulator> fire)
        {
            Type = type;
            CanFire = canFire;
            Fire = fire;

            _line = new()
            {
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                X1 = start.X,
                Y1 = start.Y,
                X2 = end.X,
                Y2 = end.Y
            };

            canvas.Children.Add(_line);

            _trigger = new()
            {
                Width = 10,
                Height = 10,
                Stroke = Brushes.Black,
                StrokeThickness = 1,
                Fill = Brushes.White
            };

            Canvas.SetLeft(_trigger, (start.X + end.X) / 2 - 5);
            Canvas.SetTop(_trigger, (start.Y + end.Y) / 2 - 5);
            canvas.Children.Add(_trigger);
        }

        public async Task Invoke()
        {
            // Debug.WriteLine($"{DateTime.Now:HH:mm:ss}: Произошёл переход");

            await _trigger.Dispatcher.InvokeAsync(() =>
            {
                _trigger.Fill = Brushes.Red;
            });

            await Task.Delay(50);

            await _trigger.Dispatcher.InvokeAsync(() =>
            {
                _trigger.Fill = Brushes.White;
            });
        }
    }

    public enum PlaceType
    {
        SageIsEating,
        SageIsThinking,
        Chopstick
    }

    public class Place
    {
        public PlaceType Type;
        public int Token;

        public bool IsBusy() => Token == 1;

        private Ellipse _placeView;
        private Ellipse _tokenView;
        private Point _position;

        public double X { get => _position.X; set => _position.X = value; }
        public double Y { get => _position.Y; set => _position.Y = value; }

        public Place(Canvas canvas, Point point, PlaceType type, int token)
        {
            Type = type;
            Token = token;

            _position = point;

            _placeView = new()
            {
                Width = 50,
                Height = 50,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Fill = Brushes.White
            };

            Canvas.SetLeft(_placeView, _position.X - 25);
            Canvas.SetTop(_placeView, _position.Y - 25);
            canvas.Children.Add(_placeView);

            if (token == 1)
            {
                _tokenView = new()
                {
                    Width = 14,
                    Height = 14,
                    Fill = Brushes.Black
                };
            }
            else
            {
                _tokenView = new()
                {
                    Width = 14,
                    Height = 14,
                    Fill = Brushes.White
                };
            }

            Canvas.SetLeft(_tokenView, _position.X - 7);
            Canvas.SetTop(_tokenView, _position.Y - 7);
            canvas.Children.Add(_tokenView);
        }

        public void UpdateView(Canvas canvas)
        {
            canvas.Children.Remove(_placeView);
            canvas.Children.Remove(_tokenView);
            canvas.Children.Add(_placeView);
            canvas.Children.Add(_tokenView);
        }

        public void Switch()
        {
            if (_tokenView.Fill == Brushes.Black)
                _tokenView.Fill = Brushes.White;
            else
                _tokenView.Fill = Brushes.Black;
        }

        public static Place operator ++(Place place)
        {
            if (place.Token == 0)
            {
                place.Token++;
                place.Switch();
            }
            return place;
        }

        public static Place operator --(Place place)
        {
            if (place.Token == 1)
            {
                place.Token--;
                place.Switch();
            }
            return place;
        }
    }
}