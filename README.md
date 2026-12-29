# 3964. Minimum Lights to Illuminate a Road (Medium)

[LeetCode](https://leetcode.com/problems/minimum-lights-to-illuminate-a-road/)

## Problem
`lights` has length `n` (positions `0..n-1`).
- `lights[i] = v > 0`: a working bulb at `i` lights `max(0, i-v)..min(n-1, i+v)`.
- `lights[i] = 0`: no bulb.
- An **added** bulb at `j` lights `max(0, j-1)..min(n-1, j+1)`.

Return the minimum number of added bulbs so every position is lit.
Constraints: `1 <= n <= 10^5`, `0 <= lights[i] <= n`.

Examples: `[0,0,0,0] -> 2`, `[0,0,0,2,0] -> 1`.

## Pattern
Difference array (range marking) + greedy interval cover.

## Fix / Approach
1. **Brute force (O(n^2))**: mark every cell of every bulb's range. A large `v` touches ~n cells, ~n times.
2. **Difference array (O(n))**: for each bulb do `diff[l]++`, `diff[r+1]--`. A running prefix sum at `i` is the number of existing bulbs lighting `i`.
3. **Greedy**: scan left to right. If cell `i` is dark and not covered by an added bulb, add a bulb at `i+1` (lights `i..i+2`) and remember `newEnd = i+2`.

Why the greedy is correct: the leftmost dark cell must be covered by some new bulb, and a bulb at `i+1` reaches furthest right while covering it (exchange argument).

Pitfall: dark runs are **not independent**. A bulb may sit on a lit cell, so dark cells at 0 and 2 with 1 lit need just one bulb. A per-run `ceil(k/3)` formula would give 2.

## Complexity
- Time: O(n)
- Space: O(n)

## Run
```
dotnet run
```
`Program.cs` checks both examples and compares against a brute force on 3000 random small arrays.
