public class Solution
{
    public int MaximumLength(int[] nums)
    {
        Dictionary<long, int> freq = new Dictionary<long, int>();

        foreach (int num in nums)
        {
            if (freq.ContainsKey(num))
                freq[num]++;
            else
                freq[num] = 1;
        }


        int ans = 1;


        foreach (var item in freq)
        {
            long x = item.Key;


            // Special case for 1
            if (x == 1)
            {
                int count = freq[x];

                if (count % 2 == 0)
                    count--;

                ans = Math.Max(ans, count);

                continue;
            }


            int len = 0;


            while (freq.ContainsKey(x) && freq[x] >= 2)
            {
                long next = x * x;


                // If next power doesn't exist,
                // stop here
                if (!freq.ContainsKey(next))
                    break;


                len++;

                x = next;
            }


            ans = Math.Max(ans, len * 2 + 1);
        }


        return ans;
    }
}