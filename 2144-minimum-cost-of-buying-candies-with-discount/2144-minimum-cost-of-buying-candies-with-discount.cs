public class Solution {
    public int MinimumCost(int[] cost) {
        Array.Sort(cost);                    // sort ascending
        Array.Reverse(cost);                 // reverse to get descending

        int total = 0;

        for (int i = 0; i < cost.Length; i++) {
            if ((i + 1) % 3 == 0) {         // every 3rd item is free
                continue;                    // skip adding its cost
            }
            total += cost[i];
        }

        return total;
    }
}