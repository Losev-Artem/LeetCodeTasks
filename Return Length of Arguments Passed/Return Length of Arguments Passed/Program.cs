int function (object []arr)
{
    if (arr == null || arr.Length == 0)
        return 0;
    int res = 0;
    foreach (object obj in arr)
    {
        res += 1;
    }
    return res;
}

object[] arr = new object[10];
arr[0] = 1;
Console.WriteLine(function(arr));