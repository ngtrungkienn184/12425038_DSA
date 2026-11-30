using System;

namespace SelectionSortDemo
{
    public class Solution
    {
        public int[] SortArray(int[] nums)
        {
            if (nums == null || nums.Length <= 1)
            {
                return nums;
            }

            int n = nums.Length;

            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < n; j++)
                {
                    if (nums[j] < nums[minIndex])
                    {
                        minIndex = j;
                    }
                }

                if (minIndex != i)
                {
                    int temp = nums[i];
                    nums[i] = nums[minIndex];
                    nums[minIndex] = temp;
                }
            }

            return nums;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Solution solver = new Solution();
            int[] nums = { 64, 25, 12, 22, 11 };

            Console.WriteLine("Input : [" + string.Join(", ", nums) + "]");
            int[] sorted = solver.SortArray(nums);
            Console.WriteLine("Output: [" + string.Join(", ", sorted) + "]");
        }
    }
}