public class VowelReverser
{
    private const string Vowels = "aeiouAEIOU";

    public string ReverseVowels(string s)
    {
        ArgumentNullException.ThrowIfNull(s);

        char[] chars = s.ToCharArray();
        int left = 0;
        int right = chars.Length - 1;

        while (left < right)
        {
            if (!Vowels.Contains(chars[left]))
            {
                left++;
            }
            else if (!Vowels.Contains(chars[right]))
            {
                right--;
            }
            else
            {
                (chars[left], chars[right]) = (chars[right], chars[left]);
                left++;
                right--;
            }
        }

        return new string(chars);
    }
}