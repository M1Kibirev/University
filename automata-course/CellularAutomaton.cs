using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace course
{
    public enum PointType
    {
        Empty,          // Пустая точка
        User,           // Точка игрока
        Ai,             // Точка ИИ
        BlockedEmpty,   // Заблокированная пустая точка
        BlockedUser,    // Заблокированная точка игрока
        BlockedAi       // Заблокированная точка ИИ
    }

    public enum StepOwner
    {
        User,
        Ai
    }

    internal class CellularAutomaton
    {
        // Матрица игрового поля
        public List<List<PointType>> GameField { get; private set; }

        // Размер игрового поля
        public int Size { get; private set; }

        // Последовательности замкнутых контуров
        public List<List<(int, int)>> Contours;

        // Счёт игрока
        public int UserScore;

        // Счёт ИИ
        public int AiScore;

        public CellularAutomaton(int size)
        {
            Size = size;

            Contours = [];

            // Создаём игровое поле
            GameField = [];
            for (var i = 0; i < Size; i++)
            {
                var list = new List<PointType>();

                for (var j = 0; j < Size; j++)
                    list.Add(PointType.Empty);

                GameField.Add(list);
            }
        }

        // Добавить точку на игровое поле
        public bool AddPoint(int x, int y, StepOwner owner)
        {
            if (GameField[x][y] == PointType.Empty)
            {
                GameField[x][y] = owner == StepOwner.User ? PointType.User : PointType.Ai;
                Update(x, y, owner);
                return true;
            }
            else
                return false;
        }

        public int LastContoursCount = 0;

        // Обновить игровое поле
        public void Update(int x, int y, StepOwner owner)
        {
            var visited = new List<(int, int)>();

            var transfer = new List<(int, int)>();
            LastContoursCount = 0;
            Find(x, y, owner, Contours, transfer, visited);

            for (var i = 0; i < LastContoursCount; i++)
            {
                var capturedPoints = GetCaptured(Contours[Contours.Count - i - 1]);

                var result = false;

                if (GameField[Contours[Contours.Count - i - 1][0].Item1][Contours[Contours.Count - i - 1][0].Item2] == PointType.User)
                {
                    foreach (var contour in capturedPoints)
                    {
                        if (GameField[contour.Item1][contour.Item2] == PointType.Ai
                            || GameField[contour.Item1][contour.Item2] == PointType.Empty)
                        {
                            result = true;
                            break;
                        }
                    }

                    if (!result)
                    {
                        Contours.Remove(Contours[Contours.Count - i - 1]);
                        i--;
                        LastContoursCount--;
                    }
                }
                else
                {
                    foreach (var contour in capturedPoints)
                    {
                        if (GameField[contour.Item1][contour.Item2] == PointType.User
                            || GameField[contour.Item1][contour.Item2] == PointType.Empty)
                        {
                            result = true;
                            break;
                        }
                    }

                    if (!result)
                    {
                        Contours.Remove(Contours[Contours.Count - i - 1]);
                        i--;
                        LastContoursCount--;
                    }
                }
            }

            for (var i = 0; i < Contours.Count; i++)
            {
                var capturedPoints = GetCaptured(Contours[i]);
                var captured = new HashSet<(int, int)>(capturedPoints);
                var result = true;

                if (result)
                {
                    foreach (var (dx, dy) in capturedPoints)
                    {
                        if (GameField[Contours[i][0].Item1][Contours[i][0].Item2] == PointType.User)
                        {
                            switch (GameField[dx][dy])
                            {
                                case PointType.Ai:
                                    GameField[dx][dy] = PointType.BlockedAi;
                                    break;
                                case PointType.Empty:
                                    GameField[dx][dy] = PointType.BlockedEmpty;
                                    break;
                                case PointType.BlockedUser:
                                    GameField[dx][dy] = PointType.BlockedAi;
                                    break;
                            }
                        }
                        else
                        {
                            switch (GameField[dx][dy])
                            {
                                case PointType.User:
                                    GameField[dx][dy] = PointType.BlockedUser;
                                    break;
                                case PointType.Empty:
                                    GameField[dx][dy] = PointType.BlockedEmpty;
                                    break;
                                case PointType.BlockedAi:
                                    GameField[dx][dy] = PointType.BlockedUser;
                                    break;
                            }
                        }
                    }
                }
                else
                {

                }
            }

            UserScore = GameField.Sum(row => row.Count(point => point == PointType.BlockedAi));
            AiScore = GameField.Sum(row => row.Count(point => point == PointType.BlockedUser));
        }

        // Найти соединения
        public void Find(int x, int y, StepOwner owner, List<List<(int, int)>> contours, List<(int, int)> transfer, List<(int, int)> visited)
        {
            var ownerType = owner == StepOwner.User ? PointType.User : PointType.Ai;

            var direction = new (int, int)[]
            {
                (-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)
            };

            var current = new List<(int, int)>();
            for (var i = 0; i < transfer.Count; i++)
                current.Add(transfer[i]);
            current.Add((x, y));

            visited.Add((x, y));

            foreach (var (dx, dy) in direction)
            {
                var nx = x + dx;
                var ny = y + dy;

                if (nx < 0 || ny < 0 || nx >= Size || ny >= Size)
                    continue;

                if ((nx, ny) == current[0] && current.Count >= 4)
                {
                    current.Add((nx, ny));

                    var captured = GetCaptured(current);

                    if (captured.Count > 0)
                    {
                        LastContoursCount++;
                        contours.Add(current);
                    }

                    break;
                }

                if (GameField[nx][ny] == ownerType && !visited.Contains((nx, ny)))
                {
                    Find(nx, ny, owner, contours, current, visited);
                }
            }
        }

        // Вернуть список точек, находящихся внутри захваченной области
        public List<(int, int)> GetCaptured(List<(int, int)> boundaryPoints)
        {
            var capturedPoints = new List<(int, int)>();

            for (var i = 0; i < GameField.Count; i++)
            {
                for (var j = 0; j < GameField[i].Count; j++)
                {
                    if (IsPointInsidePolygon(boundaryPoints, (i, j)) && !boundaryPoints.Contains((i, j)))
                    {
                        capturedPoints.Add((i, j));
                    }
                }
            }

            return capturedPoints;
        }

        // Точка внутри полигона
        public static bool IsPointInsidePolygon(List<(int X, int Y)> polygon, (int X, int Y) point)
        {
            bool result = false;
            int size = polygon.Count;
            int j = size - 1;

            for (int i = 0; i < size; i++)
            {
                if ((polygon[i].Y < point.Y && polygon[j].Y >= point.Y || polygon[j].Y < point.Y && polygon[i].Y >= point.Y) &&
                    (polygon[i].X + (double)(point.Y - polygon[i].Y) / (polygon[j].Y - polygon[i].Y) * (polygon[j].X - polygon[i].X) < point.X))
                {
                    result = !result;
                }
                j = i;
            }

            return result;
        }
    }
}
