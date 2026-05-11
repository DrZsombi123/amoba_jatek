using System;
using System.IO;
using System.Linq;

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

                StreamWriter sw = new StreamWriter(utvonal);

                sw.WriteLine("meret;" + jatek.meret);
                sw.WriteLine("kovetkezo;" + jatek.kovetkezo);
                sw.WriteLine("allapot;" + jatek.allapot);
                sw.WriteLine("xLepesek;" + jatek.xLepesek);
                sw.WriteLine("oLepesek;" + jatek.oLepesek);

                for (int sorIndex = 0; sorIndex < jatek.meret; sorIndex++)
                {
                    string sor = "sor;" + string.Join(";", Enumerable.Range(0, jatek.meret).Select(oszlop => jatek.tabla[sorIndex, oszlop]));
                    sw.WriteLine(sor);
                }

                sw.Close();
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
                Jatek jatek = new Jatek();

                jatek.meret = int.Parse(sorok[0].Split(';')[1]);
                jatek.tabla = new char[jatek.meret, jatek.meret];
                jatek.kovetkezo = sorok[1].Split(';')[1][0];
                jatek.allapot = sorok[2].Split(';')[1];
                jatek.xLepesek = int.Parse(sorok[3].Split(';')[1]);
                jatek.oLepesek = int.Parse(sorok[4].Split(';')[1]);

                for (int sorIndex = 0; sorIndex < jatek.meret; sorIndex++)
                {
                    string[] reszek = sorok[5 + sorIndex].Split(';');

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
