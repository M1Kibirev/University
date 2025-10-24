using System;
using System.Numerics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace automata9._1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Simulator _simulator;

        private DispatcherTimer _timer = new();

        private Ellipse _status;

        public MainWindow()
        {
            InitializeComponent();

            _status = new()
            {
                Width = 40,
                Height = 40,
                Stroke = Brushes.Red,
                StrokeThickness = 2
            };

            Loaded += delegate
            {
                Canvas.SetLeft(_status, vCanvas.ActualWidth / 2 - 20);
                Canvas.SetTop(_status, vCanvas.ActualHeight / 2 - 20);
                vCanvas.Children.Add(_status);

                _simulator = new(vCanvas);

                _timer.Interval = TimeSpan.FromSeconds(1);
                _timer.Tick += _simulator.Update;
            };
        }

        private void Start_Click(object sender, MouseButtonEventArgs e)
        {
            _status.Stroke = Brushes.Green;
            _timer.Start();
        }

        private void Stop_Click(object sender, MouseButtonEventArgs e)
        {
            _status.Stroke = Brushes.Red;
            _timer.Stop();
        }
    }

    public class Simulator
    {
        private List<Point> _eatingSagesPositions;
        private List<Point> _thinkingSagesPositions;
        private List<Point> _chopsticksPositions;

        private List<Place> _eatingSages;
        private List<Place> _thinkingSages;
        private List<Place> _chopsticks;

        private List<Transition> _transitions;

        private Random _random;

        public Simulator(Canvas canvas)
        {
            _random = new();

            _eatingSagesPositions = [
                new Point(649, 578),
                new Point(291, 694),
                new Point( 70, 390),
                new Point(291,  86),
                new Point(649,202),
                ];

            _thinkingSagesPositions = [
                new Point(554, 492),
                new Point(326, 584),
                new Point(180, 390),
                new Point(326, 195),
                new Point(554, 287)
                ];

            _chopsticksPositions = [
                new Point(640, 390),
                new Point(467, 628),
                new Point(188, 537),
                new Point(188, 243),
                new Point(467, 152),
                ];

            _eatingSages = [
                new(false),
                new(false),
                new(false),
                new(false),
                new(false)
                ];

            _thinkingSages = [
                new(true),
                new(true),
                new(true),
                new(true),
                new(true)
                ];

            _chopsticks = [
                new(true),
                new(true),
                new(true),
                new(true),
                new(true)
                ];
            
            var thinkingToEatingPositions = new Point[_thinkingSagesPositions.Count];
            for (int i = 0; i < _thinkingSagesPositions.Count; i++)
            {
                var middleX = (_eatingSagesPositions[i].X + _thinkingSagesPositions[i].X) / 2;
                var middleY = (_eatingSagesPositions[i].Y + _thinkingSagesPositions[i].Y) / 2;
                thinkingToEatingPositions[i] = new(middleX, middleY);
            }


            var eatingToThinkingPositions = new Point[_eatingSagesPositions.Count];

            for (int i = 0; i < _eatingSagesPositions.Count; i++)
            {
                var dx = _eatingSagesPositions[i].X - 390;
                var dy = _eatingSagesPositions[i].Y - 390;

                var perpX = -dy;
                var perpY = dx;

                double length = Math.Sqrt(perpX * perpX + perpY * perpY);
                double unitX = perpX / length;
                double unitY = perpY / length;

                double offsetX = unitX * 90;
                double offsetY = unitY * 90;

                int newX = (int)Math.Round(_eatingSagesPositions[i].X + offsetX);
                int newY = (int)Math.Round(_eatingSagesPositions[i].Y + offsetY);
                eatingToThinkingPositions[i] = new Point(newX, newY);
            }

            _transitions = [
                new Transition(
                    TransitionType.EatingToThinking,
                    sim => sim._eatingSages[0].Token && _random.Next(1, 10) == 1,
                    sim =>
                    {
                        sim._eatingSages[0].Update();
                        sim._thinkingSages[0].Update();
                        sim._chopsticks[0].Update();
                        sim._chopsticks[1].Update();
                    }),
                new Transition(
                    TransitionType.EatingToThinking,
                    sim => sim._eatingSages[1].Token && _random.Next(1, 10) == 1,
                    sim =>
                    {
                        sim._eatingSages[1].Update();
                        sim._thinkingSages[1].Update();
                        sim._chopsticks[1].Update();
                        sim._chopsticks[2].Update();
                    }),
                new Transition(
                    TransitionType.EatingToThinking,
                    sim => sim._eatingSages[2].Token && _random.Next(1, 10) == 1,
                    sim =>
                    {
                        sim._eatingSages[2].Update();
                        sim._thinkingSages[2].Update();
                        sim._chopsticks[2].Update();
                        sim._chopsticks[3].Update();
                    }),
                new Transition(
                    TransitionType.EatingToThinking,
                    sim => sim._eatingSages[3].Token && _random.Next(1, 10) == 1,
                    sim =>
                    {
                        sim._eatingSages[3].Update();
                        sim._thinkingSages[3].Update();
                        sim._chopsticks[3].Update();
                        sim._chopsticks[4].Update();
                    }),
                new Transition(
                    TransitionType.EatingToThinking,
                    sim => sim._eatingSages[4].Token && _random.Next(1, 10) == 1,
                    sim =>
                    {
                        sim._eatingSages[4].Update();
                        sim._thinkingSages[4].Update();
                        sim._chopsticks[4].Update();
                        sim._chopsticks[0].Update();
                    }),
                new Transition(
                    TransitionType.ThinkingToEating,
                    sim => sim._thinkingSages[0].Token && sim._chopsticks[0].Token && sim._chopsticks[1].Token && _random.Next(1, 10) == 1,
                    sim =>
                    {
                        sim._thinkingSages[0].Update();
                        sim._eatingSages[0].Update();
                        sim._chopsticks[0].Update();
                        sim._chopsticks[1].Update();
                    }),
                new Transition(
                    TransitionType.ThinkingToEating,
                    sim => sim._thinkingSages[1].Token && sim._chopsticks[1].Token && sim._chopsticks[2].Token && _random.Next(1, 10) == 1,
                    sim =>
                    {
                        sim._thinkingSages[1].Update();
                        sim._eatingSages[1].Update();
                        sim._chopsticks[1].Update();
                        sim._chopsticks[2].Update();
                    }),
                new Transition(
                    TransitionType.ThinkingToEating,
                    sim => sim._thinkingSages[2].Token && sim._chopsticks[2].Token && sim._chopsticks[3].Token && _random.Next(1, 10) == 1,
                    sim =>
                    {
                        sim._thinkingSages[2].Update();
                        sim._eatingSages[2].Update();
                        sim._chopsticks[2].Update();
                        sim._chopsticks[3].Update();
                    }),
                new Transition(
                    TransitionType.ThinkingToEating,
                    sim => sim._thinkingSages[3].Token && sim._chopsticks[3].Token && sim._chopsticks[4].Token && _random.Next(1, 10) == 1,
                    sim =>
                    {
                        sim._thinkingSages[3].Update();
                        sim._eatingSages[3].Update();
                        sim._chopsticks[3].Update();
                        sim._chopsticks[4].Update();
                    }),
                new Transition(
                    TransitionType.ThinkingToEating,
                    sim => sim._thinkingSages[4].Token && sim._chopsticks[4].Token && sim._chopsticks[0].Token && _random.Next(1, 10) == 1,
                    sim =>
                    {
                        sim._thinkingSages[4].Update();
                        sim._eatingSages[4].Update();
                        sim._chopsticks[4].Update();
                        sim._chopsticks[0].Update();
                    })
                ];

            _transitions[0].Draw(canvas, _thinkingSagesPositions[0], eatingToThinkingPositions[0], [_chopsticksPositions[0], _chopsticksPositions[1], _eatingSagesPositions[0]]);
            _transitions[1].Draw(canvas, _thinkingSagesPositions[1], eatingToThinkingPositions[1], [_chopsticksPositions[1], _chopsticksPositions[2], _eatingSagesPositions[1]]);
            _transitions[2].Draw(canvas, _thinkingSagesPositions[2], eatingToThinkingPositions[2], [_chopsticksPositions[2], _chopsticksPositions[3], _eatingSagesPositions[2]]);
            _transitions[3].Draw(canvas, _thinkingSagesPositions[3], eatingToThinkingPositions[3], [_chopsticksPositions[3], _chopsticksPositions[4], _eatingSagesPositions[3]]);
            _transitions[4].Draw(canvas, _thinkingSagesPositions[4], eatingToThinkingPositions[4], [_chopsticksPositions[4], _chopsticksPositions[0], _eatingSagesPositions[4]]);

            _transitions[5].Draw(canvas, _eatingSagesPositions[0], thinkingToEatingPositions[0], [_chopsticksPositions[0], _chopsticksPositions[1], _thinkingSagesPositions[0]]);
            _transitions[6].Draw(canvas, _eatingSagesPositions[1], thinkingToEatingPositions[1], [_chopsticksPositions[1], _chopsticksPositions[2], _thinkingSagesPositions[1]]);
            _transitions[7].Draw(canvas, _eatingSagesPositions[2], thinkingToEatingPositions[2], [_chopsticksPositions[2], _chopsticksPositions[3], _thinkingSagesPositions[2]]);
            _transitions[8].Draw(canvas, _eatingSagesPositions[3], thinkingToEatingPositions[3], [_chopsticksPositions[3], _chopsticksPositions[4], _thinkingSagesPositions[3]]);
            _transitions[9].Draw(canvas, _eatingSagesPositions[4], thinkingToEatingPositions[4], [_chopsticksPositions[4], _chopsticksPositions[0], _thinkingSagesPositions[4]]);

            for (var i = 0; i < 5; i++)
            {
                _eatingSages[i].Draw(canvas, _eatingSagesPositions[i]);
                _thinkingSages[i].Draw(canvas, _thinkingSagesPositions[i]);
                _chopsticks[i].Draw(canvas, _chopsticksPositions[i]);
            }
        }

        public void Update(object? sender, EventArgs e)
        {
            foreach (var transition in _transitions)
            {
                if (transition.CanFire(this))
                {
                    transition.Fire(this);
                    transition.Invoke();
                }
            }
        }
    }

    public enum TransitionType
    {
        EatingToThinking, ThinkingToEating
    }

    public class Transition
    {
        public TransitionType Type;
        public Func<Simulator, bool> CanFire;
        public Action<Simulator> Fire;

        private List<Line> _lines;
        private Ellipse _trigger;

        public Transition(TransitionType type, Func<Simulator, bool> canFire, Action<Simulator> fire)
        {
            Type = type;
            CanFire = canFire;
            Fire = fire;

            _lines = [
                new() { Stroke = Brushes.Black, StrokeThickness = 2, },
                new() { Stroke = Brushes.Black, StrokeThickness = 2, },
                new() { Stroke = Brushes.Black, StrokeThickness = 2, },
                new() { Stroke = Brushes.Black, StrokeThickness = 2, }
                ];

            _trigger = new()
            {
                Width = 10,
                Height = 10,
                Stroke = Brushes.Black,
                StrokeThickness = 1,
                Fill = Brushes.White
            };
        }

        public void Draw(Canvas canvas, Point start, Point subpoint, List<Point> endPoints)
        {
            _lines[0].X1 = start.X;
            _lines[0].Y1 = start.Y;
            _lines[0].X2 = subpoint.X;
            _lines[0].Y2 = subpoint.Y;
            canvas.Children.Add(_lines[0]);

            for (var i = 0; i < endPoints.Count; i++)
            {
                _lines[i + 1].X1 = subpoint.X;
                _lines[i + 1].Y1 = subpoint.Y;
                _lines[i + 1].X2 = endPoints[i].X;
                _lines[i + 1].Y2 = endPoints[i].Y;
                canvas.Children.Add(_lines[i + 1]);
            }

            Canvas.SetLeft(_trigger, subpoint.X - 5);
            Canvas.SetTop(_trigger, subpoint.Y - 5);
            canvas.Children.Add(_trigger);
        }

        public async Task Invoke()
        {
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

    public class Place
    {
        public bool Token;

        private Ellipse _place;
        private Ellipse _token;

        public Place(bool token)
        {
            Token = token;

            _place = new()
            {
                Width = 40,
                Height = 40,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Fill = Brushes.White
            };
            _token = new()
            {
                Width = 10,
                Height = 10,
                Fill = token ? Brushes.Black : Brushes.White
            };
        }

        public void Update()
        {
            Token = !Token;
            _token.Fill = _token.Fill == Brushes.White ? Brushes.Black : Brushes.White;
        }

        public void Draw(Canvas canvas, Point point)
        {
            Canvas.SetLeft(_place, point.X - 20);
            Canvas.SetTop(_place, point.Y - 20);
            canvas.Children.Add(_place);

            Canvas.SetLeft(_token, point.X - 5);
            Canvas.SetTop(_token, point.Y - 5);
            canvas.Children.Add(_token);
        }
    }
}