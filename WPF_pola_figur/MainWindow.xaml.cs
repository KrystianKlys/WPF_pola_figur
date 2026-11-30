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

namespace WPF_pola_figur
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Obicz_pole_kw_Click(object sender, RoutedEventArgs e)
        {
            int TBkwadratBok;
            if (int.TryParse(TBkwadrat.Text, out TBkwadratBok))
            {
                var pole = TBkwadratBok * TBkwadratBok;
                pole_kw.Text = pole.ToString();
            }
            else
            {
                MessageBox.Show("Nie");
            }
            
        }

        private void Obicz_obwod_kw_Click(object sender, RoutedEventArgs e)
        {
            int TBkwadratBok;
            if(int.TryParse(TBkwadrat.Text, out TBkwadratBok))
            {
                var obwod = TBkwadratBok * 4;
                obwod_kw.Text = obwod.ToString();
            }
            else
            {
                MessageBox.Show("Nie");
            }
            
            
        }

        private void Obicz_pole_prostkat_Click(object sender, RoutedEventArgs e)
        {
            int TBprostokantbok;
            int TBprostokantbok2;
            if (int.TryParse(TBprostokant.Text, out TBprostokantbok) && int.TryParse(TBprostokant2.Text, out TBprostokantbok2))
            {
                int pole = TBprostokantbok * TBprostokantbok2;
                pole_prostokat.Text = pole.ToString();
            }
            else
            {
                MessageBox.Show("Nie");
            }

        }

        private void Obicz_obwod_prostkat_Click(object sender, RoutedEventArgs e)
        {
            int TBprostokantbok;
            int TBprostokantbok2;
            if (int.TryParse(TBprostokant.Text, out TBprostokantbok) && int.TryParse(TBprostokant2.Text, out TBprostokantbok2))
            {
                var obwod = 2 * TBprostokantbok + 2 * TBprostokantbok2;
                obwod_prostokat.Text = obwod.ToString();
            }
            else
            {
                MessageBox.Show("Nie");
            }
        }
    }
}