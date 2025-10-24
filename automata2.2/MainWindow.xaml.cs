using System.Data;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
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

namespace automata2._2
{
    // Класс главного окна
    public partial class MainWindow : Window
    {
        // Отступ ворот от края поля
        public const double GOAL_INDENT = 30;
        // ----------------------------------

        // Красная команда
        public Team mRedTeam;
        // Синяя команда
        public Team mBlueTeam;

        // Мяч
        public Ball mBall;
        // Левые ворота
        public Goal mLeftGoal;
        // Правые ворота
        public Goal mRightGoal;

        // Таймер (счётчик тиков)
        public DispatcherTimer mTimer;
        // --------------------

        // Счета команд
        public int RedScore;
        public int BlueScore;
        // ------------------

        // Параметры последнего хозяина
        public int mLastOwnerId;
        public ColorTeam mLastOwnerColor;

        protected Point GetSizeOfField() { return new Point(GameCanvas.Width, GameCanvas.Height); }

        public MainWindow()
        {
            InitializeComponent();

            // Инициализация таймера
            mTimer = new DispatcherTimer();
            // Инициализация счёта красной команды
            RedScore = 0;
            // Инициализация счёта красной команды
            BlueScore = 0;

            InitializeGame();
        }

        public void InitializeGame()
        {
            // Инициализация игровых объектов
            InitializeGoals();
            InitializeTeams();
            InitializeBall();

            mLastOwnerId = -1;
            mLastOwnerColor = ColorTeam.No;

            // Установка тикрейта для обновления игры
            mTimer.Interval = TimeSpan.FromMilliseconds(10);
            mTimer.Tick += UpdateGame;
            mTimer.Start();
        }

        // ------------------
        // Главный метод игры
        // ------------------
        // Обновление игры
        public void UpdateGame(object sender, EventArgs e)
        {
            // Обновить состояние команды
            UpdateTeam();
            // Обновить состояние хозяина мяча
            UpdateOwner();

            // Обновить состояние гола
            CheckGoal();

            // Обновить конечный автомат мяча
            mBall.mFsm.Update();

            // Отрисовать мяч
            mBall.Draw();
            // Отрисовать игроков
            mRedTeam.Draw();
            mBlueTeam.Draw();
        }

        // Обработка хозяев мячей
        public void CheckLastOwner()
        {
            int count = 0;
            if (mRedTeam.GetOwnerId() != -1)
                count++;
            if (mBlueTeam.GetOwnerId() != -1)
                count++;

            if (count == 1)
            {
                if (mRedTeam.GetOwnerId() != -1)
                {
                    mLastOwnerColor = mRedTeam.mAthletes[mRedTeam.GetOwnerId()].mColorTeam;
                    mLastOwnerId = mRedTeam.mAthletes[mRedTeam.GetOwnerId()].mIdentifier;
                }
                else if (mBlueTeam.GetOwnerId() != -1)
                {
                    mLastOwnerColor = mBlueTeam.mAthletes[mBlueTeam.GetOwnerId()].mColorTeam;
                    mLastOwnerId = mBlueTeam.mAthletes[mBlueTeam.GetOwnerId()].mIdentifier;
                }
            }
            else if (count == 2)
            {
                if (mLastOwnerColor == ColorTeam.Red)
                {
                    mRedTeam.mAthletes[mRedTeam.GetOwnerId()].Throw(mRedTeam.mAthletes[mRedTeam.GetOwnerId()].mPosition);
                    mBall.Throw();
                }
                else if (mBlueTeam.GetOwnerId() != -1)
                {
                    mBlueTeam.mAthletes[mBlueTeam.GetOwnerId()].Throw(mBlueTeam.mAthletes[mBlueTeam.GetOwnerId()].mPosition);
                    mBall.Throw();
                }
            }
        }

