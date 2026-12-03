namespace csharpPractice;

public class RemoveDuplicate
{
    public static int removeDuplicate(int [] numbers)
    {
        if(numbers.Length == 0)
        {
            return 0;
        }
        int i = 0;

        for(int j=1; j<numbers.Length; j++)
        {
            if(numbers[j] != numbers[i])
            {
                i++;

                numbers[i] = numbers[j]; 
            }
        }

        return i+1;
    }
}