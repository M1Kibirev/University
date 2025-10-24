using lab2;
using System.Diagnostics;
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

namespace lab2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private QueueingSystem queueingSystem;

        public MainWindow()
        {
            InitializeComponent();

            queueingSystem = new QueueingSystem(RequestList); // Передаем ListBox
            queueingSystem.StartGenerating(); // Начинаем генерацию
        }
    }

    public class QueueingSystem
    {
        public List<double> mfrequencyValues;

        public List<int> mAverageDurationValues;

        public List<double> mLoadValues;

        public Generator mGenerator;

        private DispatcherTimer mTimer;

        private ListBox mRequestList;

        private int currentMinute; // Переменная для отслеживания времени в минутах

        private int[] hourlyRequestCounts; // Массив для отслеживания заявок по часам

        public QueueingSystem(ListBox requestList)
        {
            mRequestList = requestList;

            mfrequencyValues = [0.19, 0.16, 0.14, 0.12, 0.12, 0.10, 0.07, 0.05, 0.03, 0.02];
            mAverageDurationValues = [5, 5, 10, 15, 10, 5, 40, 20, 15, 5];

            mLoadValues = new()
            {
                0.01,  // 00:00 - 01:00
                0.01,  // 01:00 - 02:00
                0.01,  // 02:00 - 03:00
                0.01,  // 03:00 - 04:00
                0.01,  // 04:00 - 05:00
                0.01,  // 05:00 - 06:00
                0.02,  // 06:00 - 07:00
                0.03,  // 07:00 - 08:00
                0.05,  // 08:00 - 09:00
                0.10,  // 09:00 - 10:00
                0.15,  // 10:00 - 11:00
                0.20,  // 11:00 - 12:00
                0.25,  // 12:00 - 13:00
                0.15,  // 13:00 - 14:00
                0.05,  // 14:00 - 15:00
                0.03,  // 15:00 - 16:00
                0.03,  // 16:00 - 17:00
                0.10,  // 17:00 - 18:00
                0.05,  // 18:00 - 19:00
                0.02,  // 19:00 - 20:00
                0.02,  // 20:00 - 21:00
                0.02,  // 21:00 - 22:00
                0.02,  // 22:00 - 23:00
                0.02   // 23:00 - 00:00
            };

            mGenerator = new(mfrequencyValues, mAverageDurationValues);


            // Инициализация таймера
            mTimer = new DispatcherTimer();
            mTimer.Interval = TimeSpan.FromMilliseconds(100); // 100 миллисекунд
            mTimer.Tick += Timer_Tick;

            currentMinute = 0; // Начинаем с 00:00
            hourlyRequestCounts = new int[24]; // Массив для отслеживания количества заявок за каждый час
        }

        public void StartGenerating()
        {
            mTimer.Start(); // Запуск таймера
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            GenerateAndDisplayRequests();

            currentMinute++;
        }

        private void GenerateAndDisplayRequests()
        {
            // Генерация заявок и обновление ListBox
            int currentHour = currentMinute / 60; // Получаем текущий час
            int previousRequestCount = 0; // Считаем количество заявок, сгенерированных в текущем часе

            for (int hour = 0; hour < mLoadValues.Count; hour++)
            {
                int numberOfRequests = (int)(mLoadValues[hour] * 100); // Определяем количество заявок

                for (int i = 0; i < numberOfRequests; i++)
                {
                    Request request = mGenerator.GenerateRequest();
                    if (request != null)
                    {
                        // Форматируем моделируемое время
                        int formattedHour = currentMinute / 60; // Получаем часы
                        int formattedMinute = currentMinute % 60; // Получаем минуты

                        string simulatedTime = $"{formattedHour:D2}:{formattedMinute:D2}"; // Форматирование времени

                        // Обновление ListBox с выводом времени
                        mRequestList.Items.Add($"{simulatedTime} - {request.mTranslation} - {request.mDuration} минут");

                        // Увеличиваем счетчик заявок для текущего часа
                        hourlyRequestCounts[formattedHour]++;
                    }
                }
            }

            // Отображаем отчет о количестве заявок за текущий час
            if (currentMinute % 60 == 0) // Каждые 60 минут (каждый новый час)
            {
                mRequestList.Items.Add($"Отчет за час {currentHour:D2}: " + hourlyRequestCounts[currentHour] + " заявок.");
            }
        }
    }
}