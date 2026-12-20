public class Solution
{
    public int MySqrt(int x)
    {
        double new_x = x;
        double eps = 1e-5;
        double s = x;
        while (Math.Abs(new_x - s / new_x) > eps)
        {
            new_x = (new_x + s / new_x) * 0.5;
        }
        return (int)new_x;
    }
}