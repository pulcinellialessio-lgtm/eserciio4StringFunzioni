namespace eserciio4StringFunzioni
{
    internal class Program
    {
        static void es4(string frase)
        {
            char[] array = frase.ToCharArray();

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == 'a' || array[i] == 'e' || array[i] == 'i' || array[i] == 'o' || array[i] == 'u' || array[i] == 'A' || array[i] == 'E' || array[i] == 'I' || array[i] == 'O' || array[i] == 'U')
                {
                   
                }
                else
                {
                    Console.Write(array[i]);
                }
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Dimmi una frase");
            string frase = Convert.ToString(Console.ReadLine());

            es4(frase);
        }
    }
}
