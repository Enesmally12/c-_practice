using csharpPractice;


// int [] height = {1, 8, 6, 2, 5, 4, 8, 3, 7};

// int max = maxArea.FindMaxArea(height);

// Console.WriteLine(max);



// int [] numbers = {1,31,3,4,2,5};

// Console.WriteLine(SecondLargest.FirstSecond([6,31,3,4,2,5]));

// printing elements in the array


// foreach (int num in numbers)
// {
//     Console.WriteLine(num);
// }

//Sum of all the numbers in array ABOVE 10

// int total=0; 


// foreach(int number in  numbers)
// {
//     if(number>10)
//     {
//         Console.WriteLine($"Sum = {total+=number}");
//     }
// }

// Sorting in array 

// numbers.Sort();

// foreach(int number in numbers)
// {
//     Console.WriteLine(number);
// }

//using array.Find

// int even = Array.Find(numbers, n=>n%2==0);

// Console.WriteLine(even);

// Console.WriteLine("----------");
// int [] results = Array.FindAll(numbers, n=>n%2==0);

// foreach(int result in results)
// {
//     Console.WriteLine(result);
// }

// Creating and working with multi-dimensional array

// int [,] sales =

// {
//     {12, 32, 36},
//     {92,43,23},
//     {64, 21, 65}

// };
// Console.WriteLine(sales[1,2]);

// // looping through the 2D array

// for(int row = 0; row<sales.GetLength(0); row++)
// {
//     for(int col = 0; col<sales.GetLength(1); col++)
//     {
//         Console.WriteLine(sales[row,col] + " ");
//     }
// }

// Adding the elements in the 2D array

// int sum = 0;

// for(int row = 0; row<sales.GetLength(0); row++)
// {
//     for(int col = 0; col<sales.GetLength(1); col++)
//     {
//         sum+= sales[row,col];
//     }

//     Console.WriteLine(sum);
// }

//finding the maximum IN 2D array 

// int max = sales[0,0];

// for(int row= 0; row<sales.GetLength(0); row++)
// {
//     for(int col = 0; col<sales.GetLength(1); col++)
//     {
//         if(sales[row,col] > max)
//         {
//             max = sales[row,col];
//         }
//     }
// }

// Console.WriteLine(max);

//******//

// Working with strings 


// // Console.WriteLine(name.Length);

// // looping through a string 

// for(int i=0; i<name.Length; i++)
// {
//     Console.WriteLine(name[i]);
// }

String name  = "Deinma";

 string result = "";

 for(int i = 0; i< name.Length; i++ )

{
    if(name.Contains("e"))
    {
        result += name[i];
    }
    else
    {
        result = "E not found.";
    }
}

Console.WriteLine(result);