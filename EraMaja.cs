namespace Apartments
{
    public class EraMaja : Hoone
    {
        public bool OnElektriautoLaadija { get; set; }

        public EraMaja(string aadress, int pindala, Uks majaUks, bool onElektriautoLaadija) : base(aadress, pindala, majaUks)
        {
            OnElektriautoLaadija = onElektriautoLaadija;
        }
        public override double ArvutaYlalpidamiskulu()
        {
            if (OnElektriautoLaadija) return Pindala * 12.5d + 600;
            else return Pindala * 12.5d;
        }
    }
}