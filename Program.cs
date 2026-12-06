namespace GIK299_L1_h26ismfa
{
    internal class Program
    {
        // Labb 1 - Wind chill-kalkylator
        // Del 1: läs in temperatur och vindhastighet, räkna ut WCT och skriv ut svaret.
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

            // Läs in vindhastigheten i km/h
            Console.Write("Ange vindhastighet i km/h: ");
            vindhastighet = double.Parse(Console.ReadLine());

            // Räknar ut WCT. C# har ingen ^ så Math.Pow används för upphöjt till.
            wct = 13.12 + 0.6215 * temperatur - 11.37 * Math.Pow(vindhastighet, 0.16) + 0.3965 * temperatur * Math.Pow(vindhastighet, 0.16);

            // Skriver ut WCT med en decimal (F1)
            Console.WriteLine();
            Console.WriteLine("Wind chill-faktorn är " + wct.ToString("F1") + " grader.");
        }
    }
}