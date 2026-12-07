using System.Windows;

namespace PR7_171126
{
    public partial class Dialog : Window
    {
        public int N { get; private set; }      //Введенное значение, которое мы хотим передать

        public Dialog(string t)
        {
            InitializeComponent();
            Txt.Text = t;                       //тот самый приветственный текст
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            //проверяем на текст
            if (!int.TryParse(vvod.Text, out int x))
            {
                MessageBox.Show("Введите целое число.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            //проверяем на отрицательность
            if (x < 0)
            {
                MessageBox.Show("Число не может быть отрицательным.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            N = x;
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}




