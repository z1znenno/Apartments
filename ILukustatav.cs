namespace Apartments
{
    public interface ILukustatav
    {
        bool OnLukus { get; }
        bool Lukusta();
        bool Ava(string parool);
    }
}