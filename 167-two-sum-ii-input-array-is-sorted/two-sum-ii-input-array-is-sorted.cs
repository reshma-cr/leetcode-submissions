public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int start = 0, n = numbers.Length;
        int end = n-1;
        while(start < end)
        {
            if(numbers[start] + numbers[end] == target)
            {
                return new int[] {start+1, end+1};
            }
            else if(numbers[start] + numbers[end] > target)
            {
                end--;
            }
            else
            {
                start++;
            }
        }
        return Array.Empty<int>();
    }
}