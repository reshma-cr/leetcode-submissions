public class Solution {
    public bool IsValidSudoku(char[][] board) {
        HashSet<int>[] rowSet = new HashSet<int>[9];
        HashSet<int>[] colSet = new HashSet<int>[9];
        HashSet<int>[] boxSet = new HashSet<int>[9];
        for(int k=0; k<9; k++)
        {
            rowSet[k] = new HashSet<int>();
            colSet[k] = new HashSet<int>();
            boxSet[k] = new HashSet<int>();
        }
        for(int i=0; i<board.Length; i++)
        {
            for(int j=0; j<board[i].Length; j++)
            {
                if(board[i][j] != '.')
                {
                    int num = board[i][j] - '0';
                    int boxIndex = (i/3)* 3 + (j/3);
                    if(!rowSet[i].Add(num) || !colSet[j].Add(num) || !boxSet[boxIndex].Add(num)){
                    return false;
                    }
                }
            }
        }
        return true;
    }
}