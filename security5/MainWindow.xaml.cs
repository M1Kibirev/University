using System.Windows;

namespace lab5
{
    public partial class MainWindow : Window
    {
        private int[] _pBlock1 = [];
        private int[] _pBlock2 = [];
        private int[] _sBlock = [];

        public MainWindow()
        {
            InitializeComponent();

            wOutput.Items.Add("Добро пожаловать в программу шифрования текста с помощью SP-сетей!");
            wEncryptable.Text = "ЖП";
        }

        private void CreateSpNet_Click(object sender, RoutedEventArgs e)
        {
            wOutput.Items.Add($"________________________________________________________________________________________________");

            _pBlock1 = Utilities.Permute(32);
            _pBlock2 = Utilities.Permute(32);
            _sBlock = Utilities.Permute(16);

            wOutput.Items.Add($"1-й P-блок: {string.Join(", ", _pBlock1)}");
            wOutput.Items.Add($"2-й P-блок: {string.Join(", ", _pBlock2)}");
            wOutput.Items.Add($"S-блок: {string.Join(", ", _sBlock)}");
        }

        private void Encrypte_Click(object sender, RoutedEventArgs e)
        {
            wOutput.Items.Add($"________________________________________________________________________________________________");

            string word = Utilities.Concatenate([
                Utilities.CharToBinary(wEncryptable.Text[0]),
                Utilities.CharToBinary(wEncryptable.Text[1])]);

            wOutput.Items.Add($"Исходное слово: {wEncryptable.Text}");
            wOutput.Items.Add($"Исходная последовательность: {word}");

            var encrypted = Utilities.EncrypteByPermutation(word, _pBlock1);
            encrypted = Utilities.EncrypteBySubstitutions(encrypted, _sBlock);
            encrypted = Utilities.EncrypteByPermutation(encrypted, _pBlock2);

            wOutput.Items.Add($"Закодированная последовательность: {encrypted}");
            wOutput.Items.Add($"Закодированное слово: {Utilities.BinaryToString(encrypted)}");

            wDecryptable.Text = Utilities.BinaryToString(encrypted);
        }

        private void Decrypte_Click(object sender, RoutedEventArgs e)
        {
            wOutput.Items.Add($"________________________________________________________________________________________________");

            string word = Utilities.Concatenate([
                Utilities.CharToBinary(wDecryptable.Text[0]),
                Utilities.CharToBinary(wDecryptable.Text[1])]);

            wOutput.Items.Add($"Исходное слово: {wDecryptable.Text}");
            wOutput.Items.Add($"Двоичное представление: {word}");

            var decrypted = Utilities.DecrypteByPermutation(word, _pBlock2);
            decrypted = Utilities.DecrypteBySubstitutions(decrypted, _sBlock);
            decrypted = Utilities.DecrypteByPermutation(decrypted, _pBlock1);

            wOutput.Items.Add($"Декодированная последовательность: {decrypted}");
            wOutput.Items.Add($"Декодированное слово: {Utilities.BinaryToString(decrypted)}");

            wEncryptable.Text = Utilities.BinaryToString(decrypted);
        }

    }
}