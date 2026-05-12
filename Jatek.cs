using System;
using System.Linq;

namespace Amoba
{
    public class Jatek
    {
        public const int MinMeret = 5;
        public const int MaxMeret = 30;
        public const int GyozelmiHossz = 5;

        public int meret; // aktuális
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
            if (ujMeret < MinMeret || ujMeret > MaxMeret)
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

            if (LezarultAJatek(sorIndex, oszlopIndex, jatekos))
            {
                return true;
            }

            Valt();
            utolsoUzenet = "Sikeres lepes. A(z) " + kovetkezo + " jatekos kovetkezik.";
            return true;
        }

        private bool LezarultAJatek(int sorIndex, int oszlopIndex, char jatekos)
        {
            if (VanGyoztes(sorIndex, oszlopIndex))
            {
                allapot = (jatekos == 'X') ? "X nyert" : "O nyert";
                utolsoUzenet = "A(z) " + jatekos + " jatekos nyert!";
                return true;
            }

            if (xLepesek + oLepesek == meret * meret)
            {
                allapot = "dontetlen";
                utolsoUzenet = "A jatek dontetlennel veget ert.";
                return true;
            }

            return false;
        }

        private void Valt()
        {
            kovetkezo = (kovetkezo == 'X') ? 'O' : 'X';
        }

        public bool VanGyoztes(int sorIndex, int oszlopIndex)
        {
            char jel = tabla[sorIndex, oszlopIndex];

            if (SzamolIranyba(sorIndex, oszlopIndex, 0, 1, jel) >= GyozelmiHossz) return true;  // vízszintes (jobbra/balra)
            if (SzamolIranyba(sorIndex, oszlopIndex, 1, 0, jel) >= GyozelmiHossz) return true;  // függőleges (lefelé/fölfelé)
            if (SzamolIranyba(sorIndex, oszlopIndex, 1, 1, jel) >= GyozelmiHossz) return true;  // átló (jobbra-le / balra-fel)
            if (SzamolIranyba(sorIndex, oszlopIndex, 1, -1, jel) >= GyozelmiHossz) return true; // másik átló (balra-le / jobbra-fel)

            return false;
        }

        private int SzamolIranyba(int sorIndex, int oszlopIndex, int dSor, int dOszlop, char jel)
        {
            int szam = 1;

            int aktualisSor = sorIndex - dSor;
            int aktualisOszlop = oszlopIndex - dOszlop;
            while (aktualisSor >= 0 && aktualisSor < meret && aktualisOszlop >= 0 && aktualisOszlop < meret && tabla[aktualisSor, aktualisOszlop] == jel)
            {
                szam++;
                aktualisSor -= dSor;
                aktualisOszlop -= dOszlop;
            }

            aktualisSor = sorIndex + dSor;
            aktualisOszlop = oszlopIndex + dOszlop;
            while (aktualisSor >= 0 && aktualisSor < meret && aktualisOszlop >= 0 && aktualisOszlop < meret && tabla[aktualisSor, aktualisOszlop] == jel)
            {
                szam++;
                aktualisSor += dSor;
                aktualisOszlop += dOszlop;
            }

            return szam;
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
