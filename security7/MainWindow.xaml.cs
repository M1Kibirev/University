using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab7
{
    public partial class MainWindow : Window
    {
        private string _encryptable;
        private string _decryptable;

        public MainWindow()
        {
            InitializeComponent();

            wOutput.Items.Add("Добро подаловать в программу шифрования методом Хэмминга!");
            wEncryptable.Text = "ПРИВЕТ, МИР!";

            _encryptable = wEncryptable.Text;
        }

        private void Encrypte_Click(object sender, RoutedEventArgs e)
        {
            wOutput.Items.Add("______________________________________________________________________________________________________________");

            _encryptable = wEncryptable.Text;

            var binary = Utilities.TextToBinary(_encryptable);
            var encrypted = Utilities.Encrypte(binary);

            wDecryptable.Text = Utilities.BinaryToText(encrypted);
            _decryptable = Utilities.BinaryToText(encrypted);

            wOutput.Items.Add($"Шифруемая строка: {_encryptable}");
            wOutput.Items.Add($"Двоичное представление: {binary}");
            wOutput.Items.Add($"Зашифрованное двоичное представление: {encrypted}");
            wOutput.Items.Add($"Зашифрованная строка: {_decryptable}");
        }

        private void Break_Click(object sender, RoutedEventArgs e)
        {
            wOutput.Items.Add("______________________________________________________________________________________________________________");

            _decryptable = wDecryptable.Text;
            _decryptable = Utilities.BinaryToText(Utilities.Break(Utilities.TextToBinary(_decryptable)));
            wDecryptable.Text = _decryptable;

            wOutput.Items.Add($"Зашифрованная строка: {_decryptable}");
        }

        private void Decrypte_Click(object sender, RoutedEventArgs e)
        {
            wOutput.Items.Add("______________________________________________________________________________________________________________");

            _decryptable = wDecryptable.Text;

            var binary = Utilities.TextToBinary(_decryptable);
            var decrypted = Utilities.Decrypte(binary);

            wEncryptable.Text = Utilities.BinaryToText(decrypted);
            _encryptable = Utilities.BinaryToText(decrypted);

            wOutput.Items.Add($"Дешифруемая строка: {_decryptable}");
            wOutput.Items.Add($"Двоичное представление: {binary}");
            wOutput.Items.Add($"Расшифрованное двоичное представление: {decrypted}");
            wOutput.Items.Add($"Расшифрованная строка: {_encryptable}");
        }
    }
}