public class Solution {
    public int ThreeSumClosest(int[] nums, int target) {
        Array.Sort(nums);
        int n = nums.Length;
        int closestSum = nums[0] + nums[1] + nums[2]; 
        for(int i=0; i<n; i++)
        {
            int j=i+1, k=n-1;
            while(j<k)
            {
                int currSum = nums[i] + nums[j] + nums[k];
                if(Math.Abs(target - currSum) < Math.Abs(target - closestSum)){
                    closestSum = currSum;
                }
                if(currSum > target){
                    k--;
                }
                else if(currSum < target){
                    j++;
                }
                else{
                    return currSum;
                }
            }
        }
        return closestSum;
    }
}