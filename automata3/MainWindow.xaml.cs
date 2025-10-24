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

namespace automata3
{
    // Состояние лампочки
    public enum LightbulbState
    {
        On, Off, Burned
    }

    // Состояние выключателя
    public enum SwitchState
    {
        On, Off, Burned
    }

    // Событие
    public enum Event
    {
        TurnOff, TurnOn, BurnOut
    }

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        // Актуальное состояние
        SwitchState mSwitchState;

        // Лампочка
        Lightbulb mLightbulb;

        // Тиковый счётчик
        DispatcherTimer mTimer;

        public MainWindow()
        {
            InitializeComponent();
            mSwitchState = SwitchState.Off;
            mLightbulb = new Lightbulb();
            mTimer = new DispatcherTimer();

            mTimer.Interval = TimeSpan.FromMilliseconds(100);
            mTimer.Tick += Update;
            mTimer.Start();
        }

        public void Update(object sender, EventArgs e)
        {
            mLightbulb.Update();
            switch (mLightbulb.GetState())
            {
                case LightbulbState.On:
                    vLightbulb.Fill = Brushes.LightYellow;
                    vThread.Fill = Brushes.Black;
                    break;

                case LightbulbState.Off:
                    vLightbulb.Fill = Brushes.Transparent;
                    vThread.Fill = Brushes.Black;
                    break;

                case LightbulbState.Burned:
                    vLightbulb.Fill = Brushes.Transparent;
                    vThread.Fill = Brushes.Transparent;
                    break;
            }
        }

        // Нажатие на выключатель
        private void GameCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var mousePosition = e.GetPosition(GameCanvas);
            var switchBounds = new Rect(Canvas.GetLeft(vSwitch), Canvas.GetTop(vSwitch), vSwitch.Width, vSwitch.Height);
            var lightbulbBounds = new Rect(Canvas.GetLeft(vLightbulb), Canvas.GetTop(vLightbulb), vLightbulb.Width, vLightbulb.Height);

            if (switchBounds.Contains(mousePosition))
            {
                if (mSwitchState == SwitchState.On)
                {
                    Canvas.SetTop(vSwitch, 151);
                    mSwitchState = SwitchState.Off;
                    if (mLightbulb.GetState() != LightbulbState.Burned)
                    {
                        mLightbulb.Set(Event.TurnOff);
                    }
                }
                else if (mSwitchState == SwitchState.Off)
                {
                    Canvas.SetTop(vSwitch, 174);
                    mSwitchState = SwitchState.On;
                    if (mLightbulb.GetState() != LightbulbState.Burned)
                    {
                        mLightbulb.Set(Event.TurnOn);
                    }
                }
            }
            else if (lightbulbBounds.Contains(mousePosition) && mLightbulb.GetState() == LightbulbState.Burned)
            {
                Canvas.SetTop(vSwitch, 151);
                mSwitchState = SwitchState.Off;
                mLightbulb.Set(Event.TurnOff);
            }
        }
    }

    // Класс лампочки
    public class Lightbulb
    {
        // Конечный автомат
        private FSM mFsm;
        // Тиковое время работы лампочки
        public int BurnOutCounter;
        // Текущее состояние лампочки
        public LightbulbState mLightbulbState;

        public Lightbulb()
        {
            mFsm = new FSM(Off);
            BurnOutCounter = 100;
            mLightbulbState = LightbulbState.Off;
        }

        public LightbulbState GetState()
        {
            return mLightbulbState;
        }

        public void Set(Event ev)
        {
            switch (ev)
            {
                case Event.TurnOn:
                    mFsm.Set(On);
                    mLightbulbState = LightbulbState.On;
                    break;

                case Event.TurnOff:
                    mFsm.Set(Off);
                    mLightbulbState = LightbulbState.Off;
                    break;

                case Event.BurnOut:
                    mFsm.Set(Burned);
                    mLightbulbState = LightbulbState.Burned;
                    break;
            }
        }

        public void Update()
        {
            mFsm.Update();
        }

        public Action On => () =>
        {
            BurnOutCounter--;
            if (BurnOutCounter == 0)
            {
                Set(Event.BurnOut);
                BurnOutCounter = 100;
            }
        };

        public Action Off => () =>
        {
            // Лампочка выключена
        };

        public Action Burned => () =>
        {
            // Лампочка перегорела
        };
    }

    // Класс конечного автомата
    public class FSM
    {
        // Состояние
        protected Action mState;

        public FSM(Action state)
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
}