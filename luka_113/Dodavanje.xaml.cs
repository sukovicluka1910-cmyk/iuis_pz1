
using Microsoft.Win32;
using Notification.Wpf;
using luka_113.MODELI;
using System;
using System.Collections.Generic;
using System.IO;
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
using System.Windows.Markup.Localizer;

namespace luka_113
{
    /// <summary>
    /// Interaction logic for Dodavanje.xaml
    /// </summary>
    public partial class Dodavanje : Window
    {

        private readonly NotificationManager notificationManager = new NotificationManager();
        private string slika = "";  //cuva putanju slike filozofa
        public Dodavanje()
        {
            #region Podešavanje početnih vrijednosti
            InitializeComponent();
            textBoxNaziv.Text = "Unesite ime filozofa";
            textBoxNaziv.Foreground = Brushes.Gray;

            textBoxBroj.Text = "Unesite vijek filozofa";
            textBoxBroj.Foreground = Brushes.Gray;



            ComboBoxFamily.ItemsSource = Fonts.SystemFontFamilies.OrderBy(f => f.Source); //u combox za font dodam sve fontove sa racunara al soritrano
            ComboBoxSize.ItemsSource = new List<double> { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 30 };
            ComboBoxFamily.SelectedIndex = 2;
            ComboBoxColor.ItemsSource = typeof(Colors).GetProperties();
            ComboBoxColor.SelectedIndex = 7;
            trenutniDatum.Text = DateTime.Now.ToString("dd.MM.yyyy. HH:mm:ss");
            trenutniDatum.IsEnabled = false;
            #endregion
        }


        #region Dugme za izlaz
        private void btnIzađi_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        #endregion

        #region Dugme za dodavanje filozofa
        private void btnDodaj_Click(object sender, RoutedEventArgs e)
        {
            if (validate())
            {
                
                    string naziv = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, textBoxNaziv.Text + ".rtf");    //pravi putanju do rtf fajla koji sadrzi opis filozofa

                    var toast = new ToastNotification("Uspjesnost", "Uspjesno ste dodali filozofa", NotificationType.Success);
                    notificationManager.Show(toast.Title, toast.Message, toast.Type, "DodavanjeNotificationArea");

                    TextRange textRange;   //pomocna promenjiva u kojoj se cuva tekst iz richTextBoxa,rich nema property text
                    FileStream fileStream;  //pomocna promenjiva za fajl
                    textRange = new TextRange(richTextBoxFilozofi.Document.ContentStart, richTextBoxFilozofi.Document.ContentEnd);  //uzima citav tekst iz richTextBoxa
                    fileStream = new FileStream(naziv, FileMode.Create);   //kreira se novi fajl sa putanjom
                    textRange.Save(fileStream, DataFormats.Rtf); //sacuva tekst iz richa kao .rtf fajl
                    fileStream.Close();

                    string relativnaNaziv = System.IO.Path.GetRelativePath(AppDomain.CurrentDomain.BaseDirectory, naziv);  //ugradjenom funkcijom iz apsolutne dobijam relativnu putanju do .rtf fajla
                    Filozof filozof = new Filozof(Int32.Parse(textBoxBroj.Text), textBoxNaziv.Text, DateTime.Now, slika, relativnaNaziv);
                    MainWindow.Filozofi.Add(filozof);

                    this.Close();
            }
            else
            {
                var toast = new ToastNotification("Greska", "Morate popuniti sva polja.", NotificationType.Error);
                notificationManager.Show(toast.Title, toast.Message, toast.Type, "DodavanjeNotificationArea");
            }
        }
        #endregion

