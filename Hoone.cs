namespace Apartments
{
    public abstract class Hoone
    {
        public string Aadress;
        public int Pindala;
        public Uks MajaUks;

        public Hoone(string aadress, int pindala, Uks majaUks)
        {
            Aadress = aadress;
            Pindala = pindala;
            MajaUks = majaUks;
        }
        
        public void InfoParing(string parool)
        {
            if (!MajaUks.Ava(parool))
            {
                System.Console.WriteLine($"Aaddress on {Aadress}");
                System.Console.WriteLine($"Pindala on {Pindala}");
                System.Console.WriteLine($"Ülalpidamiskulu on {ArvutaYlalpidamiskulu()}€");
            }
            else
            {
                MajaUks.Lukusta();
                throw new UnauthorizedAccessException(message : "Vale parool!");
            }
        }

        public abstract double ArvutaYlalpidamiskulu();
    }
}