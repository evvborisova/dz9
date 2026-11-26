namespace tumakov
{
    public interface ICipher
    {
        string Encode(string text);
        string Decode(string text);
    }
}
