using System.Collections;

namespace DynamischeListen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Dynamische Listen: ArrayList
            #region ArrayList

            ArrayList list = new ArrayList();

            // Objekte einfügen
            Student student = new Student("Hans Dampf", 1990, 4711);
            list.Add(student);
            list.Add(new Student("Erwin Igel", 1991, 1234));
            list.Add(new Student("Emil Grünkern", 1990, 815));

            // Alle Objekte anzeigen
            string ausgabe = "";
            foreach (object o in list)
            {
                Student? s = o as Student; // Downcast (? -> darf NULL sein)
                ausgabe += s.Name;
                ausgabe += Environment.NewLine;
            }

            ausgabe += "Student enthalten? ";
            ausgabe += list.Contains(student);
            ausgabe += Environment.NewLine;

            list.Remove(student);

            ausgabe += "Student enthalten? ";
            ausgabe += list.Contains(student);
            ausgabe += Environment.NewLine;
            Console.WriteLine(ausgabe);

            #endregion

            // Dynamische Listen: List<T>
            #region List<T>
            
            List<Student> list2 = new List<Student>();
            
            // Objekte einfügen
            list2.Add(student);
            list2.Add(new Student("Erwin Igel", 1991, 1234));
            list2.Add(new Student("Emil Grünkern", 1990, 815));

            // Alle Objekte anzeigen
            ausgabe = "";
            foreach (Student s in list2)
            {
                // Die Referenzen haben schon den passenden Typen
                ausgabe += s.Name;
                ausgabe += Environment.NewLine;
            }
            Console.WriteLine(ausgabe);
            #endregion

            // Dynamische Listen: Dictionary<TKey, TValue>
            #region Dictionary<TKey, TValue>

            Dictionary<int, Student> studenten = new Dictionary<int, Student>();
            // Studierende mit Matrikelnummer als Hash-Key abspeichern.
            student = new Student("Hans Dampf", 1990, 4711);
            studenten[4711] = student;
            studenten[1234] = new Student("Erwin Igel", 1991, 1234);
            studenten[815] = new Student("Emil Grünkern", 1990, 815);

            Console.WriteLine(studenten[4711].Name);


            #endregion
        }
    }
}
