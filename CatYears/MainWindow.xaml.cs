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
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace CatYears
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
        private void Button_catYears_Click(object sender, RoutedEventArgs e)
        {

            string input = catHumanYears.Text;
            if (int.TryParse(input, out int number))
            {
                int catHumanYears = number;
                int catYears = calculateCatYears(catHumanYears);
                catImage.Visibility = Visibility.Visible;
                if (catYears > 0 && catYears < 20)
                {
                    catImage.Source = new BitmapImage(new Uri(@"pack://application:,,,/images/young-cat-image.png", UriKind.Absolute));
                }
                else if (catYears >= 20 && catYears < 40)
                {
                    catImage.Source = new BitmapImage(new Uri(@"pack://application:,,,/images/adult-cat-image.png", UriKind.Absolute));
                }
                //CatYears > 40
                else
                {
                    catImage.Source = new BitmapImage(new Uri(@"pack://application:,,,/images/old-cat-image.png", UriKind.Absolute));
                }
                resultText.Text = "Your cat is " + catYears + " years old";
            }
            else
            {
                resultText.Text = "Cat age must be a number";
            }
        }

        private int calculateCatYears(int years)
        {
            if (years == 0) { throw new ArgumentException("Age of the cat cannot be null"); }
            else
            {
                return years * 7;
            }
        }
    }   

}
