/*
 
Given an array arr[], the task is to print every alternate element of the array starting from the first element.

Examples:

Input: arr[] = [10, 20, 30, 40, 50]
Output: 10 30 50
Explanation: Print the first element(10), skip the second element (20), print the third element (30), skip the fourth element(40) and print the fifth element(50).

Input: arr[] = [-5, 1, 4, 2, 12]
Output: -5 4 12

 */
static List<int> getAlternates(int[] arr)
{
    List<int> result = new List<int>();

    for (int i = 0; i < arr.Length; i += 2)
    {
        result.Add(arr[i]);
    }
    return result;
}

int[] arr = { 10, 20, 30, 40, 50 };
List<int> res = getAlternates(arr);

Console.WriteLine(string.Join(" ", res));
Console.ReadLine();