        public void UpdateOwner()
        {
            CheckLastOwner();

            if (mRedTeam.GetOwnerId() != -1 && mBlueTeam.GetOwnerId() == -1)
            {
                // Игрок несёт мяч
                mBall.mPosition = mRedTeam.mAthletes[mRedTeam.GetOwnerId()].mPosition;
                // С определённой скоростью
                mBall.mSpeed = mRedTeam.mAthletes[mRedTeam.GetOwnerId()].mSpeed;
                // Направление мяча такое же, как и у игрока
                mBall.mRoute = mRedTeam.mAthletes[mRedTeam.GetOwnerId()].mRoute;

                // Указание всем игрокам на хозяина мяча
                foreach (Athlete atl in mRedTeam.mAthletes)
                {
                    atl.mOwnerId = mRedTeam.GetOwnerId();
                    atl.mOwnerColor = mRedTeam.mAthletes[mRedTeam.GetOwnerId()].mColorTeam;
                }
                foreach (Athlete atl in mBlueTeam.mAthletes)
                {
                    atl.mOwnerId = mRedTeam.GetOwnerId();
                    atl.mOwnerColor = mRedTeam.mAthletes[mRedTeam.GetOwnerId()].mColorTeam;
                }
            }
            else if (mBlueTeam.GetOwnerId() != -1 && mRedTeam.GetOwnerId() == -1)
            {
                // Игрок несёт мяч
                mBall.mPosition = mBlueTeam.mAthletes[mBlueTeam.GetOwnerId()].mPosition;
                // С определённой скоростью
                mBall.mSpeed = mBlueTeam.mAthletes[mBlueTeam.GetOwnerId()].mSpeed;
                // Направление мяча такое же, как и у игрока
                mBall.mRoute = mBlueTeam.mAthletes[mBlueTeam.GetOwnerId()].mRoute;

                // Указание всем игрокам на хозяина мяча
                foreach (Athlete atl in mRedTeam.mAthletes)
                {
                    atl.mOwnerId = mBlueTeam.GetOwnerId();
                    atl.mOwnerColor = mBlueTeam.mAthletes[mBlueTeam.GetOwnerId()].mColorTeam;
                }
                foreach (Athlete atl in mBlueTeam.mAthletes)
                {
                    atl.mOwnerId = mBlueTeam.GetOwnerId();
                    atl.mOwnerColor = mBlueTeam.mAthletes[mBlueTeam.GetOwnerId()].mColorTeam;
                }
            }
        }

        // Обновление состояний игроков
        public void UpdateTeam()
        {
            // Красной команды
            if (mRedTeam.GetManualId() != -1)
            {
                mRedTeam.mAthletes[mRedTeam.GetManualId()].mRoute = Mouse.GetPosition(GameCanvas);
            }
            // Синей команды
            if (mBlueTeam.GetManualId() != -1)
            {
                mBlueTeam.mAthletes[mBlueTeam.GetManualId()].mRoute = Mouse.GetPosition(GameCanvas);
            }

            // Красной команды
            foreach (Athlete atl in mRedTeam.mAthletes)
            {
                atl.mBallPosition = mBall.mPosition;
                atl.mFsm.Update();
            }
            // Синей команды
            foreach (Athlete atl in mBlueTeam.mAthletes)
            {
                atl.mBallPosition = mBall.mPosition;
                atl.mFsm.Update();
            }
        }

        public void CheckGoal()
        {
            // Если мяч попадает в правые ворота, игра перезапускается
            if (mBall.mPosition.X >= mRightGoal.mPosition.X)
            {
                // Сброс игровых значений
                if (mRedTeam.GetOwnerId() != -1)
                {
                    mRedTeam.mAthletes[mRedTeam.GetOwnerId()].mAmIOwner = false;
                }

                mBall.Goal();
                mBall.mPosition.X = GameCanvas.Width / 2;
                mBall.mPosition.Y = GameCanvas.Height / 2;

                // Обновление счётчика
                RedScore++;
                RedScoreLabel.Content = RedScore.ToString();

                // Указание всем игрокам, что хозяина мяча нет
                foreach (Athlete atl in mRedTeam.mAthletes)
                {
                    atl.mOwnerId = -1;
                    atl.mOwnerColor = ColorTeam.No;
                    atl.mPosition = mRedTeam.mPositions[atl.mIdentifier];
                }
                foreach (Athlete atl in mBlueTeam.mAthletes)
                {
                    atl.mOwnerId = -1;
                    atl.mOwnerColor = ColorTeam.No;
                    atl.mPosition = mBlueTeam.mPositions[atl.mIdentifier];
                }
            }
            // Если мяч попадает в левые ворота
            else if (mBall.mPosition.X <= mLeftGoal.mPosition.X)
            {
                // Сброс игровых значений
                if (mBlueTeam.GetOwnerId() != -1)
                {
                    mBlueTeam.mAthletes[mBlueTeam.GetOwnerId()].mAmIOwner = false;
                }

                mBall.Goal();
                mBall.mPosition.X = GameCanvas.Width / 2;
                mBall.mPosition.Y = GameCanvas.Height / 2;

                // Обновление счётчика
                BlueScore++;
                BlueScoreLabel.Content = BlueScore.ToString();

                // Указание всем игрокам, что хозяина мяча нет
                foreach (Athlete atl in mRedTeam.mAthletes)
                {
                    atl.mOwnerId = -1;
                    atl.mOwnerColor = ColorTeam.No;
                    atl.mPosition = mRedTeam.mPositions[atl.mIdentifier];
                }
                foreach (Athlete atl in mBlueTeam.mAthletes)
                {
                    atl.mOwnerId = -1;
                    atl.mOwnerColor = ColorTeam.No;
                    atl.mPosition = mBlueTeam.mPositions[atl.mIdentifier];
                }
            }
        }

