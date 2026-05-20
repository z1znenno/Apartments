namespace Apartments
{
    public class KorteriteMaja : Hoone
    {
        public int KorteriteArv;

        public KorteriteMaja(string aadress, int pindala, Uks majaUks, int korteriteArv) : base(aadress, pindala, majaUks)
        {
            KorteriteArv = korteriteArv;
        }

        public override double ArvutaYlalpidamiskulu() => (Pindala * 8.0) + (KorteriteArv * 150);
    }
}