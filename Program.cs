using System;
using System.Linq;

static int Brute(int[] a)
{
    int n = a.Length;
    var lit = new bool[n];
    for (int i = 0; i < n; i++) if (a[i] > 0)
        for (int p = Math.Max(0, i - a[i]); p <= Math.Min(n - 1, i + a[i]); p++) lit[p] = true;
    int best = n;
    for (int mask = 0; mask < (1 << n); mask++)
    {
        var c = (bool[])lit.Clone();
        int cnt = 0;
        for (int j = 0; j < n; j++) if ((mask >> j & 1) == 1)
        {
            cnt++;
            for (int p = Math.Max(0, j - 1); p <= Math.Min(n - 1, j + 1); p++) c[p] = true;
        }
        if (c.All(x => x)) best = Math.Min(best, cnt);
    }
    return best;
}

var s = new Solution();
Console.WriteLine(s.MinLights(new[] {0,0,0,0}) + " (expect 2)");
Console.WriteLine(s.MinLights(new[] {0,0,0,2,0}) + " (expect 1)");
Console.WriteLine(s.MinLights(new[] {0,1,0}) + " (expect 0)");

var rnd = new Random(1);
for (int t = 0; t < 3000; t++)
{
    int n = rnd.Next(1, 11);
    var a = Enumerable.Range(0, n).Select(_ => rnd.Next(4) == 0 ? rnd.Next(1, 3) : 0).ToArray();
    if (s.MinLights(a) != Brute(a)) { Console.WriteLine("MISMATCH " + string.Join(",", a)); return; }
}
Console.WriteLine("random vs brute: OK");
