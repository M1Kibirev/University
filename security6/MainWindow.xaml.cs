using System.Windows;

namespace lab6
{
    public partial class MainWindow : Window
    {
        private string _message;

        private int[] _key = [];
        private int[] _generator = [];
        private int[] _gamma = [];

        public MainWindow()
        {
            InitializeComponent();

            wEncryptable.Text = "ПРИВЕТ, МИР!";
            _message = wEncryptable.Text;

            wOutput.Items.Add("Добро пожаловать в программу потокового шифрования!");
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            wOutput.Items.Add("________________________________________________________________________________________________");

            _message = wEncryptable.Text;

            _key = Utilities.GetKey();
            _generator = Utilities.GetGenerator(_key);
            _gamma = Utilities.GetGamma(_message.Length, _generator);

            wOutput.Items.Add($"Ключ: {string.Join(", ", _key)}");
            wOutput.Items.Add($"Генератор: {string.Join(", ", _generator)}");
            wOutput.Items.Add($"Гамма: {string.Join(", ", _gamma)}");
        }

        private void Encrypte_Click(object sender, RoutedEventArgs e)
        {
            wOutput.Items.Add("________________________________________________________________________________________________");

            _message = wEncryptable.Text;

            wOutput.Items.Add($"Зашифрованная строка: {Utilities.Encrypte(_message, _generator)}");
            wDecryptable.Text = Utilities.Encrypte(_message, _generator);
        }

        private void Decrypte_Click(object sender, RoutedEventArgs e)
        {
            wOutput.Items.Add("________________________________________________________________________________________________");

            _message = wDecryptable.Text;

            wOutput.Items.Add($"Дешифрованная строка: {Utilities.Decrypte(_message, _generator)}");
            wEncryptable.Text = Utilities.Decrypte(_message, _generator);
        }
    }
}