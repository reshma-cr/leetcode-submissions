public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int n = nums.Length;
        int[] result = new int[n];
        int product = 1, zeroCount = 0;
        foreach(int num in nums)
        {
            if(num != 0)
            {
                product *= num;
            }
            else
            {
                zeroCount++;
            }
        }
        if(zeroCount > 1){
            return new int[n];
        }
        for(int i=0; i<n; i++)
        {
            if(zeroCount > 0)
            {
                result[i] = (nums[i] == 0) ? product : 0;
            }
            else
            {
                result[i] = product / nums[i];
            }
        }
        return result;
    }
}