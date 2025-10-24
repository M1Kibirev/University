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

namespace lab8
{
    public partial class MainWindow : Window
    {
        private int _p;
        private int _q;
        private int _n;
        private int _f;
        private int _e;
        private int _d;

        public MainWindow()
        {
            InitializeComponent();

            wOutput.Items.Add($"Добро пожаловать в программу RSA шифрования!");
            wEncryptable.Text = "113";
        }

        private void Encode_Click(object sender, RoutedEventArgs exception)
        {
            wOutput.Items.Add($"____________________________________________________________________");

            var encrypted = Utilities.Encrypt(int.Parse(wEncryptable.Text), _e, _n);

            wOutput.Items.Add($"Исходное сообщение: {wEncryptable.Text}");
            wOutput.Items.Add($"Зашифрованное сообщение: {encrypted}");
            wDecryptable.Text = encrypted.ToString();
        }

        private void Decode_Click(object sender, RoutedEventArgs exception)
        {
            wOutput.Items.Add($"____________________________________________________________________");

            var decrypted = Utilities.Decrypt(int.Parse(wDecryptable.Text), _d, _n);

            wOutput.Items.Add($"Исходное сообщение: {wDecryptable.Text}");
            wOutput.Items.Add($"Расшифрованное сообщение: {decrypted}");
            wEncryptable.Text = decrypted.ToString();
        }

        private void Generate_Click(object sender, RoutedEventArgs exception)
        {
            wOutput.Items.Add($"____________________________________________________________________");

            (_p, _q) = Utilities.GenerateDistinctPrimes(GetBitLength(int.Parse(wEncryptable.Text)));
            _n = Utilities.CalculateN(_p, _q);
            _f = Utilities.CalculateEuler(_p, _q);
            _e = Utilities.SelectE(_f);
            _d = Utilities.CalculateD(_e, _f);

            wOutput.Items.Add($"Дополнительно: p = {_p}, q = {_q}, n = {_n}, f = {_f}, e = {_e}, d = {_d}");
            wOutput.Items.Add($"Публичный ключ: e = {_e}, n = {_n}");
            wOutput.Items.Add($"Приватный ключ: d = {_d}, n = {_n}");
        }

        // Вернуть длину сообщения
        private static int GetBitLength(int number)
        {
            return number == 0 ? 0 : (int)(Math.Floor(Math.Log(number, 2)) + 1);
        }
    }
}