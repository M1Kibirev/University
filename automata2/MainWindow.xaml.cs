using System.Diagnostics;
using System.Numerics;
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

namespace automata2
{
    public partial class MainWindow : Window
    {
        private const double PLAYER_SPEED = 2;
        private const double BALL_SPEED = 2;
        private const double PLAYER_WIDTH = 40;
        private const double PLAYER_HEIGHT = 40;
        private const double BALL_WIDTH = 30;
        private const double BALL_HEIGHT = 20;
        private const int MAX_WIDTH = 1200;
        private const int MAX_HEIGHT = 600;
        private const int TAKE_DISTANCE = 20;

        private Ellipse mFigureAthlete;
        private Ellipse mFigureBall;
        private Athlete mAthlete;
        private Ball mBall;
        private DispatcherTimer mTimer;

        private Rectangle mLeftGoal;
        private Rectangle mRightGoal;

        public MainWindow()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            mFigureAthlete = new Ellipse();
            mFigureBall = new Ellipse();

            Point startAthletePosition = new Point(MAX_WIDTH / 3, MAX_HEIGHT / 2);
            Point startBallPosition = new Point(MAX_WIDTH / 2, MAX_HEIGHT / 2);
            Point minPosition = new Point(PLAYER_WIDTH / 2, PLAYER_HEIGHT / 2);
            Point maxPosition = new Point(MAX_WIDTH - (PLAYER_WIDTH), MAX_HEIGHT - (PLAYER_HEIGHT));

            mAthlete = new Athlete(startAthletePosition, PLAYER_SPEED, minPosition, maxPosition);
            mBall = new Ball(startBallPosition, minPosition, maxPosition);

            mFigureAthlete.Height = PLAYER_HEIGHT;
            mFigureAthlete.Width = PLAYER_WIDTH;
            mFigureAthlete.Fill = Brushes.LightCoral;
            mFigureAthlete.Stroke = Brushes.Black;
            mFigureAthlete.StrokeThickness = 2;

            mFigureBall.Height = BALL_HEIGHT;
            mFigureBall.Width = BALL_WIDTH;
            mFigureBall.Fill = Brushes.Brown;
            mFigureBall.Stroke = Brushes.Black;
            mFigureBall.StrokeThickness = 1;

            mLeftGoal = new Rectangle();
            mRightGoal = new Rectangle();

            mLeftGoal.Width = 60;
            mLeftGoal.Height = 600;
            mLeftGoal.Fill = Brushes.Green;

            mRightGoal.Width = 60;
            mRightGoal.Height = 600;
            mRightGoal.Fill = Brushes.Green;

            GameCanvas.Children.Add(mLeftGoal);
            GameCanvas.Children.Add(mRightGoal);

            DrawGoals();

            GameCanvas.Children.Add(mFigureAthlete);
            GameCanvas.Children.Add(mFigureBall);

            DrawObject(mBall);
            DrawObject(mAthlete);

            mTimer = new DispatcherTimer();
            mTimer.Interval = TimeSpan.FromMilliseconds(10);
            mTimer.Tick += UpdateGame;
            mTimer.Start();
        }

        public void UpdateGame(object sender, EventArgs e)
        {
            mAthlete.update(Mouse.GetPosition(GameCanvas));

            double dx = mAthlete.mPosition.X - mBall.mPosition.X;
            double dy = mAthlete.mTarget.Y - mBall.mPosition.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance < TAKE_DISTANCE && mBall.isStopped)
            {
                mBall.Take(mAthlete.mPosition);
            }
            else if (mBall.isTaken)
            {
                mBall.Update(mAthlete.mPosition);
            }
            else if (mBall.isThrown)
            {
                mBall.Update(Mouse.GetPosition(GameCanvas));
            }

            if (mBall.isGoal)
            {
                mBall.isGoal = false;
                mAthlete.mPosition = new Point(MAX_WIDTH / 3, MAX_HEIGHT / 2);
            }

