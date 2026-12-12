namespace GIK299_L1_h26ismfa
{
    internal class Program
    {
        // Labb 1 - Wind chill-kalkylator
        // Programmet frågar efter temperatur och vindhastighet (input),
        // räknar ut wind chill-faktorn WCT (process) och skriver ut svaret (output).
        static void Main(string[] args)
        {
            // Variabler av typen double eftersom värdena kan ha decimaler
            double temperatur = 0;
            double vindhastighet = 0;
            double wct = 0;

            // bool som styr while-loopen. Blir false när användaren väljer Avsluta.
            bool programmetKors = true;

            // Del 3 - while-loop som körs tills användaren vill avsluta
            while (programmetKors)
            {
                // Skriver ut menyn
                Console.WriteLine();
                Console.WriteLine("    WIND CHILL-KALKYLATOR");
                Console.WriteLine();
                Console.WriteLine("    1. Beräkna wind chill-faktor");
                Console.WriteLine("    2. Avsluta");
                Console.WriteLine();
                Console.Write("Välj: ");
                string val = Console.ReadLine();

                // Del 3 - switch-sats som kollar vad användaren valde
                switch (val)
                {
                    case "1":
                        // Del 1 - läs in temperaturen. ReadLine ger text, så den görs om till ett tal med Parse.
                        Console.WriteLine();
                        Console.Write("Ange temperatur i °C: ");
                        temperatur = double.Parse(Console.ReadLine());

                        // Fråga om vinden anges i km/h eller m/s
                        Console.WriteLine("Vind i (1) km/h eller (2) m/s");
                        Console.Write("Välj 1 eller 2: ");
                        string enhet = Console.ReadLine();

                        // Läs in vindhastigheten med rätt enhet i instruktionen
                        if (enhet == "1")
                        {
                            Console.Write("Ange vindhastighet i km/h: ");
                        }
                        else
                        {
                            Console.Write("Ange vindhastighet i m/s: ");
                        }
                        vindhastighet = double.Parse(Console.ReadLine());

                        // Formeln behöver km/h, så m/s räknas om (m/s * 3.6 = km/h)
                        if (enhet == "2")
                        {
                            vindhastighet = vindhastighet * 3.6;
                        }

                        // DEBUG (del 2): breakpoint på raden nedan.
                        // Testvärden: T = -10 °C, V = 10 m/s
                        // Watch före F10: temperatur = -10, vindhastighet = 36
                        // Watch efter F10: wct = -20,30...
                        // Reflektion: jag såg att m/s hade räknats om till km/h
                        // innan formeln kördes och att wct fick rätt värde.

                        // Räknar ut WCT. C# har ingen ^ så Math.Pow används för upphöjt till.
                        wct = 13.12 + 0.6215 * temperatur - 11.37 * Math.Pow(vindhastighet, 0.16) + 0.3965 * temperatur * Math.Pow(vindhastighet, 0.16);

                        // Skriver ut WCT med en decimal (F1)
                        Console.WriteLine();
                        Console.WriteLine("    Wind chill-faktorn är " + wct.ToString("F1") + " grader.");
                        break;

                    case "2":
                        // Avslutar programmet
                        Console.WriteLine();
                        Console.WriteLine("Tack för att du använde wind chill-kalkylatorn. Hej då!");
                        programmetKors = false;
                        break;

                    default:
                        // Om man skriver något annat än 1 eller 2
                        Console.WriteLine("Ogiltigt val - välj 1 eller 2.");
                        break;
                }
            }
        }
    }
}