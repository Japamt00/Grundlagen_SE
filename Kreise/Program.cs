namespace Kreise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Objekte mit unterschiedlichen Konstruktoren anlegen
            Kreis kreis1 = new Kreis();
            Kreis kreis2 = new Kreis(12);
            Kreis kreis3 = new Kreis(1, 2, 5.0);

            // Zwei Kreis-Objekte anlegen
            Kreis k1 = new Kreis(1.0);
            Kreis k2 = new Kreis(2.0);

            // Die Umfänge berechnen und ausgeben
            double umfang1 = k1.BerechneUmfang();
            Console.WriteLine(umfang1);

            double umfang2 = k2.BerechneUmfang();
            Console.WriteLine(umfang2);


            // Methode ohne Rückgabewert aufrufen
            Kreis k7 = new Kreis(1, 2, 5.0);
            k7.VerschiebeUmEinsNachRechts();

            // Methode mit Objekt als Rückgabewert aufrufen
            Kreis k8 = k1.Dupliziere();

            // Methoden mit Parametern aufrufen
            Kreis k3 = new Kreis(5.0);
            k3.VerschiebeAnPosition(2.0, 1.6666);
            bool istInQuadrant1 = k2.IstMitteInQuadrant(1);
            Console.WriteLine(istInQuadrant1);


            Kreis kreis4 = new Kreis(1, 2, 5.0);
            bool istInQuadrant2 = kreis4.IstMitteInQuadrant(1);

            Kreis k5 = new Kreis(0, 0, 5);
            Kreis k6 = new Kreis(5, 6, 1);


            bool kreiseSchneidenSich = k5.Schneidet(k6);
            Console.WriteLine(k5.Schneidet(k6));

            // Property verwenden
            Kreis kreis = new Kreis(5.0);
            double radius = kreis.Radius; // Wert lesen
            //kreis.Radius += 30.0; // Wert schreiben

            Kreis[] kreisArray = new Kreis[5];

            for (int i = 0; i < kreisArray.Length; i++)
            {
                kreisArray[i] = new Kreis(2 * i, i, 0.0);
            }


            Console.ReadKey();

        }
    }
}
