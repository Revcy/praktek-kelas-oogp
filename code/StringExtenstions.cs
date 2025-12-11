static class StringExtensions
{
    public static string CenterString(this string stringToCenter, int length)
    {
        if (stringToCenter.Length >= length)
        {
            return stringToCenter;
        }

        int leftPad = (length - stringToCenter.Length) / 2;
        int rightPad = length - stringToCenter.Length - leftPad;

        return stringToCenter.PadLeft(stringToCenter.Length + leftPad).PadRight(length);
    }
}
