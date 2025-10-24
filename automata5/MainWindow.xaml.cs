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

namespace automata5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private BankAccount mBankAccount;
        private DispatcherTimer mTimer;

        public MainWindow()
        {
            InitializeComponent();

            mBankAccount = new BankAccount();

            mTimer = new DispatcherTimer();
            mTimer.Interval = TimeSpan.FromSeconds(2);
            mTimer.Tick += Update;
            mTimer.Start();
        }

        private void Update(object sender, EventArgs e)
        {
            if (mBankAccount.GetStatus() != AccountStatus.Closed)
            {
                Status.Content = mBankAccount.GetStatus() == AccountStatus.Plus ? "Счёт хороший" : "Превышены расходы по счёту";
            }
            Balance.Content = mBankAccount.GetBalance();
            mBankAccount.Update();
        }

        private void Output_Click(object sender, RoutedEventArgs e)
        {
            if (mBankAccount.GetStatus() != AccountStatus.Closed)
            {
                if (int.TryParse(CashOutput.Text, out var result))
                {
                    if (!mBankAccount.AddBalance(-result))
                        Status.Content = "Превышен лимит на снятие";
                }
            }
        }

        private void Input_Click(object sender, RoutedEventArgs e)
        {
            if (mBankAccount.GetStatus() != AccountStatus.Closed)
            {
                if (int.TryParse(CashInput.Text, out var result))
                {
                    mBankAccount.AddBalance(result);
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            mBankAccount.Close();
            Balance.Foreground = Brushes.Gray;
            Status.Content = "Счёт закрыт";
            Status.Foreground = Brushes.Gray;
        }

        private void CashOutput_MouseDown(object sender, RoutedEventArgs e)
        {
            CashOutput.Text = "";
        }

        private void CashInput_MouseDown(object sender, RoutedEventArgs e)
        {
            CashInput.Text = "";
        }
    }

    public class FSM
    {
        protected Action? mState;

        public FSM(Action? state)
        {
            mState = state;
        }

        public void Update()
        {
            mState?.Invoke();
        }

        public void Set(Action state)
        {
            mState = state;
        }
    }

    public enum AccountStatus
    {
        Plus, Minus, Closed
    }

    public class BankAccount
    {
        private FSM mFsm;

        private int mBalance;
        private int mLimit;

        private AccountStatus mStatus;

        public BankAccount()
        {
            mFsm = new FSM(Plus);
            mBalance = 0;
            mLimit = -1000;
            mStatus = AccountStatus.Plus;
        }

        public int GetBalance() { return mBalance; }
        public int GetLimit() { return mLimit; }
        public AccountStatus GetStatus() { return mStatus; }

        public bool AddBalance(int amount)
        {
            int tryToAdd = mBalance + amount;

            if (tryToAdd >= mLimit)
            {
                mBalance = tryToAdd;
                return true;
            }
            else
                return false;
        }

        private Action Plus => () =>
        {
            if (mBalance < 0)
            {
                mStatus = AccountStatus.Minus;
                mFsm.Set(Minus);
            }
        };

        private Action Minus => () =>
        {
            if (mBalance >= 0)
            {
                mStatus = AccountStatus.Plus;
                mFsm.Set(Plus);
            }
        };

        private Action Closed => () =>
        {
            // Счёт закрыт
        };

        public void Update()
        {
            mFsm.Update();
        }

        public void Close()
        {
            mStatus = AccountStatus.Closed;
            mFsm.Set(Closed);
        }
    }
}