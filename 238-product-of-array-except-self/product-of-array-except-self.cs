public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int n = nums.Length;
        int[] output = new int[n];
        int prefix = 1;
        output[0] = 1;
        for(int i=1; i<n; i++)
        {
            prefix *= nums[i-1]; 
            output[i] = prefix;
        }
        int suffix = 1;
        for(int i=n-2; i>=0; i--)
        {
            suffix *= nums[i+1];
            output[i] = output[i] * suffix;
        }
        return output;
    }
}