        public void InitializeGoals()
        {
            // Инициализация ворот
            Point leftGoalPos = new Point(GOAL_INDENT, GameCanvas.Height / 2);
            mLeftGoal = new Goal(leftGoalPos, ColorTeam.Red);
            Point rightGoalPos = new Point(GameCanvas.Width - GOAL_INDENT, GameCanvas.Height / 2);
            mRightGoal = new Goal(rightGoalPos, ColorTeam.Blue);

            // Отрисовка ворот
            mLeftGoal.Draw();
            GameCanvas.Children.Add(mLeftGoal.mModel);
            mRightGoal.Draw();
            GameCanvas.Children.Add(mRightGoal.mModel);
        }

        // Инициализация мяча
        public void InitializeBall()
        {
            Point ballPos = new Point(GameCanvas.Width / 2, GameCanvas.Height / 2);
            mBall = new Ball(ballPos, GetSizeOfField());

            // Отрисовка мяча
            mBall.Draw();
            GameCanvas.Children.Add(mBall.mModel);
        }

        // Инициализация игроков
        public void InitializeTeams()
        {
            mRedTeam = new Team(GetSizeOfField(), ColorTeam.Red);
            mBlueTeam = new Team(GetSizeOfField(), ColorTeam.Blue);

            // Отрисовка команд
            mRedTeam.Draw();
            mBlueTeam.Draw();

            // Добавление команд на игровое поле
            foreach (Athlete atl in mRedTeam.mAthletes)
            {
                GameCanvas.Children.Add(atl.mModel);
            }

            foreach (Athlete atl in mBlueTeam.mAthletes)
            {
                GameCanvas.Children.Add(atl.mModel);
            }
        }

        private void GameCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (mRedTeam.WhoIsManual() != null)
            {
                mRedTeam.mAthletes[mRedTeam.GetManualId()].Throw(e.GetPosition(this));
                mBall.Throw();
            }
            else if (mBlueTeam.WhoIsManual() != null)
            {
                mBlueTeam.mAthletes[mBlueTeam.GetManualId()].Throw(e.GetPosition(this));
                mBall.Throw();
            }
        }

        // Выбор игрока для управления
        private void GameCanvas_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point mousePosition = e.GetPosition(GameCanvas);

            // Если курсор находится над красным игроком
            for (int i = 0; i < mRedTeam.mAthletes.Count; i++)
            {
                var ellipseBounds = new Rect(Canvas.GetLeft(mRedTeam.mAthletes[i].mModel), Canvas.GetTop(mRedTeam.mAthletes[i].mModel),
                                      mRedTeam.mAthletes[i].mModel.Width, mRedTeam.mAthletes[i].mModel.Height);

                if (ellipseBounds.Contains(mousePosition))
                {
                    if (mBlueTeam.GetManualId() != -1)
                        mBlueTeam.PopManual(mBlueTeam.GetManualId());

                    mRedTeam.SetManual(i, mousePosition);
                }
            }

