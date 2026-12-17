public class Solution {
    public int LongestConsecutive(int[] nums) {
        HashSet<int> set = new HashSet<int>(nums);
        int longestSequence = 0;
        foreach(int num in set)
        {
            if(!set.Contains(num - 1))
            {
                int currentNum = num;
                int currentSequence = 1;
                while(set.Contains(currentNum + 1))
                {
                    currentNum++;
                    currentSequence++;
                }
                longestSequence = Math.Max(longestSequence, currentSequence);
            }
        }
        return longestSequence;

    }
}