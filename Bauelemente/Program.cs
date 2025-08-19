namespace Bauelemente
{
    internal class Program
    {

        static void Print(Bauelement b)
        {
            string text = b.GetElementSpecificValues();
            Console.WriteLine(text);
        }

        static void Main(string[] args)
        {
            Widerstand widerstand = new Widerstand(20, 5, 6, 0.27);
            widerstand.Preis = 0.27;
            widerstand.Position.X = 5;
            widerstand.Position.Y = 6;
            widerstand.R = 20;
            string text = widerstand.GetElementSpecificValues();

            Spule spule = new Spule(20, 5, 6, 0.27);
            spule.Preis = 0.45;
            spule.Position.X = 0;
            spule.Position.Y = 0;
            spule.L = 20;
            text += spule.GetElementSpecificValues();

            Kondensator kondensator = new Kondensator(20, 5, 6, 0.27);
            kondensator.Preis = 1.13;
            kondensator.Position.X = 7;
            kondensator.Position.Y = 74;
            kondensator.C = 20;
            text += kondensator.GetElementSpecificValues();

            Console.WriteLine(text);




            //Polymorphismus
            Kondensator meinKondensator = new Kondensator(230, 3, 3, 0.02);
            Spule meineSpule = new Spule(30, 0, 6, 0.17);

            //Print(meinKondensator);
            //Print(meineSpule);


            Bauelement[] bauelemente = new Bauelement[5];

            bauelemente[0] = new Spule(20, 0, 0, 0.17);
            bauelemente[1] = new Widerstand(200, 2, 2, 0.01);
            bauelemente[2] = new Kondensator(230, 3, 3, 0.02);
            bauelemente[3] = new Spule(25, 4, 10, 0.07);



        }
    }
}
