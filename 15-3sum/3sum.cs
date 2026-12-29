public class Solution {
    public IList<IList<int>> ThreeSum(int[] nums) {
        IList<IList<int>> output = new List<IList<int>>();
        HashSet<string> strSet = new HashSet<string>();
        int n=nums.Length;
        for(int i=0; i<n; i++)
        {
            HashSet<int> set = new HashSet<int>();
            for(int j=i+1; j<n; j++)
            {
                int numK = -(nums[i] + nums[j]);
                if(set.Contains(numK))
                {
                    var tempList = new List<int>{nums[i], nums[j], numK};
                    tempList.Sort();
                    string tempStr = String.Join(',', tempList);
                    if(!strSet.Contains(tempStr)){
                        strSet.Add(tempStr);
                        output.Add(tempList);
                    }
                }
                set.Add(nums[j]);
            }
        }
        return output;
    }
}