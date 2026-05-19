
using luka_113.MODELI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security.Claims;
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

namespace luka_113
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>

    public partial class MainWindow : Window
    {


        public static bool chexkBoxOznacen = false; //pomocna prom koja govori da li je check box oznacen

        public static BindingList<Filozof> brisanje = new BindingList<Filozof>(); //lista filozofa za brisanje

        public static readonly DataIO serializer = new DataIO();
        public static BindingList<Filozof> Filozofi { get; set; } //lista filozofa ono sto se vidi u tabeli

        public ObservableCollection<User> korisniciUcitani = new ObservableCollection<User>();
        
        //promenjive koje cuvaju podatke o prijavi
        string korisnik1;
        string korisnik2;
        string lozinka1;
        string lozinka2;

        public MainWindow()
        {

            InitializeComponent();
            #region Inicijalizacija

            Filozofi = serializer.DeSerializeObject<BindingList<Filozof>>("filozofi.xml");
            if (Filozofi == null)
            {
                Filozofi = new BindingList<Filozof>(); //ako fajl ne postoji pravi praznu listu
            }

            DataContext = this; //povezuje data grid sa ovom klasom
            #endregion


        }

        #region Dugme dodaj

        private void btnDodaj_Click(object sender, RoutedEventArgs e)    
        {
            Dodavanje dodaj = new Dodavanje();
            dodaj.ShowDialog();
        }
        #endregion

        #region Dugme za zatvaranje
        private void btnZatvori_Click(object sender, RoutedEventArgs e) 
        {
            this.Close();
        }

        #endregion


        #region Dugme obrisi
        private void btnObrisi_Click(object sender, RoutedEventArgs e)  
        {
            
                    foreach (var filozof in brisanje.ToList()) //toList pravi kopiju liste za brisanje da bi mogao da mijenjam originalnu tokom iteracije
                    {
                        string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filozof.Fajl); //pravi apsolutnu putanju
                        Filozofi.Remove(filozof);
                        try
                        {
                            File.Delete(filePath);
                        }
                        catch (IOException exp)
                        {
                            Console.WriteLine(exp.Message);
                        }
                    }
                    brisanje.Clear();
        }
            
        #endregion

        #region Dugme uncheked

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            var cb = sender as CheckBox;
            var filozof = cb?.DataContext as Filozof;
            if (filozof != null)
            {
                brisanje.Remove(filozof);
            }
        }
        #endregion

        #region Promjena selekcije u DataGrid
        private void dataGridFilozofi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (chexkBoxOznacen == true)
            {
                brisanje.Add((Filozof)dataGridFilozofi.SelectedItem);
            }
        }
        #endregion



        #region Hyperlink
        private void Hyperlink_Click(object sender, RoutedEventArgs e)
        {
            DataIO dataIOUictani = new DataIO();
            korisniciUcitani = dataIOUictani.DeSerializeObject<ObservableCollection<User>>("korisnici.xml");

            foreach (var korisnik in korisniciUcitani)
            {
                if (korisnik.ime == "admin")
                {
                    korisnik1 = korisnik.ime;
                    lozinka1 = korisnik.lozinka;
                }
                else if (korisnik.ime == "posjetilac")
                {
                    korisnik2 = korisnik.ime;
                    lozinka2 = korisnik.lozinka;
                }
            }


            if (Logovanje.ime.Equals(korisnik1) && Logovanje.sifra.Equals(lozinka1))
            {
                Izmjena izmijeni = new Izmjena(dataGridFilozofi.SelectedIndex);
                izmijeni.ShowDialog();
            }
            else if (Logovanje.ime.Equals(korisnik2) && Logovanje.sifra.Equals(lozinka2))
            {
                DetaljniPrikazFilozofa procitaj = new DetaljniPrikazFilozofa(dataGridFilozofi.SelectedIndex);
                procitaj.ShowDialog();

            }
            else
            {
                MessageBox.Show("Pogresan unos admina ili posjetioca.", "Greska!", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        #endregion

        #region Za brisanje
        private void CheckBox_MouseEnter(object sender, MouseEventArgs e)
        {
            chexkBoxOznacen = true;

        }
        #endregion

        #region Oznaci sve
        private void chkOznaciSve_Checked(object sender, RoutedEventArgs e)
        {
            brisanje.Clear();
            foreach (var filozof in Filozofi)
            {
                brisanje.Add(filozof);
            }
        }

        private void chkOznaciSve_Unchecked(object sender, RoutedEventArgs e)
        {
            brisanje.Clear();
        }
        #endregion

        #region Cuvanje u fajl

        private void Window_Closing(object sender, CancelEventArgs e)   
        {
            serializer.SerializeObject<BindingList<Filozof>>(Filozofi, "filozofi.xml");

        }

        #endregion

        #region Pomjeraj prozora
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
        #endregion
    }
    public class RelativeToAbsolutePathConverter : System.Windows.Data.IValueConverter //metoda za konvertovanje relativnih putanja u apslutne(u .xml se cuvaju relativne putanje a za njihov prikaz koriste se apslutne)
    {
        public object Convert(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is string relativePath && !string.IsNullOrEmpty(relativePath))
                return System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            return value;
        }

        public object ConvertBack(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
