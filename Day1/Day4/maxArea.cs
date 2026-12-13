// namespace csharpPractice;

// public class MaxArea
// {
//     public static int FindMaxArea(int [] heights)
//     {
//         int right = heights.Length-1;
//         int left = 0;

//        while(left < right)
//        {
//             int width = right - left;
//             int height = Math.Min(heights[right], heights[left]);

//             int area = width * height;

//             int maxArea = 0;

//             if(area > maxArea)
//             {
//                 maxArea = area;
//             }

//             if(height[left] < height[right])
//             {
//                 left++;
//             }
//             else
//             {
//                 right++;
//             }
//        }

//         return maxArea;
        
    

//     }
// }