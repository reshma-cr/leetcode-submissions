public class Solution {
    public IList<IList<int>> FourSum(int[] nums, int target) {
        IList<IList<int>> output = new List<IList<int>>();
        Array.Sort(nums);
        int n = nums.Length;
        for(int i=0; i<n; i++)
        {
            if(i>0 && nums[i] == nums[i-1]) continue;
            for(int j=i+1; j<n; j++)
            {
                if(j != (i+1) && nums[j] == nums[j-1]) continue;
                int k=j+1, l=n-1;
                while(k<l)
                {
                    long sum = (long)nums[i] + nums[j] + nums[k] + nums[l];
                    if(sum == target)
                    {
                        var tempList = new List<int>{nums[i], nums[j], nums[k], nums[l]};
                        output.Add(tempList);
                        k++;
                        l--;

                        while(k<l && nums[k] == nums[k-1]) k++;
                        while(k<l && nums[l] == nums[l+1]) l--;
                    }
                    else if(sum < target) k++;
                    else l--;
                }
            }
        }
        return output;
    }
}