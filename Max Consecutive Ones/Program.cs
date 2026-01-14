class program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(MaxCount(new int[]{1,0,1,1,0,0,0,1,1,1,1 })); //output 4
        Console.WriteLine(MaxCount(new int[] { 1,1,1, 0, 1, 1,1,1,1,1, 0, 0, 0, 1, 1})); //output 3
    }
    public static int MaxCount(int[] nums)
    {
        int maxcount = 0;
        int currentCount = 0;
        for (int i = 0; i < nums.Length; i++)
        {
            if(nums[i]==1)
            {
                currentCount++;
                if(currentCount > maxcount)
                {
                    maxcount = currentCount;
                }
              
                //maxcount=Math.Max(maxcount, currentCount);
            }
            else
            {
                currentCount = 0;
            }

        }
        

        return maxcount;
    }
}