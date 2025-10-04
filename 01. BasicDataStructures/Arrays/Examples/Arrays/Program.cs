int[] numbers; // Declaration

int arraySize = 5; //Size of the array

numbers = new int[arraySize]; // Instantiation

for (int i = 0; i < arraySize; i++) //inserting values in the array
{
    numbers[i] = i + 1;
    Console.WriteLine($"Element at index {i}: {numbers[i]}");
}

Console.ReadLine();