        #region Validacija unosa
        private bool validate()
        {
            bool result = true;

            #region Naziv
            if (textBoxNaziv.Text.Trim().Equals("") || textBoxNaziv.Text.Trim().Equals("Unesite ime filozofa"))
            {
                result = false;
                textBoxNaziv.Foreground = Brushes.Red;
                textBoxNaziv.BorderBrush = Brushes.Red;
                textBoxNaziv.BorderThickness = new Thickness(1);
                textBoxGreskaNaziv.Text = "Obavezno popuniti!";
                textBoxGreskaNaziv.Foreground = Brushes.Red;
              
            }
            else
            {
                textBoxNaziv.Foreground = Brushes.Black;
                textBoxNaziv.BorderBrush = Brushes.Green;
                textBoxNaziv.BorderThickness = new Thickness(1);
                textBoxGreskaNaziv.Text = "";
                textBoxGreskaNaziv.Foreground = Brushes.Gray;

            }
            #endregion


            #region vijek filozofa
            if (textBoxBroj.Text.Trim().Equals("") || textBoxBroj.Text.Trim().Equals("Unesite vijek filozofa"))
            {
                result = false;
                textBoxBroj.Foreground = Brushes.Red;
                textBoxBroj.BorderBrush = Brushes.Red;
                textBoxBroj.BorderThickness = new Thickness(1);
                textBoxGreskaBroj.Text = "Obavezno popuniti!";
                textBoxGreskaBroj.Foreground = Brushes.Red;
               
            }
            else
            {

                bool broj = int.TryParse(textBoxBroj.Text, out _); //out je obavezan govori da li je konverzija uspjela
                if (broj)
                {
                    if (Int32.Parse(textBoxBroj.Text) > 0 && Int32.Parse(textBoxBroj.Text) <= 21)
                    {
                        textBoxBroj.Foreground = Brushes.Black;
                        textBoxBroj.BorderBrush = Brushes.Green;
                        textBoxBroj.BorderThickness = new Thickness(1);
                        textBoxGreskaBroj.Text = "";
                        textBoxGreskaBroj.Foreground = Brushes.Gray;
                    }
                    else if (Int32.Parse(textBoxBroj.Text) <= 0)
                    {
                        result = false;
                        textBoxBroj.Foreground = Brushes.Red;
                        textBoxBroj.BorderBrush = Brushes.Red;
                        textBoxBroj.BorderThickness = new Thickness(1);
                        textBoxGreskaBroj.Text = "Unesite pozitivnu vrijednost za vijek";
                        textBoxGreskaBroj.Foreground = Brushes.Red;
                    }
                    else
                    {
                        result = false;
                        textBoxBroj.Foreground = Brushes.Red;
                        textBoxBroj.BorderBrush = Brushes.Red;
                        textBoxBroj.BorderThickness = new Thickness(1);
                        textBoxGreskaBroj.Text = "Unesite vrijednost za vijek do 21!";
                        textBoxGreskaBroj.Foreground = Brushes.Red;
                    }
                }
                else
                {
                    result = false;
                    textBoxBroj.Foreground = Brushes.Red;
                    textBoxBroj.BorderBrush = Brushes.Red;
                    textBoxBroj.BorderThickness = new Thickness(1);
                    textBoxGreskaBroj.Text = "Niste unijeli vijek!";
                    textBoxGreskaBroj.Foreground = Brushes.Red;

                }
            }
            #endregion

            #region Slika
            if (string.IsNullOrEmpty(slika))
            {
                result = false;
                textBoxSlika.BorderBrush = Brushes.Red;
                textBoxSlika.BorderThickness = new Thickness(2);
                textBoxGreskaSlika.Text = "Slika obavezna!";
                textBoxGreskaSlika.Foreground = Brushes.Red;
            }
            else
            {
                textBoxSlika.BorderBrush = Brushes.Green;
                textBoxSlika.BorderThickness = new Thickness(2);
                textBoxGreskaSlika.Text = "";
            }
            #endregion

            #region RichTextBox
            if (richTextBoxText.Text.Trim().Equals("Unesite opis filozofa") || richTextBoxText.Text.Trim().Equals(""))
            {
                result = false;
                richTextBoxText.Text = "Obavezno polje!";
                richTextBoxText.Foreground = Brushes.Red;
                richTextBoxFilozofi.BorderBrush = Brushes.Red;
                richTextBoxFilozofi.BorderThickness = new Thickness(1);
                textBoxGreskaOpis.Text = "Obavezno popuniti!";
                
            }
            else
            {
                richTextBoxText.Foreground = Brushes.Black;
                richTextBoxFilozofi.BorderBrush = Brushes.Gray;
                textBoxGreskaOpis.Text = "";
            }
            #endregion


            return result;
        }
        #endregion

        #region TextBox Naziv

