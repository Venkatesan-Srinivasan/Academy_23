namespace PriorityQueue;

// List to have all the elemnts
// Enqueue element at the last in the list. Process:
// Dequeue elemnt at the first in the list. Process:
// IsEmpty check for the elements in the list.
// Process: Whether Enqueue: Sort the list
//          Whether Dequeue: Sort the list


class Program {
   static void Main (string[] args) {
      var pqI = new PriorityQueue<int> ();
      pqI.Enqueue (5);
      pqI.Enqueue (1);
      Console.WriteLine (pqI.Dequeue ());
      Console.WriteLine (pqI.Dequeue ());
   }
}
