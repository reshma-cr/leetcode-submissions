public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> dict = new Dictionary<int, int>();
        foreach(int num in nums)
        {
            dict[num] = dict.GetValueOrDefault(num, 0)+1;
        }
        int n=nums.Length;
        List<int>[] buckets = new List<int>[n+1];
        foreach(var kv in dict)
        {
            if(buckets[kv.Value] == null){
                buckets[kv.Value] = new List<int>();
            }
            buckets[kv.Value].Add(kv.Key);
        }
        int[] result = new int[k];
        int index = 0;
        for(int i=buckets.Length-1; i>=1; i--){
            if(buckets[i] != null)
            {
                foreach(int num in buckets[i])
                {
                    result[index] = num;
                    index++;
                    if(index == k)
                    {
                        return result;
                    }
                }
            }
        }
        return result;
    }
}