using System.Security.RightsManagement;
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

namespace automata4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer mTimer;
        private TrafficLight mTrafficLight;

        public MainWindow()
        {
            InitializeComponent();
            vTimer.FontFamily = new FontFamily("Moscow2024");
            vTimer.Foreground = Brushes.Black;

            mTrafficLight = new TrafficLight();

            mTimer = new DispatcherTimer();
            mTimer.Interval = TimeSpan.FromSeconds(1);
            mTimer.Tick += Update;
            mTimer.Start();
        }

        private void Update(object sender, EventArgs e)
        {
            mTrafficLight.Update();

            vGreen.Fill = mTrafficLight.mGreenActive ? Brushes.Green : Brushes.Black;
            vRed.Fill = mTrafficLight.mRedActive ? Brushes.Red : Brushes.Black;
            vYellow.Fill = mTrafficLight.mYellowActive ? Brushes.Yellow : Brushes.Black;

            vTimer.Foreground = mTrafficLight.mTimerColor;
            vTimer.Content = mTrafficLight.mTickDuration;
        }
    }

    // Класс конечного автомата
    public class FSM
    {
        // Состояние
        protected Action? mState;

        public FSM(Action? state)
        {
            mState = state;
        }

        // Обновить состояние автомата
        public void Update()
        {
            mState?.Invoke();
        }

        // Включить текущее состояние
        public void Set(Action state)
        {
            mState = state;
        }
    }

    public class TrafficLight
    {
        private FSM mFsm;
        public uint mTickDuration;

        public bool mGreenActive;
        public bool mRedActive;
        public bool mYellowActive;

        public SolidColorBrush mTimerColor;
        public TrafficLight()
        {
            mTickDuration = 10;

            mFsm = new FSM(Red);
            mTimerColor = Brushes.Red;

            mRedActive = true;
            mGreenActive = false;
            mYellowActive = false;
        }

        public void Update()
        {
            mFsm.Update();
        }

        public Action Green => () =>
        {
            mTickDuration--;
            if (mTickDuration == 4)
            {
                mGreenActive = false;
            }
            if (mTickDuration == 3)
            {
                mGreenActive = true;
            }
            if (mTickDuration == 2)
            {
                mGreenActive = false;
            }
            if (mTickDuration == 1)
            {
                mGreenActive = true;
            }
            if (mTickDuration == 0)
            {
                mTickDuration = 3;
                mGreenActive = false;
                mYellowActive = true;
                mTimerColor = Brushes.Yellow;
                mFsm.Set(Yellow);
            }
        };

        public Action Yellow => () =>
        {
            mTickDuration--;
            if (mTickDuration == 0 && mRedActive)
            {
                mTickDuration = 9;
                mRedActive = false;
                mGreenActive = true;
                mYellowActive = false;
                mTimerColor = Brushes.Green;
                mFsm.Set(Green);
            }
            else if (mTickDuration == 0 && !mRedActive)
            {
                mTickDuration = 9;
                mRedActive = true;
                mYellowActive = false;
                mTimerColor = Brushes.Red;
                mFsm.Set(Red);
            }
        };

        public Action Red => () =>
        {
            mTickDuration--;
            if (mTickDuration == 0)
            {
                mTickDuration = 3;
                mYellowActive = true;
                mTimerColor = Brushes.Yellow;
                mFsm.Set(Yellow);
            }
        };
    }
}