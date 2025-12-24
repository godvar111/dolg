using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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

namespace dolg
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public MainWindow()
        {
            InitializeComponent();
            chetotam();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            itog.Text = "";
            double chislo;
            if (BBOD.Text == "")
            {
                MessageBox.Show("введите число");
                
            }
            if(!double.TryParse(BBOD.Text, out chislo))
            {
                MessageBox.Show("Введите число через запятую, или просто число, а не текст!");
            }
                
                string izz = iz.Text;
                string BBB = BB.Text;


            if (izz == "Метров")
            {
                if (BBB == "Метры") chislo=chislo *1  ;
                if (BBB == "Километры") chislo=chislo*0.001;
                if (BBB == "Сантиметры") chislo=chislo*100;
                if (BBB == "миллиметры") chislo=chislo*1000;
            }
            if (izz == "Километров")
            {
                if (BBB == "Метры") chislo = chislo * 1000;
                if (BBB == "Километры") chislo = chislo * 1;
                if (BBB == "Сантиметры") chislo = chislo * 100000;
                if (BBB == "миллиметры") chislo = chislo * 1000000;
            }
            if (izz == "Сантиметров")
            {
                if (BBB == "Метры") chislo = chislo * 0.01;
                if (BBB == "Километры") chislo = chislo * 0.00001;
                if (BBB == "Сантиметры") chislo = chislo * 1;
                if (BBB == "миллиметры") chislo = chislo * 10;
            }
            if (izz == "миллиметров")
            {
                if (BBB == "Метры") chislo = chislo * 0.001;
                if (BBB == "Километры") chislo = chislo * 0.000001;
                if (BBB == "Сантиметры") chislo = chislo * 0.1;
                if (BBB == "миллиметры") chislo = chislo * 1;
            }
            if (izz == "килограммов")
            {
                if (BBB == "килограммы") chislo = chislo * 1;
                if (BBB == "граммы") chislo = chislo * 1000;
                if (BBB == "тонны") chislo = chislo * 0.001;
            }
            if (izz == "граммов")
            {
                if (BBB == "килограммы") chislo = chislo * 0.001;
                if (BBB == "граммы") chislo = chislo * 1;
                if (BBB == "тонны") chislo = chislo * 0.000001;
            }
            if (izz == "тонн")
            {
                if (BBB == "килограммы") chislo = chislo * 1000;
                if (BBB == "граммы") chislo = chislo * 1000000;
                if (BBB == "тонны") chislo = chislo * 1;
            }
            itog.Text = Convert.ToString(chislo);
        }

         public void chetotam()
        {
            if (velechini.IsChecked == true) 
            {
                iz.Items.Clear();
                iz.Items.Add("Метров");
                iz.Items.Add("Километров");
                iz.Items.Add("Сантиметров");
                iz.Items.Add("миллиметров");
                
                BB.Items.Clear();
                BB.Items.Add("Метры");
                BB.Items.Add("Километры");
                BB.Items.Add("Сантиметры");
                BB.Items.Add("миллиметры");
                
                iz.SelectedIndex = 0;
                BB.SelectedIndex = 0;
            }
            else
            {
                iz.Items.Clear();
                BB.Items.Clear();
                iz.Items.Add("килограммов");
                iz.Items.Add("граммов");
                iz.Items.Add("тонн");
                BB.Items.Add("килограммы");
                BB.Items.Add("граммы");
                BB.Items.Add("тонны");
                iz.SelectedIndex = 0;
                BB.SelectedIndex = 0;
            }

        }

        private void pomen_Click(object sender, RoutedEventArgs e)
        {
            if (velechini.IsChecked == true)
            {
                iz.Items.Clear();
                iz.Items.Add("Метров");
                iz.Items.Add("Километров");
                iz.Items.Add("Сантиметров");
                iz.Items.Add("миллиметров");
                
                BB.Items.Clear();
                BB.Items.Add("Метры");
                BB.Items.Add("Километры");
                BB.Items.Add("Сантиметры");
                BB.Items.Add("миллиметры");
                
                iz.SelectedIndex = 0;
                BB.SelectedIndex = 0;
            }
            else
            {
                iz.Items.Clear();
                BB.Items.Clear();
                iz.Items.Add("килограммов");
                iz.Items.Add("граммов");
                iz.Items.Add("тонн");
                BB.Items.Add("килограммы");
                BB.Items.Add("граммы");
                BB.Items.Add("тонны");
                iz.SelectedIndex = 0;
                BB.SelectedIndex = 0;
            }
        }
    }
}