        private void textBoxNaziv_GotFocus(object sender, RoutedEventArgs e)
        {
            if (textBoxNaziv.Text.Trim().Equals("Unesite ime filozofa"))
            {
                textBoxNaziv.Text = "";
                textBoxNaziv.Foreground = Brushes.Black;
            }

        }

        private void textBoxNaziv_LostFocus(object sender, RoutedEventArgs e)
        {
            if (textBoxNaziv.Text.Trim().Equals(string.Empty))
            {
                textBoxNaziv.Text = "Unesite ime filozofa";
                textBoxNaziv.Foreground = Brushes.Gray;
            }

        }
        #endregion


        #region TextBox vijek filozofa

        private void textBoxBroj_GotFocus(object sender, RoutedEventArgs e)
        {
            if (textBoxBroj.Text.Trim().Equals("Unesite vijek filozofa"))
            {
                textBoxBroj.Text = "";
                textBoxBroj.Foreground = Brushes.Black;
            }

        }

        private void textBoxBroj_LostFocus(object sender, RoutedEventArgs e)
        {
            if (textBoxBroj.Text.Trim().Equals(string.Empty))
            {
                textBoxBroj.Text = "Unesite vijek filozofa";
                textBoxBroj.Foreground = Brushes.Gray;
            }

        }

        #endregion

        #region RichTextBox opis filozofa

        private void richTextBoxFilozofi_GotFocus(object sender, RoutedEventArgs e)
        {
            if (richTextBoxText.Text.Trim().Equals("Unesite opis filozofa") || richTextBoxText.Text.Trim().Equals("Obavezno polje!"))
            {
                richTextBoxText.Text = "";
                richTextBoxText.Foreground = Brushes.Black;
            }
        }

        private void richTextBoxFilozofi_LostFocus(object sender, RoutedEventArgs e)
        {
            if (richTextBoxText.Text.Trim().Equals(String.Empty))
            {
                richTextBoxText.Text = "Unesite opis filozofa";
                richTextBoxText.Foreground = Brushes.Gray;
            }
        }
        #endregion

        

        #region Dugme za dodavanje slike
        private void btnBrowse_Click(object sender, RoutedEventArgs e)
        {
            //brisem prethodne greske iz validacije
            textBoxSlika.Visibility = Visibility.Hidden;
            textBoxSlika.Text = "";

            OpenFileDialog openFileDialog = new OpenFileDialog();  //otvara sistemski prozor za izbor fajla
            if (openFileDialog.ShowDialog() == true)
            {
                slika = System.IO.Path.GetRelativePath(AppDomain.CurrentDomain.BaseDirectory, openFileDialog.FileName); //Relativna putanja slike
                Uri fileUri = new Uri(openFileDialog.FileName);  //daje adresu izabrane slike
                imgSlika.Source = new BitmapImage(fileUri); //postavlja sliku tako sto je ucita sa adrese 
            }
        }
        #endregion

        #region Promjena u RichTextBoxu
        //azurira se tool bar na osnovu selektovanog teksta 
        private void richTextBoxFilozofi_SelectionChanged(object sender, RoutedEventArgs e)
        {
            object temp = richTextBoxFilozofi.Selection.GetPropertyValue(Inline.FontStyleProperty);
            tglButtonItalic.IsChecked = (temp != DependencyProperty.UnsetValue) && (temp.Equals(FontStyles.Italic));

            temp = richTextBoxFilozofi.Selection.GetPropertyValue(Inline.FontWeightProperty);
            tglButtonBold.IsChecked = (temp != DependencyProperty.UnsetValue) && (temp.Equals(FontWeights.Bold));

            temp = richTextBoxFilozofi.Selection.GetPropertyValue(Inline.TextDecorationsProperty);
            tglButtonUnderline.IsChecked = (temp != DependencyProperty.UnsetValue) && (temp.Equals(TextDecorations.Underline));

            temp = richTextBoxFilozofi.Selection.GetPropertyValue(Inline.FontFamilyProperty);
            ComboBoxFamily.SelectedItem = temp;

            temp = richTextBoxFilozofi.Selection.GetPropertyValue(Inline.FontSizeProperty);
            ComboBoxSize.Text = temp.ToString();

            temp = richTextBoxFilozofi.Selection.GetPropertyValue(Inline.ForegroundProperty);
            if (temp != DependencyProperty.UnsetValue && temp is SolidColorBrush brush)
            {
                rectBoja.Fill = brush;
            }

        }
        #endregion

