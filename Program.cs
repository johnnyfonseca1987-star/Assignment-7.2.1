// Implement merge sort on an unsorted array of numbers. Take the array input from user.

// Merge Sort Implementation in C#
using System;

Console.Write("Enter the number of elements: ");
int size = Convert.ToInt32(Console.ReadLine());

// Create an array to hold the numbers
int[] numbers = new int[size];

// Take input from the user
Console.WriteLine("Enter the numbers:");

// Loop to read the numbers from user input
for (int i = 0; i < size; i++)
{
    // Prompt the user for each element
    Console.Write("Element " + i + ": ");
    // Read the input and convert it to an integer
    numbers[i] = Convert.ToInt32(Console.ReadLine());
}

// Display the unsorted array
Console.WriteLine("\nUnsorted Array:");

// Loop to print each number in the unsorted array
foreach (int number in numbers)
{
    // Print the number followed by a space
    Console.Write(number + " ");
}

// Call the MergeSort function to sort the array
MergeSort(numbers, 0, numbers.Length - 1);

// Display the sorted array
Console.WriteLine("\n\nSorted Array:");

// Loop to print each number in the sorted array
foreach (int number in numbers)
{
    // Print the number followed by a space
    Console.Write(number + " ");
}

// Function to perform merge sort on the array
static void MergeSort(int[] numbers, int left, int right)
{
    // Check if the left index is less than the right index
    if (left < right)
    {
        // Calculate the middle index of the array
        int middle = (left + right) / 2;

        // Recursively call MergeSort on the left half of the array
        MergeSort(numbers, left, middle);

        // Recursively call MergeSort on the right half of the array
        MergeSort(numbers, middle + 1, right);

        // Merge the two sorted halves
        Merge(numbers, left, middle, right);
    }
}

// Function to merge two sorted halves of the array
static void Merge(int[] numbers, int left, int middle, int right)
{
    // Calculate the sizes of the two subarrays to be merged
    int leftSize = middle - left + 1;
    // Calculate the size of the right subarray
    int rightSize = right - middle;
    // Create temporary arrays to hold the left and right subarrays
    int[] leftArray = new int[leftSize];
    // Create temporary array for the right subarray
    int[] rightArray = new int[rightSize];

    // Copy data to temporary arrays
    for (int i = 0; i < leftSize; i++)
    {
        // Copy each element from the left subarray to the temporary left array
        leftArray[i] = numbers[left + i];
    }
    // Copy each element from the right subarray to the temporary right array
    for (int i = 0; i < rightSize; i++)
    {
        // Copy each element from the right subarray to the temporary right array
        rightArray[i] = numbers[middle + 1 + i];
    }
    // Initialize indices for left, right, and merged subarrays
    int leftIndex = 0;
    int rightIndex = 0;
    int currentIndex = left;

    // Merge the temporary arrays back into the original array
    while (leftIndex < leftSize && rightIndex < rightSize)
    {
        // Compare elements from left and right arrays and place the smaller one into the original array
        if (leftArray[leftIndex] <= rightArray[rightIndex])
        {
            // Place the element from the left array into the original array
            numbers[currentIndex] = leftArray[leftIndex];
            leftIndex++;
        }
        else
        {
            // Place the element from the right array into the original array
            numbers[currentIndex] = rightArray[rightIndex];
            rightIndex++;
        }
        // Move to the next index in the original array
        currentIndex++;
    }
    // Copy any remaining elements from the left array, if any
    while (leftIndex < leftSize)
    {
        // Place the remaining elements from the left array into the original array
        numbers[currentIndex] = leftArray[leftIndex];

        leftIndex++;
        currentIndex++;
    }
    // Copy any remaining elements from the right array, if any
    while (rightIndex < rightSize)
    {
        // Place the remaining elements from the right array into the original array
        numbers[currentIndex] = rightArray[rightIndex];
        // Move to the next index in the right array
        rightIndex++;
        currentIndex++;
    }
}