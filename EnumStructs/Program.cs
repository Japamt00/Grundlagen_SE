namespace EnumStructs
{

    enum Jahreszeit
    {
        Frühling,
        Sommer,
        Herbst,
        Winter
    }

    struct Uhrzeit
    {
        public int Stunde;
        public int Minute;
        public int Sekunde;
    }





    internal class Program
    {
        static void Main(string[] args)
        {

            Jahreszeit jahreszeit = Jahreszeit.Frühling;

            Uhrzeit zeit;
            zeit.Stunde = 7;
            zeit.Minute = 30;
            zeit.Sekunde = 0;

            Console.WriteLine($"Die Uhrzeit ist: {zeit.Stunde}:{zeit.Minute}:{zeit.Sekunde}");
            Console.WriteLine($"Die aktuelle Jahreszeit ist: {jahreszeit}");


        }
    }
}
