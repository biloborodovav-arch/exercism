public static class ScrabbleScore
{
    public static int Score(string input)
    {
        int sum = 0;
        string word = input.ToUpper();

        foreach (char c in word)
        {
            if ("AEIOULNRST".Contains(c))
            {
                sum = sum + 1;
            }
            else if ("DG".Contains(c))
            {
                sum = sum + 2;
            }
            else if ("BCMP".Contains(c))
            {
                sum = sum + 3;
            }
            else if ("FHVWY".Contains(c))
            {
                sum = sum + 4;
            }
            else if (c == 'K')
            {
                sum = sum + 5;
            }
            else if ("JX".Contains(c))
            {
                sum = sum + 8;
            }
            else if ("QZ".Contains(c))
            {
                sum = sum + 10;
            }
        }

        return sum;
    }
}