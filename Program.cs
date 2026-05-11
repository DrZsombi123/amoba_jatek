using System;

namespace Amoba
{
    public class Program
    {
        private const string MentesUtvonal = "saves/amoba_save.csv";
        private static Jatek jatek = new Jatek();

        public static void Main()
        {
            bool kilepes = false;

            while (!kilepes)
            {
                MenuKiir();
                Console.Write("Valasztas: ");
                string valasz = Console.ReadLine();
                Console.WriteLine();

                switch (valasz)
                {
                    case "1":
                        UjJatekIndit();
                        break;
                    case "2":
                        JatekMentese();
                        break;
                    case "3":
                        JatekBetoltes();
                        break;
                    case "4":
                        LepestKer('X');
                        break;
                    case "5":
                        LepestKer('O');
                        break;
                    case "6":
                        StatisztikaKiir();
                        break;
                    case "0":
                        kilepes = true;
                        break;
                    default:
                        Console.WriteLine("Ismeretlen menupont.");
                        break;
                }

                if (!kilepes)
                {
                    if (jatek.VanJatek())
                    {
                        Console.WriteLine();
                        TablatRajzol();
                    }

                    Console.WriteLine();
                    Console.WriteLine("Nyomjon Entert a folytatashoz.");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        private static void MenuKiir()
        {
            Console.WriteLine("=== AMOBA JATEK ===");
            Console.WriteLine("1 Uj jatek");
            Console.WriteLine("2 Jatek mentese");
            Console.WriteLine("3 Jatek betoltese");
            Console.WriteLine("4 X lepes");
            Console.WriteLine("5 O lepes");
            Console.WriteLine("6 Statisztika");
            Console.WriteLine("0 Kilepes");
            Console.WriteLine();
        }

        private static void UjJatekIndit()
        {
            int meret = SzamotKer("Adja meg a tabla meretet (" + Jatek.MinMeret + "-" + Jatek.MaxMeret + "): ");

            if (jatek.UjJatek(meret))
            {
                Console.WriteLine("Uj jatek indult " + meret + "x" + meret + " meretu tablan.");
            }
            else
            {
                Console.WriteLine("A tabla merete csak " + Jatek.MinMeret + " es " + Jatek.MaxMeret + " kozott lehet.");
            }
        }

        private static void JatekMentese()
        {
            if (!jatek.VanJatek())
            {
                Console.WriteLine("Nincs mit menteni.");
                return;
            }

            if (Mentes.Ment(jatek, MentesUtvonal))
            {
                Console.WriteLine("A jatek mentve: " + MentesUtvonal);
            }
        }

        private static void JatekBetoltes()
        {
            Jatek betoltott = Mentes.Betolt(MentesUtvonal);

            if (betoltott == null)
            {
                return;
            }

            jatek = betoltott;
            Console.WriteLine("A jatek betoltve: " + MentesUtvonal);
        }

        private static void LepestKer(char jatekos)
        {
            if (!jatek.VanJatek())
            {
                Console.WriteLine("Eloszor inditson uj jatekot vagy toltson be mentest.");
                return;
            }

            if (jatek.allapot != "folyamatban")
            {
                Console.WriteLine("A jatek mar veget ert, nem lehet uj lepest tenni.");
                return;
            }

            if (jatek.kovetkezo != jatekos)
            {
                Console.WriteLine("Most a(z) " + jatek.kovetkezo + " jatekos kovetkezik.");
                return;
            }

            Console.WriteLine("A(z) " + jatekos + " jatekos lep.");
            int sor = SzamotKer("Sor: ");
            int oszlop = SzamotKer("Oszlop: ");
            jatek.Lep(jatekos, sor, oszlop);
            Console.WriteLine(jatek.utolsoUzenet);
        }

        private static void StatisztikaKiir()
        {
            if (!jatek.VanJatek())
            {
                Console.WriteLine("Meg nincs elinditott vagy betoltott jatek.");
                return;
            }

            jatek.StatisztikatIr();
        }

        private static int SzamotKer(string kerdes)
        {
            while (true)
            {
                Console.Write(kerdes);
                int szam;

                if (int.TryParse(Console.ReadLine(), out szam))
                {
                    return szam;
                }

                Console.WriteLine("Kerem, egesz szamot adjon meg.");
            }
        }

        private static void TablatRajzol()
        {
            Console.Write("    ");

            for (int oszlop = 1; oszlop <= jatek.meret; oszlop++)
            {
                Console.Write(oszlop.ToString().PadLeft(2));
                Console.Write(" ");
            }

            Console.WriteLine();

            for (int sor = 0; sor < jatek.meret; sor++)
            {
                Console.Write((sor + 1).ToString().PadLeft(3));
                Console.Write(" ");

                for (int oszlop = 0; oszlop < jatek.meret; oszlop++)
                {
                    Console.Write(jatek.tabla[sor, oszlop].ToString().PadLeft(2));
                    Console.Write(" ");
                }

                Console.WriteLine();
            }
        }

    }
}
