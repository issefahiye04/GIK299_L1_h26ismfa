namespace GIK299_L1_h26ismfa
{
    internal class Program
    {
        // Labb 1 - Wind chill-kalkylator
        // Del 1: läs in temperatur och vindhastighet, räkna ut WCT och skriv ut svaret.
        // Del 2: debuggern (se DEBUG-kommentaren vid beräkningen).
        static void Main(string[] args)
        {
            // Variabler av typen double eftersom värdena kan ha decimaler
            double temperatur = 0;
            double vindhastighet = 0;
            double wct = 0;

            Console.WriteLine("WIND CHILL-KALKYLATOR");
            Console.WriteLine();

            // Läs in temperaturen. ReadLine ger alltid text, så den görs om till ett tal med Parse.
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
            Console.WriteLine("Wind chill-faktorn är " + wct.ToString("F1") + " grader.");
        }
    }
}