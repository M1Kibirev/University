using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace course
{
    internal class Game
    {
        // Автомат игрового поля
        private CellularAutomaton _automaton { get; set; }
        
        // Отображение игрового поля
        private Visualizer _visualizer { get; set; }

        // Поочерёдность ходов
        public bool UserStep;

        // Искусственный интеллект
        public GameAi Ai;

        // Мод игры
        public bool Mode;

        public int UserScore()
        {
            return _automaton.UserScore;
        }

        public int AiScore()
        {
            return _automaton.AiScore;
        }

        public Game(Canvas canvas, int size, bool mode)
        {
            canvas.Children.Clear();

            _automaton = new(size);
            _visualizer = new(canvas, size);

            Ai = new(_automaton);

            Mode = mode;

            UserStep = true;
        }

        public void SetPoint(Point mousePosition)
        {
            var result = _visualizer.FindIndices(mousePosition);

            if (result.Item3 == true)
            {
                if (UserStep)
                {
                    if (_automaton.AddPoint(result.Item1, result.Item2, StepOwner.User))
                    {
                        _visualizer.Update(_automaton);
                        UserStep = false;

                        if (Mode)
                        {
                            var (x, y) = Ai.GetNextMove();

                            _automaton.AddPoint(x, y, StepOwner.Ai);
                            _visualizer.Update(_automaton);
                            UserStep = true;
                        }
                    }
                }
                else
                {
                    if (_automaton.AddPoint(result.Item1, result.Item2, StepOwner.Ai))
                    {
                        _visualizer.Update(_automaton);
                        UserStep = true;
                    }
                }
            }
        }
    }
}
