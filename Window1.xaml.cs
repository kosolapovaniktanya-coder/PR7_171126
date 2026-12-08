using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PR7_171126
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }
        private void Check(object sender, RoutedEventArgs e)
        {
            string x = txt.Text;
            int[] y = new int[4];
            for (int i = 0; i < 4; i++)
            {
                y[i] = (int)(x[i]);
            }
            if (y[0] + y[1] == y[2] + y[3])
                MessageBox.Show("Сумма двух первых цифр равна сумме двух последних!");
            else
                MessageBox.Show("Сумма двух первых цифр НЕ равна сумме двух последних!");
        }
    }
}