        #region Promjena tipa slova
        private void ComboBoxFamily_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ComboBoxFamily.SelectedItem != null)
            {
                if (!richTextBoxFilozofi.Selection.IsEmpty)
                {
                    // Primeni na selektovani tekst
                    richTextBoxFilozofi.Selection.ApplyPropertyValue(Inline.FontFamilyProperty, ComboBoxFamily.SelectedItem);
                }
                // Uvijek postavi i za buduće kucanje
                richTextBoxFilozofi.FontFamily = (FontFamily)ComboBoxFamily.SelectedItem;
            }
        }

        #endregion

        #region Promjena veličine slova
        private void ComboBoxSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ComboBoxSize.SelectedValue != null)
            {
                if (!richTextBoxFilozofi.Selection.IsEmpty)
                {
                    // Primeni na selektovani tekst
                    richTextBoxFilozofi.Selection.ApplyPropertyValue(Inline.FontSizeProperty, ComboBoxSize.SelectedValue);
                }
                // Uvijek postavi i za buduće kucanje
                richTextBoxFilozofi.FontSize = (double)ComboBoxSize.SelectedValue;
            }
        }
        #endregion

        #region Promjena boje slova
        private void ComboBoxColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ComboBoxColor.SelectedItem is System.Reflection.PropertyInfo selectedProperty)
            {

                try
                {
                    var color = (Color)selectedProperty.GetValue(null); //izvuci boju, null je jer su boje staticke ne pripadaju objektu nego klasi
                    var brush = new SolidColorBrush(color); //napravi brush
                    rectBoja.Fill = brush; //oboji pravougaonik
                    var selection = richTextBoxFilozofi.Selection; //uzima selektivani tekst 

                    if (!selection.IsEmpty)
                    {
                        // Promeni boju selektovanog teksta
                        selection.ApplyPropertyValue(TextElement.ForegroundProperty, brush);
                    }
                    else
                    {
                        // Promeni boju za buduće kucanje
                        var caret = richTextBoxFilozofi.CaretPosition;  //uzmi trenutu poziciju kursora
                        var run = caret.Parent as Run; //element u kome se trenutno nalazi kursor pretvori u run

                        if (run != null)
                        {
                            run.Foreground = brush; 
                        }
                        else
                        {
                            // Ako ne postoji aktivni Run, napravi novi
                            var newRun = new Run() { Foreground = brush };
                            caret.InsertTextInRun(""); //pravi run iako nema teksta
                            caret.Paragraph?.Inlines.Add(newRun); //dodam ran u paragraf
                            richTextBoxFilozofi.CaretPosition = newRun.ContentStart; //trenutna pozicija kursora postaje trenutna pozocija novog run-a
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Greška pri izboru boje: " + ex.Message);
                }
            }
        }
        #endregion



        #region Funkcija za prebrojavanje broja rijeci
        private void BrojRijeci()
        {
            int brojRijeci = 0;
            int index = 0; //indeksiranje krece od 0
            string richText = new TextRange(richTextBoxFilozofi.Document.ContentStart, richTextBoxFilozofi.Document.ContentEnd).Text;

            while (index < richText.Length && char.IsWhiteSpace(richText[index])) //preskoci razmake na pocetku teksta
            {
                index++;
            }

            while (index < richText.Length)
            {
                while (index < richText.Length && !char.IsWhiteSpace(richText[index])) //ide kroz skova dok ne naidje na razmak
                {
                    index++;
                }

                brojRijeci++;

                while (index < richText.Length && char.IsWhiteSpace(richText[index])) // preskoci razmake izmedju rijeci
                {
                    index++;
                }
            }
            TextBlockBrojReci.Text = brojRijeci.ToString();
        }
        #endregion

        #region Prikaz broja izbrojanih rijeci
        private void richTextBoxFilozofi_TextChanged(object sender, TextChangedEventArgs e)
        {
            BrojRijeci();

        }
        #endregion

        #region Pomjeranje prozora
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
        #endregion

        
    }
}

