using static System.Net.Mime.MediaTypeNames;

string s = "   fly me   to   the moon";
Solution solution = new Solution();
Console.WriteLine(solution.LengthOfLastWord(s));
public class Solution
{
    public int LengthOfLastWord(string s)
    {
        string[] words = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            Console.WriteLine(word);
        }
        return words[words.Length - 1].Length;
        
    }
}