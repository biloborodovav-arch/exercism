public static class EliudsEggs
{
    public static int EggCount(int encodedCount)
    {
        int count = 0;
        int number = encodedCount;

        while (number > 0)
        {
            if (number % 2 == 1)
            {
                count = count + 1;
            }
            number = number / 2;
        }

        return count;
    }
}