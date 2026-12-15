public class Solution {
    public IList<IList<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> dict = new Dictionary<string, List<string>>();
        for(int i=0; i<strs.Length; i++)
        {
            int[] countArray = new int[26];
            foreach(char c in strs[i])
            {
                countArray[c - 'a']++;
            }
            string countString = String.Join(',', countArray);
            if(!dict.TryGetValue(countString, out List<string> tempList)){
                tempList = new List<string>();
                dict[countString] = tempList;
                
            }
            tempList.Add(strs[i]);
        }
        IList<IList<string>> output = new List<IList<string>>();
        foreach(var kv in dict)
        {
            output.Add(kv.Value);
        }
        return output;
    }
}