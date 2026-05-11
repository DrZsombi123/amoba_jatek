using System;
using System.IO;

namespace Amoba
{
    public static class Mentes
    {
        public static bool Ment(Jatek jatek, string utvonal)
        {
            try
            {
                string mappa = Path.GetDirectoryName(utvonal);

                if (!string.IsNullOrEmpty(mappa))
                {
                    Directory.CreateDirectory(mappa);
                }

                string[] sorok = new string[5 + jatek.meret];
                sorok[0] = "meret;" + jatek.meret;
                sorok[1] = "kovetkezo;" + jatek.kovetkezo;
                sorok[2] = "allapot;" + jatek.allapot;
                sorok[3] = "xLepesek;" + jatek.xLepesek;
                sorok[4] = "oLepesek;" + jatek.oLepesek;

                for (int sorIndex = 0; sorIndex < jatek.meret; sorIndex++)
                {
                    string sor = "sor";
                    for (int oszlop = 0; oszlop < jatek.meret; oszlop++)
                    {
                        sor += ";" + jatek.tabla[sorIndex, oszlop];
                    }
                    sorok[5 + sorIndex] = sor;
                }

                File.WriteAllLines(utvonal, sorok);
                return true;
            }
            catch (Exception hiba)
            {
                Console.WriteLine("Hiba a mentes soran: " + hiba.Message);
                return false;
            }
        }

        public static Jatek Betolt(string utvonal)
        {
            if (!File.Exists(utvonal))
            {
                Console.WriteLine("A mentett fajl nem talalhato: " + utvonal);
                return null;
            }

            try
            {
                string[] sorok = File.ReadAllLines(utvonal);

                if (sorok.Length < 5)
                {
                    Console.WriteLine("Serult mentesi fajl: nincs eleg fejlec.");
                    return null;
                }

                Jatek jatek = new Jatek();

                jatek.meret = int.Parse(sorok[0].Split(';')[1]);

                if (jatek.meret < Jatek.MinMeret || jatek.meret > Jatek.MaxMeret)
                {
                    Console.WriteLine("Serult mentesi fajl: ervenytelen tabla meret.");
                    return null;
                }

                if (sorok.Length < 5 + jatek.meret)
                {
                    Console.WriteLine("Serult mentesi fajl: hianyoznak a tabla sorai.");
                    return null;
                }

                jatek.tabla = new char[jatek.meret, jatek.meret];
                jatek.kovetkezo = sorok[1].Split(';')[1][0];
                jatek.allapot = sorok[2].Split(';')[1];
                jatek.xLepesek = int.Parse(sorok[3].Split(';')[1]);
                jatek.oLepesek = int.Parse(sorok[4].Split(';')[1]);

                for (int sorIndex = 0; sorIndex < jatek.meret; sorIndex++)
                {
                    string[] reszek = sorok[5 + sorIndex].Split(';');

                    if (reszek.Length < jatek.meret + 1)
                    {
                        Console.WriteLine("Serult mentesi fajl: hianyos sor a tablan.");
                        return null;
                    }

                    for (int oszlop = 0; oszlop < jatek.meret; oszlop++)
                    {
                        jatek.tabla[sorIndex, oszlop] = reszek[oszlop + 1][0];
                    }
                }

                return jatek;
            }
            catch (Exception hiba)
            {
                Console.WriteLine("Hiba a betoltes soran: " + hiba.Message);
                return null;
            }
        }
    }
}
