namespace ZadaniaEuklidesa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Wprowadź a: ");
            int a = Convert.ToInt16(Console.ReadLine());
            Console.Write("Wprowadź b: ");
            int b = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine($"NWD({a},{b}) = {NWD(a, b)}");
        }

        //**************************
        //nazwa funkcji: NWD
        //opis funkcji: szuka największego wspólnego dzielnika dwóch liczb
        //parametry: a - liczba całkowita
        //           b - liczba całkowitas
        //zwracany typ i opis: int - zwraca największy wspólny dzielnik
        //autor: Paweł
        //**************************
        static int NWD(int a, int b)
        {
            while(a != b)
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
