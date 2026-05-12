using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Amoba
{
    public partial class MainWindow : Window
    {
        private const string MentesUtvonal = "saves/amoba_save.csv";
        private Jatek jatek = new Jatek();
        private Button[,] gombok;

        public MainWindow()
        {
            InitializeComponent();
            FrissitFeluletet("Nincs jatek.");
        }

        private void UjJatek_Click(object sender, RoutedEventArgs e)
        {
            int meret;
            if (!int.TryParse(MeretTextBox.Text, out meret))
            {
                FrissitFeluletet("A tabla merete csak egesz szam lehet.");
                return;
            }

            if (!jatek.UjJatek(meret))
            {
                FrissitFeluletet("A tabla merete csak " + Jatek.MinMeret + " es " + Jatek.MaxMeret + " kozott lehet.");
                return;
            }

            TablaLetrehoz();
            FrissitFeluletet("Uj jatek indult. Az X jatekos kovetkezik.");
        }

        private void Mentes_Click(object sender, RoutedEventArgs e)
        {
            if (!jatek.VanJatek())
            {
                FrissitFeluletet("Nincs mit menteni.");
                return;
            }

            if (Mentes.Ment(jatek, MentesUtvonal))
            {
                FrissitFeluletet("A jatek mentve: " + MentesUtvonal);
            }
            else
            {
                FrissitFeluletet("Nem sikerult menteni a jatekot.");
            }
        }

        private void Betoltes_Click(object sender, RoutedEventArgs e)
        {
            Jatek betoltott = Mentes.Betolt(MentesUtvonal);

            if (betoltott == null)
            {
                FrissitFeluletet("Nem sikerult betolteni a mentest.");
                return;
            }

            jatek = betoltott;
            MeretTextBox.Text = jatek.meret.ToString();
            TablaLetrehoz();
            FrissitTabla();
            FrissitFeluletet("A jatek betoltve: " + MentesUtvonal);
        }

        private void Statisztika_Click(object sender, RoutedEventArgs e)
        {
            if (!jatek.VanJatek())
            {
                FrissitFeluletet("Meg nincs elinditott vagy betoltott jatek.");
                return;
            }

            string statisztika =
                "Tabla merete: " + jatek.meret + "x" + jatek.meret + "\n" +
                "X lepesek: " + jatek.xLepesek + "\n" +
                "O lepesek: " + jatek.oLepesek + "\n" +
                "Osszes lepes: " + (jatek.xLepesek + jatek.oLepesek) + "\n" +
                "Ures mezok: " + jatek.UresMezok() + "\n" +
                "Jatek allapota: " + jatek.allapot;

            if (jatek.allapot == "folyamatban")
            {
                statisztika += "\nKovetkezo jatekos: " + jatek.kovetkezo;
            }

            MessageBox.Show(statisztika, "Statisztika", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Mezo_Click(object sender, RoutedEventArgs e)
        {
            Button gomb = (Button)sender;

            for (int sor = 0; sor < jatek.meret; sor++)
            {
                for (int oszlop = 0; oszlop < jatek.meret; oszlop++)
                {
                    if (gombok[sor, oszlop] == gomb)
                    {
                        jatek.Lep(jatek.kovetkezo, sor + 1, oszlop + 1);
                        FrissitTabla();
                        FrissitFeluletet(jatek.utolsoUzenet);
                        return;
                    }
                }
            }
        }

        private void TablaLetrehoz()
        {
            TablaGrid.Children.Clear();
            TablaGrid.Rows = jatek.meret;
            TablaGrid.Columns = jatek.meret;

            double cellaMeret = CellaMeret();
            gombok = new Button[jatek.meret, jatek.meret];

            for (int sor = 0; sor < jatek.meret; sor++)
            {
                for (int oszlop = 0; oszlop < jatek.meret; oszlop++)
                {
                    Button gomb = new Button();
                    gomb.Width = cellaMeret;
                    gomb.Height = cellaMeret;
                    gomb.FontSize = CellaBetumeret();
                    gomb.Margin = new Thickness(1);
                    gomb.FontFamily = new FontFamily("Bahnschrift");
                    gomb.FontWeight = FontWeights.Bold;
                    gomb.Background = Brushes.White;
                    gomb.BorderBrush = Brushes.LightGray;
                    gomb.BorderThickness = new Thickness(1);
                    gomb.Cursor = Cursors.Hand;
                    gomb.Click += Mezo_Click;
                    gombok[sor, oszlop] = gomb;
                    TablaGrid.Children.Add(gomb);
                }
            }

            UresTablaText.Visibility = Visibility.Collapsed;
            FrissitTabla();
        }

        private double CellaMeret()
        {
            if (jatek.meret <= 10)
                return 48;
            else if (jatek.meret <= 20)
                return 36;
            else
                return 28;
        }

        private double CellaBetumeret()
        {
            if (jatek.meret <= 10)
                return 24;
            else if (jatek.meret <= 20)
                return 18;
            else
                return 14;
        }

        private void FrissitTabla()
        {
            if (!jatek.VanJatek() || jatek.tabla == null)
            {
                UresTablaText.Visibility = Visibility.Visible;
                return;
            }

            for (int sor = 0; sor < jatek.meret; sor++)
            {
                for (int oszlop = 0; oszlop < jatek.meret; oszlop++)
                {
                    Button gomb = gombok[sor, oszlop];
                    char jel = jatek.tabla[sor, oszlop];
                    gomb.Content = jel == '.' ? "" : jel.ToString();
                    gomb.IsEnabled = jatek.allapot == "folyamatban" && jel == '.';
                    gomb.Background = MezoSzin(jel);
                    gomb.Foreground = jel == 'O' ? Brushes.Red : Brushes.Black;
                }
            }
        }

        private Brush MezoSzin(char jel)
        {
            if (jel == 'X')
                return Brushes.LightGreen;

            if (jel == 'O')
                return Brushes.LightSalmon;

            return Brushes.White;
        }

        private void FrissitFeluletet(string uzenet)
        {
            StatuszText.Text = uzenet;

            if (!jatek.VanJatek())
            {
                OldalInfoText.Text = "Nincs elinditott jatek.";
                return;
            }

            string info = "Allapot: " + jatek.allapot + "\n" +
                          "X lepesek: " + jatek.xLepesek + "\n" +
                          "O lepesek: " + jatek.oLepesek;

            if (jatek.allapot == "folyamatban")
            {
                info += "\nKovetkezo: " + jatek.kovetkezo;
            }

            OldalInfoText.Text = info;
        }
    }
}
