/*
Given two strings s and t, return true if t is an anagram of s, and false otherwise.
An Anagram is a word or phrase formed by rearranging the letters of a different word or phrase, 
typically using all the original letters exactly once.

Example 1:

Input: s = "anagram", t = "nagaram"

Output: true

Example 2:

Input: s = "rat", t = "car"

Output: false
*/

string s = "anagram";
string t = "nagaram";
Console.WriteLine($"Output: {IsAnagram(s, t)}");

bool IsAnagram(string s, string t)
{
    ArgumentNullException.ThrowIfNull(s);
    ArgumentNullException.ThrowIfNull(t);

    if (s.Length != t.Length)
    {
        return false;
    }

    var counts = new Dictionary<char, int>();

    foreach (char c in s)
    {
        counts[c] = counts.GetValueOrDefault(c) + 1;
    }

    foreach (char c in t)
    {
        if (counts.GetValueOrDefault(c) == 0)
        {
            return false;
        }
        counts[c]--;
    }

    return true;
}