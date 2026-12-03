namespace csharpPractice.Day1;

public class Anagram
{
    public static bool IsAnagram(string s, string t)
{
    if (s.Length != t.Length)
    {
        return false;
    }

    Dictionary<char, int> characters = new Dictionary<char, int>();

    foreach (char c in s)
    {
        if (characters.ContainsKey(c))
        {
            characters[c]++;
        }
        else
        {
            characters[c] = 1;
        }
    }

    foreach (char c in t)
    {
        if (!characters.ContainsKey(c))
        {
            return false;
        }

        characters[c]--;

        if (characters[c] < 0)
        {
            return false;
        }
    }

    return true;
}
}