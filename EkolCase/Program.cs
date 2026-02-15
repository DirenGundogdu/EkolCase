using EkolCase;

class Program
{
    static void Main(string[] args)
    {
        string data = "aabbbistanbulaaassskkkk b bbbbbcacaankara";

        int n = 3;

        string result = ReplaceRepeatStar.Replace(data, n);
        Console.WriteLine($"n ={n} -> \"{result}\"");
    }
}
