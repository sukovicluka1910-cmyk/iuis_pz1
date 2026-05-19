using Microsoft.Win32;
using Notification.Wpf;
using luka_113.MODELI;
using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace luka_113
{
    public partial class Izmjena : Window
    {
        #region Pomocna polja
        private int index = 0;
        private string pomoc = ""; //nova izmijenjena slika
        private string fajl_pomocni = ""; //cuva putanju do rtf fajla
        private string slika_pomocna = ""; //slika prije izmjene
        private DateTime originalniDatum; // čuvamo originalni datum dodavanja
        private readonly NotificationManager notificationManager = new NotificationManager();
        #endregion

        public Izmjena(int idx)
        {
            InitializeComponent();

            #region Podešavanje početnih vrijednosti

            Filozof filozof = MainWindow.Filozofi[idx];
            index = idx;
            originalniDatum = filozof.datumDodavanja; // za pamcenje originalnog datuma dodavanja

            ComboBoxFamily.ItemsSource = Fonts.SystemFontFamilies.OrderBy(f => f.Source);
            ComboBoxSize.ItemsSource = new List<double> { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 30 };
            ComboBoxColor.ItemsSource = typeof(Colors).GetProperties();
            ComboBoxColor.SelectedIndex = 7;
            ComboBoxFamily.SelectedIndex = 2;
            textBoxSlika.Text = "";
            textBoxSlika.Visibility = Visibility.Hidden;

            slika_pomocna = filozof.Slika;
            string apsolutnaSlika = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filozof.Slika);
            Uri uri = new Uri(apsolutnaSlika);
            imgSlika.Source = new BitmapImage(uri);

            fajl_pomocni = filozof.Fajl;

            textBoxNaziv.Text = filozof.imeFilozofa;
            textBoxBroj.Text = Convert.ToString(filozof.vijek);

            trenutniDatum.Text = originalniDatum.ToString("dd.MM.yyyy HH:mm:ss");
            trenutniDatum.IsEnabled = false;

            TextRange textRange;
            System.IO.FileStream fileStream;

            string apsolutniPutFajl = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fajl_pomocni);
            if (System.IO.File.Exists(apsolutniPutFajl))
            {
                textRange = new TextRange(richTextBoxFilozofi.Document.ContentStart, richTextBoxFilozofi.Document.ContentEnd);
                using (fileStream = new System.IO.FileStream(apsolutniPutFajl, System.IO.FileMode.OpenOrCreate))
                {
                    textRange.Load(fileStream, System.Windows.DataFormats.Rtf);
                }
            }

            #endregion
        }

        #region Dugme za izlaz
        private void btnIzađi_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        #endregion

        #region Promjena u RichTextBoxu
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
                    richTextBoxFilozofi.Selection.ApplyPropertyValue(Inline.FontFamilyProperty, ComboBoxFamily.SelectedItem);
                }
                richTextBoxFilozofi.FontFamily = (FontFamily)ComboBoxFamily.SelectedItem;
            }
        }
        #endregion

        #region Promjena velicine slova
        private void ComboBoxSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ComboBoxSize.SelectedValue != null)
            {
                if (!richTextBoxFilozofi.Selection.IsEmpty)
                {
                    richTextBoxFilozofi.Selection.ApplyPropertyValue(Inline.FontSizeProperty, ComboBoxSize.SelectedValue);
                }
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
                    var color = (Color)selectedProperty.GetValue(null);
                    var brush = new SolidColorBrush(color);
                    rectBoja.Fill = brush; // ažuriramo pravougaonik boje

                    var selection = richTextBoxFilozofi.Selection;

                    if (!selection.IsEmpty)
                    {
                        selection.ApplyPropertyValue(TextElement.ForegroundProperty, brush);
                    }
                    else
                    {
                        var caret = richTextBoxFilozofi.CaretPosition;
                        var run = caret.Parent as Run;

                        if (run != null)
                        {
                            run.Foreground = brush;
                        }
                        else
                        {
                            var newRun = new Run() { Foreground = brush };
                            caret.InsertTextInRun("");
                            caret.Paragraph?.Inlines.Add(newRun);
                            richTextBoxFilozofi.CaretPosition = newRun.ContentStart;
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

        #region Funkcija za prebrojavanje rijeci
        private void BrojRijeci()
        {
            int brojRijeci = 0;
            int i = 0; 
            string richText = new TextRange(richTextBoxFilozofi.Document.ContentStart, richTextBoxFilozofi.Document.ContentEnd).Text;

            while (i < richText.Length && char.IsWhiteSpace(richText[i]))
            {
                i++;
            }

            while (i < richText.Length)
            {
                while (i < richText.Length && !char.IsWhiteSpace(richText[i]))
                {
                    i++;
                }

                brojRijeci++;

                while (i < richText.Length && char.IsWhiteSpace(richText[i]))
                {
                    i++;
                }
            }
            TextBlockBrojReci.Text = brojRijeci.ToString();
        }
        #endregion

        #region Kod promjene teksta, poziva se funkcija za prebrojavanje
        private void richTextBoxFilozofi_TextChanged(object sender, TextChangedEventArgs e)
        {
            BrojRijeci();
        }
        #endregion

        #region Dugme za izmjenu slike
        private void btnBrowse_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            textBoxSlika.Text = "";
            if (openFileDialog.ShowDialog() == true)
            {
                pomoc = System.IO.Path.GetRelativePath(AppDomain.CurrentDomain.BaseDirectory, openFileDialog.FileName);
                Uri uri = new Uri(openFileDialog.FileName);
                imgSlika.Source = new BitmapImage(uri);
                textBoxSlika.Text = "";
            }
        }
        #endregion

        #region Dugme za izmjenu filozofa
        private void btnIzmijeni_Click(object sender, RoutedEventArgs e)
        {
            if (validate())
            {
                string apsolutniPutFajl = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fajl_pomocni);
                File.Delete(apsolutniPutFajl); //brise stari .rtf fajl do filozofa da bi se osigurao da ne ostane nesto od starog fajla

                if (pomoc == "") // ako slika nije promijenjena, ostaje ista
                {
                    pomoc = slika_pomocna;
                }

                MainWindow.Filozofi[index] = new Filozof(Int32.Parse(textBoxBroj.Text), textBoxNaziv.Text, originalniDatum, pomoc, fajl_pomocni); //mijenja filozofa

                TextRange textRange; //za sadrzaj richboxa
                FileStream fileStream; //za rad sa fajlovima
                textRange = new TextRange(richTextBoxFilozofi.Document.ContentStart, richTextBoxFilozofi.Document.ContentEnd);
                fileStream = new FileStream(apsolutniPutFajl, FileMode.Create); 
                textRange.Save(fileStream, DataFormats.Rtf); //pravi novi rtf fajl
                fileStream.Close();

                var toast = new ToastNotification("Uspjesnost", "Uspjesno ste izmjenili filozofa", NotificationType.Success);
                notificationManager.Show(toast.Title, toast.Message, toast.Type, "IzmjenaNotificationArea");
                this.Close();
            }
            else
            {
                var toast = new ToastNotification("Greska", "Niste uspjesno izmjenili filozofa", NotificationType.Error);
                notificationManager.Show(toast.Title, toast.Message, toast.Type, "IzmjenaNotificationArea");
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

            #region Vijek filozofa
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
                bool broj = int.TryParse(textBoxBroj.Text, out _);
                if (broj)
                {
                    if (Int32.Parse(textBoxBroj.Text) > 0 && Int32.Parse(textBoxBroj.Text) <= 21)
                    {
                        textBoxBroj.Foreground = Brushes.Black;
                        textBoxBroj.BorderBrush = Brushes.Green;
                        textBoxBroj.BorderThickness = new Thickness(1);
                        textBoxGreskaBroj.BorderThickness = new Thickness(0);
                        textBoxGreskaBroj.Text = "";
                    }
                    else if (Int32.Parse(textBoxBroj.Text) <= 0)
                    {
                        result = false;
                        textBoxBroj.Foreground = Brushes.Red;
                        textBoxBroj.BorderBrush = Brushes.Red;
                        textBoxBroj.BorderThickness = new Thickness(1);
                        textBoxGreskaBroj.Text = "Unesite pozitivnu vrijednost!";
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
                    textBoxGreskaBroj.Text = "Unesite vijek!";
                    textBoxGreskaBroj.BorderThickness = new Thickness(1);
                    textBoxGreskaBroj.Foreground = Brushes.Red;
                }
            }
            #endregion

            #region RichTextBox opis
            string opisTekst = new TextRange(richTextBoxFilozofi.Document.ContentStart,
                                  richTextBoxFilozofi.Document.ContentEnd).Text.Trim();
            if (string.IsNullOrEmpty(opisTekst))
            {
                result = false;
                richTextBoxFilozofi.BorderBrush = Brushes.Red;
                richTextBoxFilozofi.BorderThickness = new Thickness(1);
                textBoxGreskaOpis.Text = "Obavezno popuniti!";
                textBoxGreskaOpis.Foreground = Brushes.Red;
            }
            else
            {
                richTextBoxFilozofi.BorderBrush = Brushes.Green;
                richTextBoxFilozofi.BorderThickness = new Thickness(1);
                textBoxGreskaOpis.Text = "";
            }
            #endregion

            return result;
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
