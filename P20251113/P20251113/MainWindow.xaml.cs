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

namespace P20251113
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void radioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (radioButton1.IsChecked == true)
            {
                rectangle.Fill = new SolidColorBrush(Colors.Red);
            }
            else if (radioButton2.IsChecked == true)
            {
                rectangle.Fill = new SolidColorBrush(Colors.Green);
            }
            else if (radioButton3.IsChecked == true)
            {
                rectangle.Fill = new SolidColorBrush(Colors.Blue);
            }
        }
    }
}