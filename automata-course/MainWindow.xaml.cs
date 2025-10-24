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

namespace course
{
    public partial class MainWindow : Window
    {
        private Game? _game;

        private bool _isRunning;

        public MainWindow()
        {
            InitializeComponent();
            _isRunning = false;

            AiModeButton.IsChecked = true;
        }

        private void Launch_Click(object sender, RoutedEventArgs e)
        {
            var size = int.Parse(SizeTextBox.Text);

            if (!_isRunning)
            {
                if (size >= 5 && size <= 20)
                {
                    TitleLabel.Foreground = Brushes.Red;
                    _game = new(GameFieldCanvas, int.Parse(SizeTextBox.Text), AiModeButton.IsChecked == true);
                    _isRunning = true;
                    LaunchButton.Content = "Завершить";
                }
                else
                    MessageBox.Show("Выберите адекватный размер игрового поля (5-20)!", "Рекомендация", MessageBoxButton.OK, MessageBoxImage.Asterisk);
            }
            else
            {
                _isRunning = false;
                GameFieldCanvas.Children.Clear();
                LaunchButton.Content = "Начать";
                TitleLabel.Foreground = Brushes.White;
            }
        }

        private void SetPoint_Click(object sender, MouseButtonEventArgs e)
        {
            if (_isRunning)
            {
                Point mousePosition = e.GetPosition(GameFieldCanvas);
                _game?.SetPoint(mousePosition);
                UserScoreLabel.Content = $"Ваш счёт: {_game?.UserScore()}";
                AiScoreLabel.Content = $"Счёт ИИ: {_game?.AiScore()}";
                TitleLabel.Foreground = _game?.UserStep == true ? Brushes.Red : Brushes.Blue;

                if (_game?.UserScore() >= 20)
                {
                    if (MessageBox.Show("Вы победили!", "Поздравляем!", MessageBoxButton.OK, MessageBoxImage.Exclamation, MessageBoxResult.OK) == MessageBoxResult.OK)
                    {
                        _isRunning = false;
                        GameFieldCanvas.Children.Clear();
                        LaunchButton.Content = "Начать";
                        TitleLabel.Foreground = Brushes.White;
                    }
                }

                if (_game?.AiScore() >= 20)
                {
                    if (MessageBox.Show("Вы проиграли!", "Сочувствуем!", MessageBoxButton.OK, MessageBoxImage.Exclamation, MessageBoxResult.OK) == MessageBoxResult.OK)
                    {
                        _isRunning = false;
                        GameFieldCanvas.Children.Clear();
                        LaunchButton.Content = "Начать";
                        TitleLabel.Foreground = Brushes.White;
                    }
                }
            }
        }
    }
}