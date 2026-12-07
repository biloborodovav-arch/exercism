public static class ResistorColorDuo
{
    public static int Value(string[] colors)
    {
        int first = ColorCode(colors[0]);
        int second = ColorCode(colors[1]);

        return first * 10 + second;
    }

    private static int ColorCode(string color)
    {
        string[] allColors = new string[]
        {
            "black", "brown", "red", "orange", "yellow",
            "green", "blue", "violet", "grey", "white"
        };

        for (int i = 0; i < allColors.Length; i++)
        {
            if (allColors[i] == color)
            {
                return i;
            }
        }

        return -1;
    }
}