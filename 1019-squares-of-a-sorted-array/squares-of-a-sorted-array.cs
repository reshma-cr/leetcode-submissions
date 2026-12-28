public class Solution {
    public int[] SortedSquares(int[] nums) {
        int n = nums.Length;
        int start = 0, end = n-1, index=n-1;
        int[] output = new int[n];
        while(start <= end)
        {
            int square1 = nums[start] * nums[start];
            int square2 = nums[end] * nums[end];
            if(square1 < square2)
            {
                output[index] = square2;
                end--;
            }
            else
            {
                output[index] = square1;
                start++;
            }
            index--;
        }
        return output;
    }
}