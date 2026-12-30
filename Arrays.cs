using System;
using System.Collections;

namespace cs_Arrays{

    class Arrays{

        static Boolean BinarySearch(int[] inputArray, int item) {
            int min = 0;
            int max = inputArray.Length - 1;

            while (min <= max) {
                int mid = (min + max) / 2;
                if (item == inputArray[mid]) {
                    return true;
                } else if (item < inputArray[mid]) {
                    max = mid - 1;
                } else {
                    min = mid + 1;
                }
            }

            return false;
        }

        static int[] FindEvenNums(int[] arr1, int[] arr2) {
            ArrayList result = new ArrayList();

            foreach(int num in arr1) {
                if (num % 2 == 0) {
                    result.Add(num);
                }
            }

            foreach(int num in arr2) {
                if (num % 2 == 0) {
                    result.Add(num);
                }
            }

            return (int[])result.ToArray(typeof(int));
        }

       static Boolean LinearSearch(int[] input, int n) {
            foreach(int current in input) {
                if (n == current) {
                    return true;
                }
            }
            return false;
        }

        static int[] Reverse(int[] input) {
            int[] reversed = new int[input.Length];

            for (int i = 0; i < reversed.Length; i++) {
                reversed[i] = input[input.Length - i - 1];
            }
            return reversed;
        }

        static void ReverseInPlace(int[] input) {

            for (int i = 0; i < input.Length / 2; i++) {
                // Swap index(i) with index(input.Length - i - 1)
                Console.WriteLine($"Swapping index {i} with index {input.Length - i - 1}");
                int temp = input[i];
                Console.WriteLine($"temp = {temp}");
                Console.WriteLine($"input[{i}] = input[{input.Length - i - 1}] ({input[input.Length - i - 1]})");
                input[i] = input[input.Length - i - 1];
                Console.WriteLine($"input[{input.Length - i - 1}] = temp ({temp})");
                input[input.Length - i - 1] = temp;
            }
        }        

        static int[] ReverseInPlace2(int[] input) {
            int[] reversed = (int[])input.Clone();
            Array.Copy(input, reversed, input.Length);
            for (int i = 0; i < reversed.Length / 2; i++) {
                // Swap index(i) with index(input.Length - i - 1)
                Console.WriteLine($"Swapping index {i} with index {reversed.Length - i - 1}");
                int temp = reversed[i];
                Console.WriteLine($"temp = {temp}");
                Console.WriteLine($"input[{i}] = input[{reversed.Length - i - 1}] ({reversed[reversed.Length - i - 1]})");
                reversed[i] = reversed[reversed.Length - i - 1];
                Console.WriteLine($"input[{reversed.Length - i - 1}] = temp ({temp})");
                reversed[reversed.Length - i - 1] = temp;
            }
            return reversed;
        }      

        static void RotateArrayLeft(int[] input) {
            int temp = input[0];

            for (int i = 0; i < input.Length - 1; i++) {
                input[i] = input[i + 1];
            }
            // [2, 3, 4, 5, 6, 6]
            input[input.Length - 1] = temp;
        }

        static int[] RotateArrayLeft2(int[] input) {
            int temp = input[0];
            int[] ret = (int[])input.Clone();
            

            for (int i = 0; i < input.Length - 1; i++) {
                ret[i] = ret[i + 1];
            }
            // [2, 3, 4, 5, 6, 6]
            ret[input.Length - 1] = temp;
            return ret;
        }

        static void RotateArrayRight(int[] input) {

            int temp = input[input.Length - 1];

            for (int i = input.Length - 1; i > 0; i--) {
                input[i] = input[i - 1];
            }
            // [1, 1, 2, 3, 4, 5]
            input[0] = temp;
        }

        static int[] RotateArrayRight2(int[] input) {
            int[] ret = (int[])input.Clone();

            int temp = input[input.Length - 1];

            for (int i = input.Length - 1; i > 0; i--) {
                ret[i] = ret[i - 1];
            }
            // [1, 1, 2, 3, 4, 5]
            ret[0] = temp;
            return ret;
        }

        static void Arrays_02_01(){
            int[] arr = {1, 2, 3, 4, 5, 6 };
            Console.WriteLine("Linear Search for 4:");
            Console.WriteLine(LinearSearch(arr, 4));
            Console.WriteLine("Linear Search for 8:");  
            Console.WriteLine(LinearSearch(arr, 8));

            Console.WriteLine("Array Find for 3:");
            int item = Array.Find(arr, element => element == 3);
            Console.WriteLine(item);
            Console.WriteLine("Array FindAll for elements >= 5:");
            int[] items = Array.FindAll(arr, element => element >= 5);
            Array.ForEach(items, Console.WriteLine);
        }

