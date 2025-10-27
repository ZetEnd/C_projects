
using System.Diagnostics.CodeAnalysis;

string[] s = Console.ReadLine().Split();

//int m = int.Parse(Console.ReadLine());
int k = Convert.ToInt32(s[0]);
int n = Convert.ToInt32(s[1]);


int count = 1;
int sum = 0;

for (int j = 0; j < n; j++)
{
    if (j + k <= n)
    {
        //for (int i = 1; i <= k; i++)
        // {
        //     count = count + i;
        // }
        count = count + k;
        count--;
    }
    else
    {
        count = count + (n - j);
    }
}

Console.WriteLine(count);