string s = "iloveleetcode";
string[] words = new string[] { "i", "love", "leetcode", "apples" };
public class Solution
{
    public bool IsPrefixString(string s, string[] words)
    {
        bool result = false;
        string new_str = "";
        foreach (string word in words)
        {
            new_str += word;
            if (new_str == s)
                result = true;
        }
        return result;
    }
}

