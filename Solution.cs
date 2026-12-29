public class Solution
{
    public int MinLights(int[] lights)
    {
        int n = lights.Length;

        // Difference array: a range [l, r] is recorded by touching only its two ends -> O(1) per bulb.
        var diff = new int[n + 1];
        for (int i = 0; i < n; i++)
        {
            int v = lights[i];
            if (v == 0) continue;
            int l = System.Math.Max(0, i - v);
            int r = System.Math.Min(n - 1, i + v);
            diff[l]++;
            diff[r + 1]--;
        }

        // Greedy: the leftmost dark cell i must be covered by some new bulb.
        // A bulb at i+1 covers i..i+2 -> reaches furthest right while still covering i.
        // (Bulbs may stand on lit cells; off-road coverage is just clipped.)
        int added = 0, cover = 0, newEnd = -1; // newEnd = last cell lit by our added bulbs
        for (int i = 0; i < n; i++)
        {
            cover += diff[i];                  // prefix sum = number of existing bulbs lighting i
            if (cover > 0 || i <= newEnd) continue;
            added++;
            newEnd = i + 2;
        }
        return added;
    }
}
