namespace Basics
{
    internal class Program
    { 
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            #region Variablentest ----------------------
            //
            // Variablentest
            //

            int val = 10;
            val += 10;
            val = val / 2;
            val++;
            val--;

            // Prüfen, ob das Ergebnis gerade ist
            int residue = val % 2;
            bool isEven = residue == 0;

            string result = "Das Ergebnis ist:";
            result += val;
            result += Environment.NewLine;
            result += "Das Ergebnis ist eine gerade Zahl: ";
            result += isEven;
            result += Environment.NewLine;

            #endregion Variablentest ----------------------

           
            #region Verzweigung ----------------------
            //
            // Variablentest
            //

            int otherValue = 21;

            // Mit if kann man verzweigen
            if (otherValue == 21)
            {
                result += "Der Wert ist 21.";
            }
            else
            {
                result += "Der Wert ist nicht 21.";

            }
            result += Environment.NewLine;

            #endregion Verzweigung ----------------------

            #region Schleifen ----------------------
            //
            // Schleifen
            //
            /* Bei while-Schleifen prüft man am Anfang, 
             * ob die Schleife ausgeführt werden soll */

            int a = 10;

            while (a > 0)
            {
                a -= 3;
                result += a + "; ";
            }

            result += Environment.NewLine;

            /* Bei der do-while-Schleifen prüft man am Ende, ob die Schleife nochmal 
            ausgeführt werden soll */

            a = 10;
            do
            {
                a -= 3;
                result += a + "; ";
            } while (a > 0);

            result += Environment.NewLine;

            // Mit for-Schleifen läuft man oft 
            // bis zu einem bestimmten Endwert
            for (int i = 0; i < 10; i++)
            {
                result += i + "; ";
            }
            result += Environment.NewLine;

            #endregion Schleifen ----------------------

            Console.WriteLine(result);


        }
    }
}
