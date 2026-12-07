public static class BottleSong
{
    private static string[] numbers = new string[]
    {
        "no", "one", "two", "three", "four", "five",
        "six", "seven", "eight", "nine", "ten"
    };

    public static IEnumerable<string> Recite(int startBottles, int takeDown)
    {
        List<string> lines = new List<string>();

        for (int i = 0; i < takeDown; i++)
        {
            int bottles = startBottles - i;

            if (i > 0)
            {
                lines.Add("");
            }

            string current = Capitalize(Bottles(bottles));

            lines.Add($"{current} hanging on the wall,");
            lines.Add($"{current} hanging on the wall,");
            lines.Add("And if one green bottle should accidentally fall,");
            lines.Add($"There'll be {Bottles(bottles - 1)} hanging on the wall.");
        }

        return lines;
    }

    private static string Bottles(int count)
    {
        string word = "bottles";

        if (count == 1)
        {
            word = "bottle";
        }

        return $"{numbers[count]} green {word}";
    }

    private static string Capitalize(string text)
    {
        return char.ToUpper(text[0]) + text.Substring(1);
    }
}