public static class Pangram
{
    public static bool IsPangram(string input)
    {
        string text = input.ToLower();

        for (char letter = 'a'; letter <= 'z'; letter++)
        {
            if (!text.Contains(letter))
            {
                return false;
            }
        }

        return true;
    }
}