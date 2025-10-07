namespace Zadanie1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            wyswietlUlamek(48, 18);
            wyswietlUlamek(100, 25);
            wyswietlUlamek(17, 13);
        }

        //Ułamki się nie skracały, ponieważ nic z licznikiem i mianownikiem nie było robione
        //Używając algorytmu Euklidesa można znaleźć NWD licznika i manownika i poźniej podzielić licznik i mianownik przez NWD, żeby otrzymać
        //ułamek nieskracalny
        static void wyswietlUlamek(int licznik, int mianownik)
        {
            int nwd = NWD(licznik, mianownik);
            Console.WriteLine("Ułamek: " + licznik + "/" + mianownik);
            Console.WriteLine("Skrócony : " + licznik / nwd + "/" + mianownik / nwd);
            Console.WriteLine("—");
        }

        static int NWD(int a, int b)
        {
            while (a != b)
            {
                if (a > b)
                    a = a - b;
                else
                    b = b - a;
            }

            return a;
        }
    }
}
