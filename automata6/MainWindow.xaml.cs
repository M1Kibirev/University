using System.Data;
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
using System.Windows.Threading;

namespace automata6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /* Матрица переходов цепей Маркова:
         *
         * |  From \ To  | Clearly | Snow   | Rain   | Storm  | Blizzard |
         * |-------------|---------|--------|--------|--------|----------|
         * |  Clearly    |    0    |  0.4   |  0.6   |   0    |    0     |
         * |  Snow       |   0.3   |  0.4   |   0    |   0    |   0.3    |
         * |  Rain       |   0.2   |  0.3   |  0.3   |  0.2   |    0     |
         * |  Storm      |    0    |   0    |  0.4   |  0.6   |    0     |
         * |  Blizzard   |    0    |  0.4   |   0    |   0    |   0.6    |
         * 
         */

        private Matrix mDefaultMatrix = new();

        private Matrix mNextMatrix = new();

        private readonly DispatcherTimer mTimer = new();

        private WeatherState mLastWeatherState;

        private Model mModel;

        public MainWindow()
        {
            InitializeComponent();

            List<List<double>> transitionMatrix =
            [
                [0.0, 0.4, 0.6, 0.0, 0.0], // Clearly
                [0.3, 0.4, 0.0, 0.0, 0.3], // Snow
                [0.2, 0.3, 0.3, 0.2, 0.0], // Rain
                [0.0, 0.0, 0.4, 0.6, 0.0], // Storm
                [0.0, 0.4, 0.0, 0.0, 0.6], // Blizzard
            ];

            mDefaultMatrix = new(transitionMatrix);
            mNextMatrix = new(transitionMatrix);
            SetDataGrid(vDefaultMatrix, mDefaultMatrix.mData);
            SetDataGrid(vNextMatrix, mNextMatrix.mData);

            vClearly.Stroke = Brushes.Green;
            mLastWeatherState = WeatherState.Clearly;

            mModel = new(mNextMatrix.mData);

            mTimer.Interval = TimeSpan.FromSeconds(1);
            mTimer.Tick += Update;
            mTimer.Start();
        }

        private void Update(object? sender, EventArgs e)
        {
            mLastWeatherState = mModel.mState;
            mModel.GoTo();

            vClearlyToRain.Stroke = Brushes.Black;
            vClearlyToSnow.Stroke = Brushes.Black;
            vRainToStorm.Stroke = Brushes.Black;
            vRainToSnow.Stroke = Brushes.Black;
            vRainToRain.Stroke = Brushes.Black;
            vSnowToSnow.Stroke = Brushes.Black;
            vSnowToBlizzard.Stroke = Brushes.Black;
            vStormToStorm.Stroke = Brushes.Black;
            vBlizzardToBlizzard.Stroke = Brushes.Black;

            vClearly.Stroke = Brushes.Black;
            vRain.Stroke = Brushes.Black;
            vSnow.Stroke = Brushes.Black;
            vStorm.Stroke = Brushes.Black;
            vBlizzard.Stroke = Brushes.Black;

            switch (mModel.mState)
            {
                case WeatherState.Clearly:
                    vStatus.Content = "Ясно";
                    vClearly.Stroke = Brushes.Green;

                    switch (mLastWeatherState)
                    {
                        case WeatherState.Rain:
                            vClearlyToRain.Stroke = Brushes.Green;
                            break;
                        case WeatherState.Snow:
                            vClearlyToSnow.Stroke = Brushes.Green;
                            break;
                    }
                    break;

                case WeatherState.Snow:
                    vStatus.Content = "Снег";
                    vSnow.Stroke = Brushes.Green;
                    switch (mLastWeatherState)
                    {
                        case WeatherState.Clearly:
                            vClearlyToSnow.Stroke = Brushes.Green;
                            break;
                        case WeatherState.Snow:
                            vSnowToSnow.Stroke = Brushes.Green;
                            break;
                        case WeatherState.Rain:
                            vRainToSnow.Stroke = Brushes.Green;
                            break;
                        case WeatherState.Blizzard:
                            vSnowToBlizzard.Stroke = Brushes.Green;
                            break;
                    }
                    break;

                case WeatherState.Rain:
                    vStatus.Content = "Дождь";
                    vRain.Stroke = Brushes.Green;
                    switch (mLastWeatherState)
                    {
                        case WeatherState.Clearly:
                            vClearlyToRain.Stroke = Brushes.Green;
                            break;
                        case WeatherState.Rain:
                            vRainToRain.Stroke = Brushes.Green;
                            break;
                        case WeatherState.Snow:
                            vRainToSnow.Stroke = Brushes.Green;
                            break;
                        case WeatherState.Storm:
                            vRainToStorm.Stroke = Brushes.Green;
                            break;
                    }
                    break;

                case WeatherState.Storm:
                    vStatus.Content = "Гроза";
                    vStorm.Stroke = Brushes.Green;
                    switch (mLastWeatherState)
                    {
                        case WeatherState.Rain:
                            vRainToStorm.Stroke = Brushes.Green;
                            break;
                        case WeatherState.Storm:
                            vStormToStorm.Stroke = Brushes.Green;
                            break;
                    }
                    break;

                case WeatherState.Blizzard:
                    vStatus.Content = "Метель";
                    vBlizzard.Stroke = Brushes.Green;
                    switch (mLastWeatherState)
                    {
                        case WeatherState.Snow:
                            vSnowToBlizzard.Stroke = Brushes.Green;
                            break;
                        case WeatherState.Blizzard:
                            vBlizzardToBlizzard.Stroke = Brushes.Green;
                            break;
                    }
                    break;
            }

            mNextMatrix *= mDefaultMatrix;

            SetDataGrid(vNextMatrix, mNextMatrix.mData);
        }

        public static void SetDataGrid(DataGrid dataGrid, List<List<double>> matrix)
        {
            // Очистить старые данные
            dataGrid.Columns.Clear();
            dataGrid.Items.Clear();

            // Если матрица пустая, выходим
            if (matrix == null || matrix.Count == 0 || matrix[0].Count == 0)
                return;

            // Создание колонок на основе количества элементов в первой строке матрицы
            for (int i = 0; i < matrix[0].Count; i++)
            {
                dataGrid.Columns.Add(new DataGridTextColumn
                {
                    Binding = new System.Windows.Data.Binding($"[{i}]") // Привязка данных к колонке
                });
            }

            // Преобразование строк матрицы в объекты для DataGrid
            foreach (var row in matrix)
            {
                // Превращаем List<double> в объект для отображения в DataGrid
                dataGrid.Items.Add(new MatrixRow(row));
            }
        }

        // Вспомогательный класс для представления строки в DataGrid
        public class MatrixRow(List<double> values)
        {
            public List<double> Values { get; set; } = values;

            // Индексатор для доступа к элементам строки
            public double this[int index]
            {
                get { return Values[index]; }
                set { Values[index] = value; }
            }
        }
    }

    public enum WeatherState
    {
        Clearly,    // Ясно
        Snow,       // Снег
        Rain,       // Дождь
        Storm,      // Гроза
        Blizzard    // Метель
    }

    public class Model(List<List<double>> matrix)
    {
        public WeatherState mState = WeatherState.Clearly;
        public Matrix mTransitionMatrix = new(matrix);
        public Random mRandom = new();

        public void GoTo()
        {
            double rand = mRandom.NextDouble();

            switch (mState)
            {
                case WeatherState.Clearly:
                    if (rand <= mTransitionMatrix.mData[0][1])
                        mState = WeatherState.Snow;
                    else if (rand <= mTransitionMatrix.mData[0][1] + mTransitionMatrix.mData[0][2])
                        mState = WeatherState.Rain;
                    else
                        mState = WeatherState.Clearly;
                    break;

                case WeatherState.Snow:
                    if (rand <= mTransitionMatrix.mData[1][0])
                        mState = WeatherState.Clearly;
                    else if (rand <= mTransitionMatrix.mData[1][0] + mTransitionMatrix.mData[1][1])
                        mState = WeatherState.Snow;
                    else if (rand <= mTransitionMatrix.mData[1][0] + mTransitionMatrix.mData[1][1] + mTransitionMatrix.mData[1][2])
                        mState = WeatherState.Rain;
                    else
                        mState = WeatherState.Blizzard;
                    break;

                case WeatherState.Rain:
                    if (rand <= mTransitionMatrix.mData[2][0])
                        mState = WeatherState.Clearly;
                    else if (rand <= mTransitionMatrix.mData[2][0] + mTransitionMatrix.mData[2][1])
                        mState = WeatherState.Snow;
                    else if (rand <= mTransitionMatrix.mData[2][0] + mTransitionMatrix.mData[2][1] + mTransitionMatrix.mData[2][2])
                        mState = WeatherState.Rain;
                    else
                        mState = WeatherState.Storm;
                    break;

                case WeatherState.Storm:
                    if (rand <= mTransitionMatrix.mData[3][0])
                        mState = WeatherState.Clearly;
                    else if (rand <= mTransitionMatrix.mData[3][2])
                        mState = WeatherState.Rain;
                    else if (rand <= mTransitionMatrix.mData[3][3])
                        mState = WeatherState.Storm;
                    break;

                case WeatherState.Blizzard:
                    if (rand <= mTransitionMatrix.mData[4][0])
                        mState = WeatherState.Clearly;
                    else if (rand <= mTransitionMatrix.mData[4][1])
                        mState = WeatherState.Snow;
                    else if (rand <= mTransitionMatrix.mData[4][4])
                        mState = WeatherState.Blizzard;
                    break;
            }
        }
    }

    public class Matrix
    {
        /* Структура матрицы:
         * 
         *  |    |  C0  |  C1  |  C2  |  C3  |  C4  |
         *  |----|------|------|------|------|------|
         *  | R0 |   x  |   x  |   x  |   x  |   x  | matrix[0]
         *  | R1 |   x  |   x  |   x  |   x  |   x  | matrix[1]
         *  | R2 |   x  |   x  |   x  |   x  |   x  | matrix[2]
         *  | R3 |   x  |   x  |   x  |   x  |   x  | matrix[3]
         *  | R4 |   x  |   x  |   x  |   x  |   x  | matrix[4]
         * 
         */

        public List<List<double>> mData;
        public int R;
        public int C;

        public Matrix()
        {
            R = 5;
            C = 5;
            mData = new List<List<double>>(5);
            for (int i = 0; i < 5; i++)
                mData.Add(new List<double>(new double[5]));
        }

        public Matrix(List<List<double>> matrix)
        {
            R = matrix.Count;
            C = matrix[0].Count;
            mData = matrix;
        }

        public void Set(List<List<double>> matrix)
        {
            mData = matrix;
            R = matrix.Count;
            C = matrix[0].Count;
        }

        public static Matrix operator *(Matrix a, Matrix b)
        {
            // Проверяем совместимость матриц для перемножения
            if (a.C != b.R)
                throw new ArgumentException("A's columns != B's rows");

            // Инициализируем результирующую матрицу
            Matrix result = new();

            // Перемножение матриц
            for (int i = 0; i < a.R; i++)
            {
                for (int j = 0; j < b.C; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < a.C; k++)
                    {
                        sum += a.mData[i][k] * b.mData[k][j];
                    }
                    result.mData[i][j] = Math.Round(sum, 5);
                }
            }

            return result;
        }
    }
}