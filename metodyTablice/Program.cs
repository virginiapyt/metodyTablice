namespace metodyTablice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            int[] czynniki = Liczby.Rozklad(15);
            Console.WriteLine(string.Join(", ",czynniki));

        }
    }
}
