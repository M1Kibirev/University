using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace course
{
    internal class Visualizer
    {
        private List<List<Ellipse>> _points { get; set; }

        private Canvas _canvas { get; set; }

        private int _size { get; set; }

        private double _indent { get; set; }

        public Visualizer(Canvas canvas, int size)
        {
            _points = [];
            _canvas = canvas;
            _size = size;
            _indent = (20 - size) * ((canvas.ActualWidth - 100) / 40) + 50;

            DrawGrid();
            SetPositions();
        }

        public (int, int, bool) FindIndices(Point mousePosition)
        {
            for (var i = 0; i < _size; i++)
            {
                for (var j = 0; j < _size; j++)
                {
                    var ellipseBounds = new Rect(Canvas.GetLeft(_points[i][j]), Canvas.GetTop(_points[i][j]), _points[i][j].Width, _points[i][j].Height);

                    if (ellipseBounds.Contains(mousePosition))
                    {
                        return (i, j, true);
                    }
                }
            }
            return (0, 0, false);
        }

        private void SetPositions()
        {
            var relativeWidth = _canvas.ActualWidth - _indent * 2;
            var relativeHeight = _canvas.ActualHeight - _indent * 2;

            for (var i = 0; i < _size; i++)
            {
                var list = new List<Ellipse>();

                for (var j = 0; j < _size; j++)
                {
                    var circle = new Ellipse()
                    {
                        Fill = Brushes.Transparent,
                        Stroke = Brushes.Transparent,
                        Width = 20,
                        Height = 20
                    };

                    Canvas.SetLeft(circle, _indent + (relativeWidth / (_size - 1) * j) - 10);
                    Canvas.SetTop(circle, _indent + (relativeHeight / (_size - 1) * i) - 10);
                    _canvas.Children.Add(circle);
                    list.Add(circle);
                }

                _points.Add(list);
            }
        }

        public void Update(CellularAutomaton automaton)
        {
            for (var i = 0; i < automaton.Size; i++)
            {
                for (var j = 0; j < automaton.Size; j++)
                {
                    switch (automaton.GameField[i][j])
                    {
                        case PointType.Empty:
                            _points[i][j].Fill = Brushes.Transparent;
                            break;
                        case PointType.User:
                            _points[i][j].Fill = Brushes.Red;
                            break;
                        case PointType.Ai:
                            _points[i][j].Fill = Brushes.Blue;
                            break;
                        case PointType.BlockedUser:
                            _points[i][j].Fill = Brushes.DarkRed;
                            break;
                        case PointType.BlockedAi:
                            _points[i][j].Fill = Brushes.DarkBlue;
                            break;
                    }
                }
            }

            foreach (var contour in automaton.Contours)
            {
                var lines = new List<Line>();

                for (var i = 0; i < contour.Count - 1; i++)
                {
                    var x = Canvas.GetLeft(_points[contour[i].Item1][contour[i].Item2]) + 10;
                    var y = Canvas.GetTop(_points[contour[i].Item1][contour[i].Item2]) + 10;
                    var nx = Canvas.GetLeft(_points[contour[i + 1].Item1][contour[i + 1].Item2]) + 10;
                    var ny = Canvas.GetTop(_points[contour[i + 1].Item1][contour[i + 1].Item2]) + 10;

                    var line = new Line
                    {
                        X1 = x,
                        Y1 = y,
                        X2 = nx,
                        Y2 = ny,
                        Stroke = automaton.GameField[contour[i].Item1][contour[i].Item2] switch
                        {
                            PointType.User => Brushes.Red,
                            PointType.Ai => Brushes.Blue,
                            PointType.BlockedUser => Brushes.DarkRed,
                            PointType.BlockedAi => Brushes.DarkBlue,
                            _ => Brushes.Black
                        },
                        StrokeThickness = 2
                    };

                    if (!_canvas.Children.Contains(line))
                        _canvas.Children.Add(line);
                }
            }
        }

        public void DrawGrid()
        {
            var relativeWidth = _canvas.ActualWidth - _indent * 2;
            var relativeHeight = _canvas.ActualHeight - _indent * 2;

            for (var i = 0; i < _size; i++)
            {
                var horizontalLine = new Line()
                {
                    X1 = _indent + (relativeWidth / (_size - 1) * i),
                    X2 = _indent + (relativeWidth / (_size - 1) * i),
                    Y1 = _indent,
                    Y2 = relativeHeight + _indent,
                    Stroke = Brushes.Gray,
                    StrokeThickness = 2
                };

                _canvas.Children.Add(horizontalLine);

                var verticalLine = new Line()
                {
                    X1 = _indent,
                    X2 = relativeWidth + _indent,
                    Y1 = _indent + (relativeHeight / (_size - 1) * i),
                    Y2 = _indent + (relativeHeight / (_size - 1) * i),
                    Stroke = Brushes.Gray,
                    StrokeThickness = 2
                };

                _canvas.Children.Add(verticalLine);
            }
        }
    }
}
