using luka_113;
using luka_113.MODELI;
using Notification.Wpf;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace luka_113
{
    /// <summary>
    /// Interaction logic for Logovanje.xaml
    /// </summary>
    public partial class Logovanje : Window
    {
        #region Pomocna polja
        public static string ime; //cuva ime trenutno prijavljenog korisnika  
        public static string sifra;
        public string korisnik1; //za admina
        public string korisnik2; // za posjetioca
        public string lozinka1; 
        public string lozinka2;
        #endregion
        private readonly NotificationManager notificationManager = new NotificationManager();  //objekat za tost not
        public ObservableCollection<User> korisnici = new ObservableCollection<User>();  //korisnici iz radne memorije
        public ObservableCollection<User> korisniciUcitani = new ObservableCollection<User>();   //ucitani iz fajla


        public Logovanje()
        {
            #region Početne vrijednosti
            InitializeComponent();
            textBoxIme.Text = "Unesite ime";
            textBoxIme.Foreground = Brushes.Gray;

            korisnici.Add(new User("admin", UserRole.Admin, "admin1234"));
            korisnici.Add(new User("posjetilac", UserRole.Visitor, "posjetilac1234"));

            var DataIO = new DataIO(); //objekat klase za rad sa fajlovima
            DataIO.SerializeObject(korisnici, "korisnici.xml"); //upisuje korisnike u fajl

            DataIO dataIOUictani = new DataIO();
            korisniciUcitani = dataIOUictani.DeSerializeObject<ObservableCollection<User>>("korisnici.xml"); //uzima korisnike iz fajla korisnici.xml
            #endregion
        }


        #region Dugme za prijavu
        private void btnPrijava_Click(object sender, RoutedEventArgs e)
        {


            if (Validate())
            {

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

                if (textBoxIme.Text.Trim().Equals(korisnik1) && passwordBoxSifra.Password.Equals(lozinka1))
                {
                    var toast = new ToastNotification("Uspjesno", "Uspjesno ste se ulogovali kao admin.", NotificationType.Success);
                    notificationManager.Show(toast.Title, toast.Message, toast.Type, "WindowNotificationArea");
                    ime = korisnik1;
                    sifra = lozinka1;

                    MessageBox.Show("Sada ce vam se prikazati svi filozofi.", "Obavjestenje", MessageBoxButton.OK, MessageBoxImage.Information);
                    MainWindow window = new MainWindow();
                    window.ShowDialog();

                }
                else if (textBoxIme.Text.Trim().Equals(korisnik2) && passwordBoxSifra.Password.Equals(lozinka2))
                {

                    var toast = new ToastNotification("Uspjesno", "Uspjesno ste se ulogovali kao posjetilac.", NotificationType.Success);
                    notificationManager.Show(toast.Title, toast.Message, toast.Type, "WindowNotificationArea");
                    MessageBox.Show("Dobrodošli na sajt antickih filozofa kao posjetilac .", "Obavještenje!", MessageBoxButton.OK, MessageBoxImage.Information);
                    ime = korisnik2;
                    sifra = lozinka2;
                    MainWindow window = new MainWindow();
                    window.dataGridFilozofi.CanUserAddRows = false;
                    window.dataGridFilozofi.CanUserDeleteRows = false;
                    window.dataGridFilozofi.CanUserReorderColumns = false;
                    window.dataGridFilozofi.CanUserResizeColumns = false;
                    window.dataGridFilozofi.CanUserResizeRows = false;
                    window.dataGridFilozofi.CanUserSortColumns = false;
                    window.btnObrisi.IsEnabled = false;
                    window.btnDodaj.IsEnabled = false;
                    window.btnObrisi.Visibility = Visibility.Hidden;
                    window.btnDodaj.Visibility = Visibility.Hidden;
                    window.chkOznaciSve.Visibility = Visibility.Hidden;
                    window.ShowDialog();

                }
                else if (textBoxIme.Text.Trim().Equals(korisnik1) && !passwordBoxSifra.Password.Equals(lozinka1))
                {
                    var toast = new ToastNotification("Greska", "Niste se uspjesno ulogovali.", NotificationType.Error);
                    notificationManager.Show(toast.Title, toast.Message, toast.Type, "WindowNotificationArea");
                    passwordBoxSifra.Password = "";
                    labelSifraGreska.Content = "Pogresna sifra za admina";
                    passwordBoxSifra.BorderBrush = Brushes.Red;
                }
                else if (!textBoxIme.Text.Trim().Equals(korisnik1) && passwordBoxSifra.Password.Equals(lozinka1))
                {
                    var toast = new ToastNotification("Greska", "Niste se uspjesno ulogovali.", NotificationType.Error);
                    notificationManager.Show(toast.Title, toast.Message, toast.Type, "WindowNotificationArea");
                    textBoxIme.Text = "";
                    labelImeGreska.Content = "Pogresno ime za admina";
                    textBoxIme.BorderBrush = Brushes.Red;

                }
                else if (textBoxIme.Text.Trim().Equals(korisnik2) && !passwordBoxSifra.Password.Equals(lozinka2))
                {
                    var toast = new ToastNotification("Greska", "Niste se uspjesno ulogovali.", NotificationType.Error);
                    notificationManager.Show(toast.Title, toast.Message, toast.Type, "WindowNotificationArea");
                    passwordBoxSifra.Password = "";
                    labelSifraGreska.Content = "Pogresna sifra za posjetioca";
                    passwordBoxSifra.BorderBrush = Brushes.Red;
                }
                else if (!textBoxIme.Text.Trim().Equals(korisnik2) && passwordBoxSifra.Password.Equals(lozinka2))
                {
                    var toast = new ToastNotification("Greska", "Niste se uspjesno ulogovali.", NotificationType.Error);
                    notificationManager.Show(toast.Title, toast.Message, toast.Type, "WindowNotificationArea");
                    textBoxIme.Text = "";
                    labelImeGreska.Content = "Pogresno ime za posjetioca";
                    textBoxIme.BorderBrush = Brushes.Red;

                }
                else
                {
                    var toast = new ToastNotification("Greska", "Niste se uspjesno ulogovali.", NotificationType.Error);
                    notificationManager.Show(toast.Title, toast.Message, toast.Type, "WindowNotificationArea");
                    passwordBoxSifra.Password = "";
                    labelSifraGreska.Content = "Pogresna sifra";
                    passwordBoxSifra.BorderBrush = Brushes.Red;
                    textBoxIme.Text = "";
                    labelImeGreska.Content = "Pogresno ime";
                    textBoxIme.BorderBrush = Brushes.Red;
                }
            }
        }
        #endregion

        #region Validacija unosa
        private bool Validate()
        {
            bool result = true;

            //IME
            if (textBoxIme.Text.Trim().Equals("") || textBoxIme.Text.Trim().Equals("Unesite ime"))
            {
                result = false;
                labelImeGreska.Content = "Unesite korisnicko ime!";
                textBoxIme.BorderBrush = Brushes.Red;
            }
            else
            {
                labelImeGreska.Content = "";
                textBoxIme.BorderBrush = Brushes.Black;
            }
            //SIFRA
            if (passwordBoxSifra.Password.Equals("") || passwordBoxSifra.Password.Equals("Unesite šifru"))
            {
                result = false;
                labelSifraGreska.Content = "Unesite sifru!";
                passwordBoxSifra.BorderBrush = Brushes.Red;
            }
            else
            {
                labelSifraGreska.Content = "";
                passwordBoxSifra.BorderBrush = Brushes.Black;
            }
           
            return result;
        }
        #endregion

        #region TextBoxIme
        private void textBoxIme_GotFocus(object sender, RoutedEventArgs e)
        {
            if (textBoxIme.Text.Trim().Equals("Unesite ime"))
            {
                textBoxIme.Text = "";
                textBoxIme.Foreground = Brushes.Black;
            }
            labelImeGreska.Content = "";
            textBoxIme.Foreground = Brushes.Black;
        }

        private void textBoxIme_LostFocus(object sender, RoutedEventArgs e)
        {
            if (textBoxIme.Text.Trim().Equals(string.Empty))
            {
                textBoxIme.Text = "Unesite ime";
                textBoxIme.Foreground = Brushes.Gray;

            }
        }
        #endregion

        #region PasswordBoxSifra
        private void passwordBoxSifra_GotFocus(object sender, RoutedEventArgs e)
        {
            if (passwordBoxSifra.Password.Trim().Equals(String.Empty))
            {
                passwordBoxSifra.Password = "";
                passwordBoxSifra.Foreground = Brushes.Black;
            }
            labelSifraGreska.Content = "";
            passwordBoxSifra.Foreground = Brushes.Black;

        }

        private void passwordBoxSifra_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!passwordBoxSifra.Password.Trim().Equals(string.Empty))
            {
                labelSifraGreska.Content = "";
                passwordBoxSifra.Foreground = Brushes.Black;
            }
        }
        #endregion
 
        #region Dugme za izlaz
        private void btnIzlaz_Click(object sender, RoutedEventArgs e) //Ako je pritisnuto dugme za izlaza
        {
            this.Close(); //Izadji
            Application.Current.Shutdown(); //Zatvori aplikaciju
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

