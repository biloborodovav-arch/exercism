public static class Etl
{
    public static Dictionary<string, int> Transform(Dictionary<int, string[]> old)
    {
        Dictionary<string, int> result = new Dictionary<string, int>();

        foreach (KeyValuePair<int, string[]> pair in old)
        {
            int points = pair.Key;
            string[] letters = pair.Value;

            foreach (string letter in letters)
            {
                string lowerLetter = letter.ToLower();
                result.Add(lowerLetter, points);
            }
        }

        return result;
    }
}