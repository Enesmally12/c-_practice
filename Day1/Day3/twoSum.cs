using System.IO.Pipelines;

namespace csharpPractice.Day1;

public class TwoSum
{
    public static int [] TwoSum(int[] nums, int target)
    {
        int [] result = { };
        Dictionary<int, int> numbers = new Dictionary<int, int>();

        for(int i = 0; i<nums.Length; i++)
        {
            int difference = target - nums[i];

        if (numbers.ContainsKey(difference))
        {

            result = new int[] { numbers[difference], i };        
            
        }
            
            numbers[nums[i]] = i;

        }
            return result;

    }

}