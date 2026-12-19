string haystack = "sadbutsad";
string needle = "sad";
//Console.WriteLine(Solution.StrStr(haystack , needle));
public class Solution
{
    // убрал static потому что LeetCode не принимает так(((
    public  int StrStr(string haystack, string needle)
    {
        if (needle.Length == 0) return 0;
        char first_symb = needle[0];
        for (int i = 0; i <= haystack.Length - needle.Length; i++)
        {
            if (haystack[i] == first_symb)
            {
                bool flag = true;
                for (int j = 0; j < needle.Length; j++)
                {
                    if (needle[j] != haystack[i + j])
                    {
                        flag = false;
                        break;
                    }
                }
                if (flag) return i;
            }
        }
        return -1;
    }
}