            DrawObject(mBall);
            DrawObject(mAthlete);
        }

        public void DrawObject(Athlete obj)
        {
            Canvas.SetLeft(mFigureAthlete, obj.mPosition.X - (PLAYER_WIDTH / 2));
            Canvas.SetTop(mFigureAthlete, obj.mPosition.Y - (PLAYER_HEIGHT / 2));
        }

        public void DrawObject(Ball obj)
        {
            Canvas.SetLeft(mFigureBall, obj.mPosition.X - (BALL_WIDTH / 2));
            Canvas.SetTop(mFigureBall, obj.mPosition.Y - (BALL_HEIGHT / 2));
        }

        public void DrawGoals()
        {
            Canvas.SetLeft(mLeftGoal, 0);
            Canvas.SetTop(mLeftGoal, 0);
            Canvas.SetLeft(mRightGoal, MAX_WIDTH - 79);
            Canvas.SetTop(mRightGoal, 0);
        }

        private void GameCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            mBall.Drop(e.GetPosition(this));
        }
    }

    public class Athlete
    {
        public Point mPosition;
        public Point mTarget;
        public double mSpeed;

        public Point mMinPosition;
        public Point mMaxPosition;

        public Athlete(Point point, double speed, Point min, Point max)
        {
            mPosition = point;
            mSpeed = speed;
            mMinPosition = min;
            mMaxPosition = max;
        }

        public void update(Point trgt)
        {
            this.mTarget = trgt;

            double dx = this.mTarget.X - this.mPosition.X;
            double dy = this.mTarget.Y - this.mPosition.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance > 1)
            {
                this.mPosition.X += dx / distance * this.mSpeed;
                if (this.mPosition.X > mMaxPosition.X)
                    this.mPosition.X = mMaxPosition.X;
                else if (this.mPosition.X < mMinPosition.X)
                    this.mPosition.X = mMinPosition.X;

                this.mPosition.Y += dy / distance * this.mSpeed;
                if (this.mPosition.Y > mMaxPosition.Y)
                    this.mPosition.Y = mMaxPosition.Y;
                else if (this.mPosition.Y < mMinPosition.Y)
                    this.mPosition.Y = mMinPosition.Y;
            }
        }
    }

    public class Ball
    {
        private const double MAX_BALL_SPEED = 5;

        public Point mPosition;
        public Point mTarget;
        public double mSpeed;

        public bool isTaken;
        public bool isThrown;
        public bool isStopped;

        public Point mMinPosition;
        public Point mMaxPosition;

        public double mThrownDx;
        public double mThrownDy;
        public double mThrownDistance;

        public bool isGoal;

        public Ball(Point pos, Point min, Point max)
        {
            mPosition = pos;
            mSpeed = MAX_BALL_SPEED;
            isTaken = false;
            isThrown = false;
            isStopped = true;
            isGoal = false;

            mMinPosition = min;
            mMaxPosition = max;
        }

        public void Take(Point trgt)
        {
            isStopped = false;
            isTaken = true;
            Update(trgt);
        }

        public void Drop(Point trgt)
        {
            isTaken = false;
            isThrown = true;
            Update(trgt);
        }

        public void Goal()
        {
            isGoal = true;

            this.mPosition.X = (mMaxPosition.X / 2);
            this.mPosition.Y = (mMaxPosition.Y / 2);

            this.isTaken = false;
            this.isThrown = false;
            this.isStopped = true;
            this.mSpeed = MAX_BALL_SPEED;

            this.mThrownDx = 0;
            this.mThrownDy = 0;
            this.mThrownDistance = 0;
        }

        public void Update(Point trgt)
        {
            if (!isStopped)
            {
                if (isTaken)
                {
                    if (this.mPosition.X > mMaxPosition.X - 60)
                    {
                        Goal();
                    }
                    else if (this.mPosition.X < mMinPosition.X + 60)
                    {
                        Goal();
                    }
                    else
                    {
                        this.mPosition = trgt;
                    }
                }
                else if (isThrown && this.mSpeed == MAX_BALL_SPEED)
                {
                    this.mTarget = trgt;

                    this.mThrownDx = this.mTarget.X - this.mPosition.X;
                    this.mThrownDy = this.mTarget.Y - this.mPosition.Y;
                    this.mThrownDistance = Math.Sqrt(mThrownDx * mThrownDx + mThrownDy * mThrownDy);

                    this.mSpeed -= 0.01;
                }
                else if (isThrown && !(mSpeed <= 0))
                {
                    this.mPosition.X += (mThrownDx / mThrownDistance) * this.mSpeed;
                    if (this.mPosition.X > mMaxPosition.X - 60)
                    {
                        Goal();
                    }
                    else if (this.mPosition.X < mMinPosition.X + 60)
                    {
                        Goal();
                    }

                    if (!this.isStopped)
                    {
                        this.mPosition.Y += (mThrownDy / mThrownDistance) * this.mSpeed;
                        if (this.mPosition.Y > mMaxPosition.Y)
                            this.mPosition.Y = mMaxPosition.Y;
                        else if (this.mPosition.Y < mMinPosition.Y)
                            this.mPosition.Y = mMinPosition.Y;

                        this.mSpeed -= 0.05;
                    }
                }
                else if (mSpeed <= 0)
                {
                    this.isTaken = false;
                    this.isThrown = false;
                    this.isStopped = true;
                    this.mSpeed = MAX_BALL_SPEED;

                    this.mThrownDx = 0;
                    this.mThrownDy = 0;
                    this.mThrownDistance = 0;
                }
            }
        }
    }
}