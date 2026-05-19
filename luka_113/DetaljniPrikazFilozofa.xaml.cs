using luka_113.MODELI;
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
using System.Windows.Shapes;

namespace luka_113
{
    /// <summary>
    /// Interaction logic for DetaljniPrikazFilozofa.xaml
    /// </summary>
    public partial class DetaljniPrikazFilozofa : Window
    {

        private string fajl_pomocni = ""; //cuva putanju do rtf fajla
        private string slika_pomocna = ""; // cuva relativnu putanju do slike
        public DetaljniPrikazFilozofa(int index)
        {
            Filozof filozof = MainWindow.Filozofi[index]; //uzima filozofa iz glavne liste po indexu
            InitializeComponent();

            textBoxNaziv.Text = filozof.imeFilozofa;
            textBoxBroj.Text =Convert.ToString(filozof.vijek) + ".";
            textBoxDatum.Text = filozof.datumDodavanja.ToString("dd.MM.yyyy HH:mm");
            textBoxFajl.Text = filozof.Fajl.ToString();
            slika_pomocna = filozof.Slika;

            string apsolutnaSlika = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filozof.Slika);  //pravi apsolutnu putanju za sliku 
            Uri uri = new Uri(apsolutnaSlika); //pretvara string u Uri objekat to je putanja do resursa
            imgSlika.Source = new BitmapImage(uri); //postavlja sliku, BitmapImage prima samo uri
             
            TextRange textRange; //pomocna prom za rad sa rich da upise tekst u njega
            System.IO.FileStream fileStream; //fajl 
             
            fajl_pomocni = filozof.Fajl; //pamti putanju fajla

            if (System.IO.File.Exists(filozof.Fajl)) //provjerava da li fajl postoji
            {
                textRange = new TextRange(richTextBoxFilozofi.Document.ContentStart, richTextBoxFilozofi.Document.ContentEnd);//napravi prostor gdje cu upisivati tekst
                using (fileStream = new System.IO.FileStream(filozof.Fajl, System.IO.FileMode.OpenOrCreate)) //otvara fajl
                {
                    textRange.Load(fileStream, System.Windows.DataFormats.Rtf); //ucitava tekst iz fajla
                }
            }
        }

        #region Dugme zatvori
        private void btnZatvori_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


        #endregion
        #region Pomjeraj prozora
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
        #endregion


    }
}
