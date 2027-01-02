public class Solution {
    public IList<IList<int>> FourSum(int[] nums, int target) {
        IList<IList<int>> output = new List<IList<int>>();
        HashSet<string> strSet = new HashSet<string>();
        int n = nums.Length;
        for(int i=0; i<n; i++)
        {
            for(int j=i+1; j<n; j++)
            {
                HashSet<long> set = new HashSet<long>();
                for(int k=j+1; k<n; k++)
                {
                    long num = target - ((long)nums[i] + nums[j] + nums[k]);
                    if(set.Contains(num))
                    {
                        var tempList = new List<int>{nums[i], nums[j], nums[k], (int)num};
                        tempList.Sort();
                        string tempStr = String.Join(",", tempList);
                        if(!strSet.Contains(tempStr)){
                            output.Add(tempList);
                            strSet.Add(tempStr);
                        }
                    }
                    set.Add(nums[k]);
                }
            }
        }
        return output;
    }
}