            // Если курсор находится над синим игроком
            for (int i = 0; i < mBlueTeam.mAthletes.Count; i++)
            {
                var ellipseBounds = new Rect(Canvas.GetLeft(mBlueTeam.mAthletes[i].mModel), Canvas.GetTop(mBlueTeam.mAthletes[i].mModel),
                                      mBlueTeam.mAthletes[i].mModel.Width, mBlueTeam.mAthletes[i].mModel.Height);

                if (ellipseBounds.Contains(mousePosition))
                {
                    if (mRedTeam.GetManualId() != -1)
                        mRedTeam.PopManual(mRedTeam.GetManualId());

                    mBlueTeam.SetManual(i, mousePosition);
                }
            }
        }
    }

    // Цвет команды
    public enum ColorTeam { Red, Blue, No }

    // Класс конечного автомата игрока
    public class AthleteFSM
    {
        // Стек состояний
        protected Stack<Action> mStates;

        public AthleteFSM()
        {
            mStates = new Stack<Action>();
        }

        // Обновить состояние автомата
        public void Update()
        {
            var currentState = GetCurrentState();
            currentState?.Invoke();
        }

        // Добавить текущее состояние
        public void Push(Action state)
        {
            mStates.Push(state);
        }

        // Удалить текущее состояние
        public Action Pop()
        {
            return mStates.Pop();
        }

        // Вернуть текущее состояние
        public Action? GetCurrentState()
        {
            return mStates.Count != 0 ? mStates.Peek() : null;
        }
    }

    // Класс конечного автомата мяча
    public class BallFSM
    {
        // Состояние
        protected Action mState;

        public BallFSM(Action state)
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

    // Класс команды
    public class Team
    {
        // Список игроков
        public List<Athlete> mAthletes;
        // Список позиций игроков
        public List<Point> mPositions;
        // Цвет команды
        public ColorTeam mColorTeam;

        public Team(Point sizeField, ColorTeam color)
        {
            mColorTeam = color;

            if (mColorTeam == ColorTeam.Red)
            {
                // Инициализация позиций для красной команды
                mPositions =
                [
                    new Point(sizeField.X / 3, sizeField.Y / 3),
                    new Point(sizeField.X / 4, sizeField.Y / 4),
                    new Point(sizeField.X / 8, sizeField.Y - (sizeField.Y / 2)),
                    new Point(sizeField.X / 7, sizeField.Y / 5),
                    new Point(sizeField.X / 6, sizeField.Y - (sizeField.Y / 2))
                ];
            }
            else if (mColorTeam == ColorTeam.Blue)
            {
                // Инициализация позиций для синей команды
                mPositions =
                [
                    new Point(sizeField.X - (sizeField.X / 3), sizeField.Y / 2),
                    new Point(sizeField.X - (sizeField.X / 4), sizeField.Y - sizeField.Y / 5),
                    new Point(sizeField.X - (sizeField.X / 8), sizeField.Y / 2),
                    new Point(sizeField.X - (sizeField.X / 7), sizeField.Y - sizeField.Y / 4),
                    new Point(sizeField.X - (sizeField.X / 6), sizeField.Y - sizeField.Y / 3)
                ];
            }

            // Инициализация объектов игроков
            mAthletes =
            [
                new Athlete(0, mPositions[0], sizeField, mColorTeam),
                new Athlete(1, mPositions[1], sizeField, mColorTeam),
                new Athlete(2, mPositions[2], sizeField, mColorTeam),
                new Athlete(3, mPositions[3], sizeField, mColorTeam),
                new Athlete(4, mPositions[4], sizeField, mColorTeam),
            ];
        }

        // Отрисовка игроков
        public void Draw()
        {
            foreach (Athlete atl in mAthletes)
            {
                atl.Draw();
            }
        }

        // Проверка, является ли кто-нибудь управляемым курсором
        public Athlete? WhoIsManual()
        {
            foreach (Athlete atl in mAthletes)
            {
                if (atl.mIAmManual)
                    return atl;
            }
            return null;
        }

        // Проверка, является ли кто-нибудь хозяином мяча
        public Athlete? WhoIsOwner()
        {
            foreach (Athlete atl in mAthletes)
            {
                if (atl.mAmIOwner)
                    return atl;
            }
            return null;
        }

        // Вернуть идентификатор управляемого курсором игрока
        public int GetManualId()
        {
            Athlete? currManual = WhoIsManual();
            if (currManual != null)
            {
                return currManual.mIdentifier;
            }
            return -1;
        }

        // Вернуть идентификатор хозяина мяча
        public int GetOwnerId()
        {
            Athlete? currManual = WhoIsOwner();
            if (currManual != null)
            {
                return currManual.mIdentifier;
            }
            return -1;
        }

        // Установка управления курсором
        public void SetManual(int i, Point mousePos)
        {
            Athlete? currManual = WhoIsManual();
            if (currManual != null)
            {
                mAthletes[currManual.mIdentifier].mFsm.Pop();
                mAthletes[currManual.mIdentifier].mRoute = currManual.mPosition;
                mAthletes[currManual.mIdentifier].mIAmManual = false;
            }

            mAthletes[i].mFsm.Push(mAthletes[i].Manual);
            mAthletes[i].mIAmManual = true;
            mAthletes[i].mRoute = mousePos;
        }

        // Удаление управления курсором
        public void PopManual(int i)
        {
            mAthletes[i].mFsm.Pop();
            mAthletes[i].mRoute = mAthletes[i].mPosition;
            mAthletes[i].mIAmManual = false;
        }
    }

    // Класс игрока
    public class Athlete
    {
        // Дистанция взятия мяча игроком
        protected const int TAKE_DISTANCE = 36;
        // Ширина отображения игрока
        protected const int ATHLETE_WIDTH = 36;
        // Высота отображения игрока
        protected const int ATHLETE_HEIGHT = 36;
        // Скорость игрока
        protected const double ATHLETE_SPEED = 2.0;
        // ----------------------------------------

        // Уникальный идентификатор игрока
        public int mIdentifier;
        // Фигура отображения игрока
        public Ellipse mModel;
        // Скорость игрока
        public double mSpeed;

        // Текущая позиция игрока
        public Point mPosition;
        // Нижнее ограничение позиции игрока
        public Point mMinPosition;
        // Верхнее ограничение позиции игрока
        public Point mMaxPosition;
        // Направление игрока
        public Point mRoute;

        // Цвет команды игрока
        public ColorTeam mColorTeam;
        // -------------------------

        // Искусственный интеллект игрока
        public AthleteFSM mFsm;
        // Держит ли мяч игрок
        public bool mAmIOwner;
        // Позиция мяча
        public Point mBallPosition;

        // Блокировка игрока
        private int mIAmBlocked;
        private bool AmIBlocked()
        {
            if (mIAmBlocked <= 0)
                return false;
            else
            {
                --mIAmBlocked;
                return true;
            }
        }

        // Управляем ли игрок курсором
        public bool mIAmManual;
        // Позиция ворот для игрока
        public Point mGoalPosition;
        // ------------------------

        // Идентификатор хозяина мяча
        public int mOwnerId;
        // Цвет команды хозяина мяча
        public ColorTeam mOwnerColor;
        // --------------------------

        public Athlete(int id, Point pos, Point sizeField, ColorTeam color)
        {
            mIdentifier = id;
            mColorTeam = color;

            // Инициализация визуального представления игрока
            mModel = new Ellipse();
            mModel.Width = ATHLETE_WIDTH;
            mModel.Height = ATHLETE_HEIGHT;
            mModel.Stroke = Brushes.Black;
            mModel.StrokeThickness = 1;
            mModel.Fill = GetTeamColor();

            // Инициализация позиционирования и ограничений игрового поля
            mPosition = pos;
            mMinPosition.X = ATHLETE_WIDTH / 2;
            mMaxPosition.X = sizeField.X - (ATHLETE_WIDTH / 2); ;
            mMinPosition.Y = ATHLETE_HEIGHT / 2;
            mMaxPosition.Y = sizeField.X - (ATHLETE_HEIGHT / 2);

            // Инициализация позиции ворот для игрока
            if (mColorTeam == ColorTeam.Red)
            {
                mGoalPosition.X = sizeField.X;
                mGoalPosition.Y = mPosition.Y;
            }
            else if (mColorTeam == ColorTeam.Blue)
            {
                mGoalPosition.X = 0;
                mGoalPosition.Y = mPosition.Y;
            }

            // Инициализация скорости игрока
            mSpeed = ATHLETE_SPEED;
            // Инициализация наличия шайбы у игрока
            mAmIOwner = false;
            // Инициалазиция позиции мяча (в центре поля)
            mBallPosition = new Point(sizeField.X / 2, sizeField.Y / 2);
            // Инициализация управления курсором
            mIAmManual = false;

            // Инициализация искусственного интеллекта
            mFsm = new AthleteFSM();
            mFsm.Push(Idle);

            // Игровая задержка
            Thread.Sleep(500);
        }

        // Вернуть цвет команды
        protected SolidColorBrush GetTeamColor()
        {
            return mColorTeam == ColorTeam.Red ? Brushes.LightCoral : Brushes.LightSkyBlue;
        }

        // Нарисовать объект
        public void Draw()
        {
            Canvas.SetLeft(mModel, mPosition.X - (ATHLETE_WIDTH / 2));
            Canvas.SetTop(mModel, mPosition.Y - (ATHLETE_HEIGHT / 2));
        }

        // Двигать игрока
        public void Move(Point route)
        {
            mRoute = route;

            double dx = mRoute.X - mPosition.X;
            double dy = mRoute.Y - mPosition.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance > 18)
            {
                mPosition.X += dx / distance * mSpeed;
                if (mPosition.X > mMaxPosition.X)
                    mPosition.X = mMaxPosition.X;
                else if (mPosition.X < mMinPosition.X)
                    mPosition.X = mMinPosition.X;

                mPosition.Y += dy / distance * mSpeed;
                if (mPosition.Y > mMaxPosition.Y)
                    mPosition.Y = mMaxPosition.Y;
                else if (mPosition.Y < mMinPosition.Y)
                    mPosition.Y = mMinPosition.Y;
            }
        }

        // Взять мяч
        public void Take()
        {
            mAmIOwner = true;
        }

        // Можно ли взять мяч?
        public bool CanITake()
        {
            if (!AmIBlocked())
            {
                double dx = mBallPosition.X - mPosition.X;
                double dy = mBallPosition.Y - mPosition.Y;

                return Math.Sqrt(dx * dx + dy * dy) < TAKE_DISTANCE ? true : false;
            }
            else
                return false;
        }

        // Бросить мяч
        public void Throw(Point route)
        {
            mAmIOwner = false;
            mIAmBlocked = 50;
        }

        // Состояние курсорного управления игроком
        public Action Manual => () =>
        {
            // Передвижение игрока
            Move(mRoute);

            // Если игрок может взять мяч
            if (CanITake() && !mAmIOwner)
                Take();
        };

        // Состояние блуждания игрока
        public Action Idle => () =>
        {
            double dx = mBallPosition.X - mPosition.X;
            double dy = mBallPosition.Y - mPosition.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance < (TAKE_DISTANCE * 10) && !AmIBlocked())
                mFsm.Push(Steal);
        };

        // Состояние атаки
        public Action Attack => () =>
        {
            if (mAmIOwner && mOwnerId == mIdentifier && mOwnerColor == mColorTeam)
            {
                mRoute = mGoalPosition;
                Move(mRoute);
            }
            else
            {
                mAmIOwner = false;
                mIAmBlocked = 20;
                mRoute = mBallPosition;
                mFsm.Pop();
                mFsm.Pop();
            }
        };

        // Состояние преследования мяча
        public Action Steal => () =>
        {
            mRoute = mBallPosition;
            Move(mRoute);

            // Если игрок может взять мяч
            if (CanITake() && !mAmIOwner)
            {
                Take();
                mFsm.Push(Attack);
            }
        };
    }

    // Класс мяча
    public class Ball
    {
        // Скорость броска мяча
        protected const double BALL_THROW_SPEED = 10.0;
        // Ширина отображения мяча
        protected const int BALL_WIDTH = 28;
        // Высота отображения мяча
        protected const int BALL_HEIGHT = 20;
        // --------------------------------

        // Фигура отображения мяча
        public Ellipse mModel;
        // Скорость мяча
        public double mSpeed;

        // Позиция мяча
        public Point mPosition;
        // Нижнее ограничение позиции игрока
        public Point mMinPosition;
        // Верхнее ограничение позиции игрока
        public Point mMaxPosition;
        // Направление движения мяча
        public Point mRoute;
        // -----------------

        // Конечный автомат
        public BallFSM mFsm;
        // Взят ли мяч
        public bool mAmITaked;

        public Ball(Point pos, Point sizeField)
        {
            // Начальная скорость мяча
            mSpeed = 0.0;

            // Инициализация визуального представления мяча
            mModel = new Ellipse();
            mModel.Width = BALL_WIDTH;
            mModel.Height = BALL_HEIGHT;
            mModel.Fill = Brushes.Brown;
            mModel.Stroke = Brushes.Black;
            mModel.StrokeThickness = 1;

            // Начальная позиция мяча
            mPosition = pos;
            // Инициализация позиционирования и ограничений игрового поля
            mMinPosition.X = BALL_WIDTH / 2;
            mMaxPosition.X = sizeField.X - (BALL_WIDTH / 2);
            mMinPosition.Y = BALL_HEIGHT / 2;
            mMaxPosition.Y = sizeField.X - (BALL_HEIGHT / 2);

            // Инициализация конечного автомата
            mFsm = new BallFSM(Free);

            // Мяч не взят
            mAmITaked = false;
        }

        // Нарисовать объект
        public void Draw()
        {
            Canvas.SetLeft(mModel, mPosition.X - (BALL_WIDTH / 2));
            Canvas.SetTop(mModel, mPosition.Y - (BALL_HEIGHT / 2));
        }

        // Мяч брошен
        public void Throw()
        {
            mSpeed = BALL_THROW_SPEED;
            mAmITaked = false;
            mFsm.Set(Thrown);
        }

        // Мяч забит
        public void Goal()
        {
            mSpeed = 0;
            mAmITaked = false;
            mFsm.Set(Thrown);
        }

        // Мяч несут
        public Action Carry => () =>
        {
            double dx = mRoute.X - mPosition.X;
            double dy = mRoute.Y - mPosition.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance > 1)
            {
                mPosition.X += dx / distance * mSpeed;
                if (mPosition.X > mMaxPosition.X)
                    mPosition.X = mMaxPosition.X;
                else if (mPosition.X < mMinPosition.X)
                    mPosition.X = mMinPosition.X;

                mPosition.Y += dy / distance * mSpeed;
                if (mPosition.Y > mMaxPosition.Y)
                    mPosition.Y = mMaxPosition.Y;
                else if (mPosition.Y < mMinPosition.Y)
                    mPosition.Y = mMinPosition.Y;
            }
        };

        // Мяч лежит
        public Action Free => () =>
        {
            // Если мяч взят, перевести его в активное состояние
            if (mAmITaked)
                mFsm.Set(Carry);
        };

        // Мяч брошен
        public Action Thrown => () =>
        {
            double dx = mRoute.X - mPosition.X;
            double dy = mRoute.Y - mPosition.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance > 10)
            {
                mPosition.X += dx / distance * mSpeed;
                if (mPosition.X > mMaxPosition.X)
                    mPosition.X = mMaxPosition.X;
                else if (mPosition.X < mMinPosition.X)
                    mPosition.X = mMinPosition.X;

                mPosition.Y += dy / distance * mSpeed;
                if (mPosition.Y > mMaxPosition.Y)
                    mPosition.Y = mMaxPosition.Y;
                else if (mPosition.Y < mMinPosition.Y)
                    mPosition.Y = mMinPosition.Y;
            }

            // Уменьшать скрость мяча
            mSpeed -= 0.1;

            // Если мяч остановился, перевести его в свободное состояние
            if (mSpeed <= 0)
                mFsm.Set(Free);
        };
    }

    // Класс ворот
    public class Goal
    {
        // Ширина ворот
        protected const int GOAL_WIDTH = 60;
        // Высота ворот
        protected const int GOAL_HEIGHT = 600;
        // ---------------------------------

        // Позиция ворот
        public Point mPosition;
        // Принадлежность ворот
        public ColorTeam mColorTeam;
        // Визуальное отображение ворот
        public Rectangle mModel;

        public Goal(Point pos, ColorTeam color)
        {
            // Позиция ворот
            mPosition = pos;
            // Принадлежность ворот
            mColorTeam = color;

            // Инициализация визуального представления
            mModel = new Rectangle();
            mModel.Width = GOAL_WIDTH;
            mModel.Height = GOAL_HEIGHT;
            mModel.Fill = GetTeamColor();
        }

        // Вернуть цвет команды
        private SolidColorBrush GetTeamColor()
        {
            return mColorTeam == ColorTeam.Red ? Brushes.LightCoral : Brushes.LightSkyBlue;
        }

        // Нарисовать объект
        public void Draw()
        {
            Canvas.SetLeft(mModel, mPosition.X - (GOAL_WIDTH / 2));
            Canvas.SetTop(mModel, mPosition.Y - (GOAL_HEIGHT / 2));
        }
    }
}