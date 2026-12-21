public class Solution {
    public bool IsPalindrome(string s) {
        int n = s.Length;
        int start = 0, end = n-1;
        
        while(start < end)
        {
            if(char.IsLetterOrDigit(s[start]) && char.IsLetterOrDigit(s[end]))
            {
                if(char.ToLower(s[start]) == char.ToLower(s[end]))
                {
                    start++;
                    end--;
                }
                else
                {
                    return false;
                }
            }
            else if(!char.IsLetterOrDigit(s[start]) && char.IsLetterOrDigit(s[end]))
            {
                start++;
            }
            else if(char.IsLetterOrDigit(s[start]) && !char.IsLetterOrDigit(s[end]))
            {
                end--;
            }
            else
            {
                start++;
                end--;
            }
        }
        return true;
    }
}