        static void Arrays_02_02(){
            int[] arr = {1, 2, 3, 4, 5, 6 };
            Console.WriteLine("Binary Search for 5:");
            Console.WriteLine(BinarySearch(arr, 5));
        }

        static void Arrays_02_03(){
            int[] arr1 = {-8, 2, 3, -9, 11, -20};
            int[] arr2 = {0, -2, -9, -39, 39, 10, 7};

            Console.WriteLine("Find Even Numbers from both arrays:");
            int[] evenArr = FindEvenNums(arr1, arr2);
            Array.ForEach(evenArr, Console.WriteLine);
        }

        static void Arrays_02_04(){
            int[] arr = {1, 2, 3, 4, 5, 6 };
            int[] reversed = Reverse(arr);
            Console.WriteLine("Reversed Array:");
            Array.ForEach(reversed, Console.WriteLine);

            Console.WriteLine("Reversed Array In-Place:");
            arr = new int[] {1, 2, 3, 4, 5, 6, 7 };
            ReverseInPlace(arr);
            Array.ForEach(arr, Console.WriteLine);

            Console.WriteLine("Reversed Array using ReverseInPlace2 (functional programming):");
            arr = new int[] {1, 2, 3, 5, 8, 13};
            int[] reversedInPlace2 = ReverseInPlace2(arr);
            Console.WriteLine("For Comparison:");
            Console.WriteLine("   Original Array in arr: {" + string.Join(",", arr) + "}");
            Console.WriteLine($"   Same object (ReferenceEquals(arr, reversedInPlace2))? {ReferenceEquals(arr, reversedInPlace2)}");
            // Array.ForEach(reversedInPlace2, Console.WriteLine);
            Console.WriteLine("   {" + string.Join(", ", reversedInPlace2) + "}");
            Console.WriteLine("   Modified Array in ReverseInPlace2:");
            // Array.ForEach(reversedInPlace2, Console.WriteLine);
            Console.WriteLine("   {" + string.Join(", ", reversedInPlace2) + "}");
            Console.WriteLine("   Original Array remains unchanged:");
            // Array.ForEach(arr, Console.WriteLine);
            Console.WriteLine("   {" + string.Join(", ", arr) + "}");
            arr = (int[])reversedInPlace2.Clone();
            Console.WriteLine("   Array after assigning reversedInPlace2 to arr:");
            Console.WriteLine($"   Same object (ReferenceEquals(arr, reversedInPlace2))? {ReferenceEquals(arr, reversedInPlace2)}");
            // Array.ForEach(arr, Console.WriteLine);
            Console.WriteLine("   {" + string.Join(", ", arr) + "}");
            Console.WriteLine($"   Same values (arr.SequenceEqual(reversedInPlace2))? {arr.SequenceEqual(reversedInPlace2)}");
        }

        static void Arrays_02_05(){ 
            int[] arr = {1, 2, 3, 4, 5, 6 };
            Console.WriteLine("Rotate Array Left:");
            RotateArrayLeft(arr);
            Array.ForEach(arr, Console.WriteLine);

            Console.WriteLine("Rotate Array Right:");
            RotateArrayRight(arr);
            Array.ForEach(arr, Console.WriteLine);

            Console.WriteLine("Rotate Array Left functional:");
            arr = RotateArrayLeft2(arr);
            Array.ForEach(arr, Console.WriteLine);

            Console.WriteLine("Rotate Array Right functional:");
            arr = RotateArrayRight2(arr);
            Array.ForEach(arr, Console.WriteLine);
        }

        static void Main(string[] args){
            Console.WriteLine("Arrays Linear Search2.1");
            Arrays_02_01();

            Console.WriteLine("\n\nArrays Binary Search2.2");
            Arrays_02_02();

            Console.WriteLine("\n\nArrays Aggregate and Filter2.3");
            Arrays_02_03();

            Console.WriteLine("\n\nArrays Reverse 2.4");
            Arrays_02_04();

            Console.WriteLine("\n\nArrays Challenge");
            Arrays_02_05();
        } // end main

    } // class Arrays

} // namespace cs_Arrays
