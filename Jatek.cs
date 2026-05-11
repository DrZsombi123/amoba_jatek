using System;
using System.Linq;

namespace Amoba
{
    public class Jatek
    {
        public int meret;
        public char[,] tabla;
        public char kovetkezo;
        public string allapot;
        public int xLepesek;
        public int oLepesek;
        public string utolsoUzenet;

        public Jatek()
        {
            allapot = "nincs";
            utolsoUzenet = "";
        }

        public bool VanJatek()
        {
            return allapot != "nincs";
        }

        public bool UjJatek(int ujMeret)
        {
            if (ujMeret < 5 || ujMeret > 30)
            {
                return false;
            }

            meret = ujMeret;
            tabla = new char[meret, meret];

            for (int sor = 0; sor < meret; sor++)
            {
                for (int oszlop = 0; oszlop < meret; oszlop++)
                {
                    tabla[sor, oszlop] = '.';
                }
            }

            kovetkezo = 'X';
            allapot = "folyamatban";
            xLepesek = 0;
            oLepesek = 0;
            utolsoUzenet = "";
            return true;
        }

        public bool Lep(char jatekos, int sor, int oszlop)
        {
            if (allapot == "nincs")
            {
                utolsoUzenet = "Eloszor uj jatekot kell inditani vagy mentest betolteni.";
                return false;
            }

            if (allapot != "folyamatban")
            {
                utolsoUzenet = "A jatek mar veget ert, nem lehet uj lepest tenni.";
                return false;
            }

            if (jatekos != kovetkezo)
            {
                utolsoUzenet = "Most a(z) " + kovetkezo + " jatekos kovetkezik.";
                return false;
            }

            if (sor < 1 || sor > meret || oszlop < 1 || oszlop > meret)
            {
                utolsoUzenet = "A megadott koordinata a tablan kivul van.";
                return false;
            }

            int sorIndex = sor - 1;
            int oszlopIndex = oszlop - 1;

            if (tabla[sorIndex, oszlopIndex] != '.')
            {
                utolsoUzenet = "Ez a mezo mar foglalt.";
                return false;
            }

            tabla[sorIndex, oszlopIndex] = jatekos;

            if (jatekos == 'X')
            {
                xLepesek++;
            }
            else
            {
                oLepesek++;
            }

            if (VanGyoztes(sorIndex, oszlopIndex))
            {
                if (jatekos == 'X')
                {
                    allapot = "X nyert";
                }
                else
                {
                    allapot = "O nyert";
                }

                utolsoUzenet = "A(z) " + jatekos + " jatekos nyert!";
                return true;
            }

            if (xLepesek + oLepesek == meret * meret)
            {
                allapot = "dontetlen";
                utolsoUzenet = "A jatek dontetlennel veget ert.";
                return true;
            }

            if (kovetkezo == 'X')
            {
                kovetkezo = 'O';
            }
            else
            {
                kovetkezo = 'X';
            }

            utolsoUzenet = "Sikeres lepes. A(z) " + kovetkezo + " jatekos kovetkezik.";
            return true;
        }

        public bool VanGyoztes(int sorIndex, int oszlopIndex)
        {
            char jel = tabla[sorIndex, oszlopIndex];

            // Vizszintes
            int szam = 1;
            int aktualisSor = sorIndex;
            int aktualisOszlop = oszlopIndex - 1;
            while (aktualisOszlop >= 0 && tabla[aktualisSor, aktualisOszlop] == jel)
            {
                szam++;
                aktualisOszlop--;
            }
            aktualisOszlop = oszlopIndex + 1;
            while (aktualisOszlop < meret && tabla[aktualisSor, aktualisOszlop] == jel)
            {
                szam++;
                aktualisOszlop++;
            }
            if (szam >= 5)
            {
                return true;
            }

            // Fuggoleges
            szam = 1;
            aktualisSor = sorIndex - 1;
            aktualisOszlop = oszlopIndex;
            while (aktualisSor >= 0 && tabla[aktualisSor, aktualisOszlop] == jel)
            {
                szam++;
                aktualisSor--;
            }
            aktualisSor = sorIndex + 1;
            while (aktualisSor < meret && tabla[aktualisSor, aktualisOszlop] == jel)
            {
                szam++;
                aktualisSor++;
            }
            if (szam >= 5)
            {
                return true;
            }

            // Atlo \ (bal-felultol jobb-alulig)
            szam = 1;
            aktualisSor = sorIndex - 1;
            aktualisOszlop = oszlopIndex - 1;
            while (aktualisSor >= 0 && aktualisOszlop >= 0 && tabla[aktualisSor, aktualisOszlop] == jel)
            {
                szam++;
                aktualisSor--;
                aktualisOszlop--;
            }
            aktualisSor = sorIndex + 1;
            aktualisOszlop = oszlopIndex + 1;
            while (aktualisSor < meret && aktualisOszlop < meret && tabla[aktualisSor, aktualisOszlop] == jel)
            {
                szam++;
                aktualisSor++;
                aktualisOszlop++;
            }
            if (szam >= 5)
            {
                return true;
            }

            // Atlo / (jobb-felultol bal-alulig)
            szam = 1;
            aktualisSor = sorIndex - 1;
            aktualisOszlop = oszlopIndex + 1;
            while (aktualisSor >= 0 && aktualisOszlop < meret && tabla[aktualisSor, aktualisOszlop] == jel)
            {
                szam++;
                aktualisSor--;
                aktualisOszlop++;
            }
            aktualisSor = sorIndex + 1;
            aktualisOszlop = oszlopIndex - 1;
            while (aktualisSor < meret && aktualisOszlop >= 0 && tabla[aktualisSor, aktualisOszlop] == jel)
            {
                szam++;
                aktualisSor++;
                aktualisOszlop--;
            }
            if (szam >= 5)
            {
                return true;
            }

            return false;
        }

        public int UresMezok()
        {
            return tabla.Cast<char>().Count(cella => cella == '.');
        }

        public void StatisztikatIr()
        {
            Console.WriteLine("Tabla merete: " + meret + "x" + meret);
            Console.WriteLine("X lepesek: " + xLepesek);
            Console.WriteLine("O lepesek: " + oLepesek);
            Console.WriteLine("Osszes lepes: " + (xLepesek + oLepesek));
            Console.WriteLine("Ures mezok: " + UresMezok());
            Console.WriteLine("Jatek allapota: " + allapot);

            if (allapot == "folyamatban")
            {
                Console.WriteLine("Kovetkezo jatekos: " + kovetkezo);
            }
        }
    }
}
