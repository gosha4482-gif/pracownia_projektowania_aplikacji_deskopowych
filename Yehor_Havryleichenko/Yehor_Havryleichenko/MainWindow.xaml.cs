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

namespace Zadanie_Yehor_Havryleichenko
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {

            InitializeComponent();
        }




        private void przycisk_Click(object sender, RoutedEventArgs e)
        {
            listwiw.Items.Add(text.Text + " - " + data.SelectedDate);
        }
    }
}