namespace afhd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("while go");
            int i = 1;

            do
            {
                Console.WriteLine(i);
                i++;
            } while (i <= 10);
        }
    }
}
