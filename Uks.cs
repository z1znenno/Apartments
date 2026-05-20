namespace Apartments
{
    public class Uks : ILukustatav
    {
        private bool _onLukus = true;
        public string? Varv { get; set; }
        private readonly string Parool;
        public bool OnLukus{
            get
            {
                return _onLukus;
            }
        }

        public Uks(string varv, string parool)
        {
            Varv = varv;
            Parool = parool;
        }

        public bool Lukusta()
        {
            _onLukus = true;
            System.Console.WriteLine($"Uks {Varv} on lukus");
            return _onLukus;
        }

        public bool Ava(string parool)
        {
            if (parool == Parool)
            {
                _onLukus = false;
                System.Console.WriteLine("Uks on avatud");
            }
            else 
            {
                throw new ArgumentException(message : "Vale parool! Access denied.");
            }
            return _onLukus;
        }
    }
}
