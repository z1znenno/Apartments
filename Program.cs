namespace Apartments
{
    class Program
    {
        public static void Main(string[] args)
        {
            Uks eraUks = new Uks("Pruun", "12345");
            Uks korteriUks = new Uks("Roheline", "123");

            EraMaja eraMaja = new EraMaja("Linnamae", 12, eraUks, true);
            KorteriteMaja korteriteMaja = new KorteriteMaja("Mustakivi", 14, korteriUks, 2);
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    string Parool = Console.ReadLine()!;    
                    eraMaja.InfoParing(Parool);
                    break;
                }
                catch (UnauthorizedAccessException e)
                {
                    System.Console.WriteLine(e.Message);
                }
            }
        }
    }
}