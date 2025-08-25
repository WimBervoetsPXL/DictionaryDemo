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

namespace DictionaryDemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string[] array = new string[10];
        Dictionary<string, string> dictionary = new Dictionary<string, string>();


        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //toevoegen aan array
            array[0] = "Wim"; //eerste element
            array[1] = "Ruben"; //tweede element
                                //...

            //toevoegen aan dictionary
            dictionary.Add("Wim", "0473 ...");
            dictionary.Add("Ruben", "0477 ..");



            //uitlezen uit array:
            string eersteItem = array[0];


            //uitlezen uit dictionary
            string phoneNumber = dictionary["Ruben"];


            //verwijderen uit dictionary
            dictionary.Remove("Wim");


            List<string> names = new List<string>();
            names.Add("Wim");
            names.Add("Ruben");

            names.Remove("Wim");
            

        }
    }
}