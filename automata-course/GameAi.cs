using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace course
{
    internal class GameAi
    {
        private CellularAutomaton _automaton;

        public GameAi(CellularAutomaton automaton)
        {
            _automaton = automaton;
        }

        // Метод для нахождения следующего хода
        public (int, int) GetNextMove()
        {
            var bestMove = (-1, -1);
            var bestScore = int.MinValue;

            // Перебираем все возможные ходы
            for (int x = 0; x < _automaton.Size; x++)
            {
                for (int y = 0; y < _automaton.Size; y++)
                {
                    if (_automaton.GameField[x][y] == PointType.Empty)
                    {
                        _automaton.GameField[x][y] = PointType.Ai;
                        int score = EvaluateMove(x, y);

                        _automaton.GameField[x][y] = PointType.Empty;

                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestMove = (x, y);
                        }
                    }
                }
            }

            return bestMove;
        }

        // Оценка хода
        private int EvaluateMove(int x, int y)
        {
            int score = 0;

            var contours = new List<List<(int, int)>>();
            var visited = new List<(int, int)>();
            var transfer = new List<(int, int)>();
            _automaton.Find(x, y, StepOwner.Ai, contours, transfer, visited);

            foreach (var contour in contours)
            {
                var capturedPoints = _automaton.GetCaptured(contour);
                score += capturedPoints.Count;
            }

            score += CountBlockedOpponentPoints(x, y);

            return score;
        }

        // Подсчёт заблокированных точек противника
        private int CountBlockedOpponentPoints(int x, int y)
        {
            int blockedCount = 0;
            var directions = new (int, int)[]
            {
            (-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)
            };

            foreach (var (dx, dy) in directions)
            {
                int nx = x + dx;
                int ny = y + dy;

                if (nx >= 0 && ny >= 0 && nx < _automaton.Size && ny < _automaton.Size)
                {
                    if (_automaton.GameField[nx][ny] == PointType.User)
                    {
                        blockedCount++;
                    }
                }
            }

            return blockedCount;
        }
    }
}
