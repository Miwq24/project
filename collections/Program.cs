using System.Collections;
using System.Collections.Generic;
List<int> mylist = new List<int>();

for (int j = 5; j < 10; j++)
{
    mylist.Add(j * 3);
}

foreach (int items in mylist)
{
    Console.WriteLine(items);
}

Queue myQueue = new Queue();

// Inserting the elements into the Queue
myQueue.Enqueue("C#");
myQueue.Enqueue("PHP");
myQueue.Enqueue("Perl");
myQueue.Enqueue("Java");
myQueue.Enqueue("C");

// Displaying the count of elements
// contained in the Queue
Console.Write("Total number of elements present in the Queue are: ");

Console.WriteLine(myQueue.Count);

// Displaying the beginning element of Queue
Console.WriteLine("Beginning Item is: " + myQueue.Peek());

