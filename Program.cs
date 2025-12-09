//LECT-9:
//NOTES:
//One dimensional array is also known as vectors in maths.
//Two diemensional array = matrices bolty hain.

//int[,] matrix =
//{
//    {1, 3, 4 },
//    {1, 5, 6 },
//    {5, 6, 6 }
//};


//1) 2D array representation:
//int[,] matrix=
//{
//    {1, 2, 3, 4, 5 },
//    {5, 6, 7, 8, 9 }
//};


//int[,] matrix =
//{
//    {1, 4 },
//    {4, 5 }
//};
//int a = matrix[1, 0];

//Console.WriteLine(a);
//2)Accessing the elements of multidimensional array:
//int[,] matrix =
//{
//    {1, 2, 3},
//    {5, 6, 7}
//};

//Console.WriteLine(matrix[0, 2]);
//int a = matrix[0, 0];
//int b = matrix[0, 1];
//int c = matrix[0, 2];


//int g = matrix[1, 0];
//int h = matrix[1, 1];
//int i = matrix[1, 2];



//int[,] meme =
//{
//    {1, 4, 5 },
//    {2, 4, 5 }
//};
//for (int i = 0; i< meme.GetLength(0); i++)
//{
//    for(int j = 0; j <meme.GetLength(1); j++)
//    {
//        Console.Write(" " + meme[i, j]);
//    }
//}
//3)Printing matrices:
//int[,] matrix =
//{
//    {1, 2, 3},
//    {5, 6, 7}
//};

//for(int i = 0; i< matrix.GetLength(0); i++)
//{
//    for(int j = 0; j< matrix.GetLength(1); j++)
//    {
//        Console.Write(" " +matrix[i, j]);
//    }
//    Console.WriteLine();
//}

//Console.WriteLine("Enter a value for no. of rows: ");
//int userRows = int.Parse(Console.ReadLine());

//Console.WriteLine("Enter a value for no. of columns: ");
//int userCols = int.Parse(Console.ReadLine());

//int [,] matrix = new int[userRows, userCols];

//for (int i = 0; i <userRows; i++)
//{
//    for(int j = 0; j <userCols; j++)
//    {
//        Console.Write("Enter the value for each element, one by one, matrix({0}, {1})", i,j);
//        matrix[i, j] = int.Parse(Console.ReadLine());
//    }
//}

//for(int i = 0; i <userRows; i++)
//{
//    for(int j = 0; j < userCols; j++)
//    {
//        Console.Write(" " + matrix[i, j]);
//    }
//    Console.WriteLine();
//}


//4)
//taking row and column number from user:
//Console.Write("Enter the number of the rows: ");
//int rows = int.Parse(Console.ReadLine());
//Console.Write("Enter the number of the columns: ");
//int cols = int.Parse(Console.ReadLine());

//allocating array on heap without elements:
//int[,] matrix = new int[rows, cols];

//taking elemts from user for each cell:
//Console.WriteLine("Enter the cells of the matrix:");
//for (int row = 0; row < rows; row++)
//{
//    for (int col = 0; col < cols; col++)
//    {
//        Console.Write("matrix[{0},{1}] = ", row, col);
//        matrix[row, col] = int.Parse(Console.ReadLine());
//    }
//}

//dabba shape display:
//for (int row = 0; row < matrix.GetLength(0); row++)
//{
//    for (int col = 0; col < matrix.GetLength(1); col++)
//    {
//        Console.Write(" " + matrix[row, col]);
//    }
//    Console.WriteLine();
//}




//5) best platform:
//int[,] matrix = {
//{ 0, 2, 4, 0, 9, 5 },
//{ 7, 1, 3, 3, 2, 1 },
//{ 1, 3, 9, 8, 5, 6 },
//{ 4, 6, 7, 9, 1, 0 }
//};
//Find the maximal sum platform of size 2 x 2
//long bestSum = long.MinValue;
//int bestRow = 0;
//int bestCol = 0;
//for (int row = 0; row < matrix.GetLength(0) - 1; row++)
//{
//    for (int col = 0; col < matrix.GetLength(1) - 1; col++)
//    {
//        long sum = matrix[row, col] + matrix[row, col + 1] + matrix[row + 1, col] + matrix[row + 1, col + 1];
//        if (sum > bestSum)
//        {
//            bestSum = sum;
//            bestRow = row;
//            bestCol = col;
//        }
//    }
//}
// Print the result
//Console.WriteLine("The best platform is:");
//Console.WriteLine(" {0} {1}", matrix[bestRow, bestCol],
//matrix[bestRow, bestCol + 1]);
//Console.WriteLine(" {0} {1}", matrix[bestRow + 1, bestCol],
//matrix[bestRow + 1, bestCol + 1]);
//Console.WriteLine("The maximal sum is: {0}", bestSum);


//6) practice similar for worst platform also:


////////////////////==============LECT-10-PPT==========================//////////////////////////

//1) simply declaring a Jagged arrays:
//int[][] jaggedArray = new int[2][];
//jaggedArray[0] = new int[3];
//jaggedArray[1] = new int[5];

//2)filling a jagged array all at once:
//int[][] myjagged =
//{
//    new int[] {1, 2, 3 },
//    new int[]{4, 5, 6, 7, 8},
//    new int[]{6, 7}
//};



//3) NOW FULL CODE: DECLARING, INITIALIZING AND DISPLAYING:

//int[][] jagg = new int[3][];

//jagg[0] = new int[2] { 1, 2 };
//jagg[1] = new int[3] { 1, 2, 3 };
//jagg[2] = new int[5] { 1, 2, 3, 4, 5 };

//for (int i = 0; i < jagg.Length; i++)
//{
//    Console.Write("Element[{0}]:", i);
//    for (int j = 0; j < jagg[i].Length; j++)
//    {
//        Console.Write(jagg[i][j]);
//    }
//    Console.WriteLine();
//}


//using System;

//string[][] jagg = new string[2][];

//jagg[0] = new string[3] { "komal", "sohi", "ashi" };
//jagg[1] = new string[2] { "yoo", "muuu"};

//for(int i = 0; i<jagg.Length; i++)
//{
//    Console.Write("Element({0}):", i);
//    for(int j = 0; j < jagg[i].Length; j++)
//    {
//        Console.WriteLine(jagg[i][j]);
//    }
//    Console.WriteLine();
//}


///just like above ab likhungi but string mei:


//string[][] Members = new string[4][]{
//              new string[3]{"Google", "Google", "Google" },
//              new string[5]{ "Google", "Google", "Google", "Google","Google"},
//              new string[6]{"Yomi", "John", "Sandra", "Alex", "Tim", "Shaun"},
//              new string[7]{"Teena", "Mathew", "Arnold", "Stallone", "Goddy", "Samson", "Linda"},
//                };

//for (int i = 0; i < Members.Length; i++)
//{
//    System.Console.Write("Name List ({0}): ", i);

//    for (int j = 0; j < Members[i].Length; j++)
//    {
//        System.Console.Write(Members[i][j] + "\t");
//    }
//    System.Console.WriteLine();
//}



//IN above code, notice that we have used i in the negth bcz ek element k ander ki length ki bat ho rhi.

//4)Same as above for strings jagged array:


//string[][] jaggy =
//{
//    new string [2] { "komal","sohi"},
//    new string [3] {"aaaa", "rrrrrrrrrr", "eeee"}
//};
//for (int i = 0; i < jaggy.Length; i++)
//{
//    Console.Write("Name List ({0}): ", i);
//    {
//        for (int j = 0; j < jaggy[i].Length; j++)
//        {
//            Console.Write(jaggy[i][j] + "  ");
//        }
//        Console.WriteLine();
//    }

//}

////////////////////==============LECT-11-PPT==========================//////////////////////////
///isme mei srf wo wale yaha pe kr rhi hu jisme methods etc sikhaye hain, we have GUI in lect-11 but wo mei har ek chez k liye new project banawon gi.
///
//1) Methods:
//public class Program
//{
//    static int MaxValue(int[] intArray)
//    {
//        int maxVal = intArray[0];
//        for (int i = 1; i < intArray.Length; i++)
//        {
//            if (intArray[i] > maxVal)
//                maxVal = intArray[i];
//        }

//        return maxVal;
//    }


//    public static void Main()
//    {

//        int[] myArray = { 1, 8, 3, 6, 2, 5, 9, 3, 0, 2 };
//        int maxVal = MaxValue(myArray);
//        Console.WriteLine("The maximum value in myArray is {0}", maxVal);
//        Console.ReadKey();


//    }
//}

//2)Calling a function through class objects:
//class Program
//{
//    void show()
//    {
//        Console.Write("Hi! bro");
//    }
//    static void Main(string [] args)
//    {
//        Program P = new Program();
//        P.show();
//    }
//}



//3) Method overloading:
//using System.ComponentModel;

///isme mei srf wo wale yaha pe kr rhi hu jisme methods etc sikhaye hain, we have GUI in lect-11 but wo mei har ek chez k liye new project banawon gi.
///
//public class Program
//{
//    int Square(int a, int b)
//    {
//        return a * b;
//    }

//    double Square(double a, double b)
//    {
//        return a * b;
//    }

//    float Square(float a, float b)
//    {
//        return a * b;
//    }


//    public static void Main()
//    {


//        Program a = new Program();

//        System.Console.WriteLine(" Square method called for integer parameters :" + a.Square(10, 100));
//        System.Console.WriteLine(" Square method called for float parameters :" + a.Square(10.2, 10.5));
//        System.Console.WriteLine(" Square method called for double parameters :" + a.Square(5E2, 2E10));

//    }
//}


//double literals use E/e by default, so 5E2 and 2E10 are double values.
//float can also use it, but you must add the F suffix to make the literal a float, for example: float f = 5E2F; or float f = 5e2F;
//decimal does not support E/e notation directly; decimal d = 5E2m; is not valid.You must write the full number or 
//    convert from another type, for example: decimal d = 500m; or decimal d = (decimal)5E2;
//FLOAT VS DOUBLE VS DECIMAL:
//float: 32 - bit, about 6–7 decimal digits of precision; good for large ranges where small rounding errors are acceptable (graphics, simple physics).​
//double: 64 - bit, about 15–16 decimal digits;
//default choice for most real‑number calculations because it balances range, precision, and speed.​
//decimal: 128 - bit, about 28–29 decimal digits; much more precise for base‑10 numbers and usually used for money/financial calculations 
//where rounding must be exact, but it is slower and has a smaller range than double

//Rest of the lect-11 ans more are in different projects since it is GUI.