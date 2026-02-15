using System.Text;

namespace EkolCase;

public class ReplaceRepeatStar
{
     public static string Replace(string text, int n)
    {

        if (string.IsNullOrEmpty(text) || n <= 0)
        {
            return text;
        }

        StringBuilder sb = new StringBuilder();
        int length = text.Length;
        int i = 0;

        while (i < length)
        {
            char currentChar = text[i];
            int counter = 1;

            int j = i + 1;
            while (j < length && text[j] == currentChar)
            {
                counter++;
                j++;
            }

            if (counter >= n)
            {
                sb.Append(new string('*', counter));
            }
            else
            {
                sb.Append(text, i, counter);
            }

            i += counter;
        }

        return sb.ToString();
    }
}