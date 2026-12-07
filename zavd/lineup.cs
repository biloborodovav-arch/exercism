public static class LineUp
{
    public static string Format(string name, int number)
    {
        string suffix = "th";

        int last = number % 10;
        int lastTwo = number % 100;

        if (lastTwo == 11 || lastTwo == 12 || lastTwo == 13)
        {
            suffix = "th";
        }
        else if (last == 1)
        {
            suffix = "st";
        }
        else if (last == 2)
        {
            suffix = "nd";
        }
        else if (last == 3)
        {
            suffix = "rd";
        }

        return name + ", you are the " + number + suffix + " customer we serve today. Thank you!";
    }
}