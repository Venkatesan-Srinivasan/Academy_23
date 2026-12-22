
namespace PriorityQueue;

class Program {
   static void Main (string[] args) {
      var pqI = new PriorityQueue<int> ();
      pqI.Enqueue (5);
      pqI.Enqueue (1);
      pqI.Enqueue (10);
      pqI.Enqueue (2);
      pqI.Enqueue (0);
      pqI.Enqueue (3);
      pqI.Enqueue (6);
      Console.WriteLine (pqI.Dequeue ());
      Console.WriteLine (pqI.Dequeue ());
      Console.WriteLine (pqI.Dequeue ());
      Console.WriteLine (pqI.Dequeue ());
      Console.WriteLine (pqI.Dequeue ());
      Console.WriteLine (pqI.Dequeue ());
      Console.WriteLine (pqI.Dequeue ());
   }
}
