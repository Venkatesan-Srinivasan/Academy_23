using System.IO;
using static System.Net.Mime.MediaTypeNames;
namespace L14;

class Program {
   static void Main (string[] args) {
      /*
      string str = "hello";
      foreach (var ch in str)
         Console.WriteLine ($"{ch} ");

      //foreach ~~ IEnumerable

      IEnumerable<char> enumerable = str;
      IEnumerator<char> enumerator = enumerable.GetEnumerator ();
      while (enumerator.MoveNext ())
         Console.WriteLine ($"{enumerator.Current}");
      foreach (var s in FileLines ("../../../../test.txt"))
         Console.WriteLine (s);
      */


      string[] FileLines (string fileName) {
         List<string> lines = [];
         string line = "";
         var stm = File.Open (fileName, FileMode.Open);
         var sr = new StreamReader (stm);
         for (; ; ) {
            int n = sr.Read ();
            //            int n = stm.ReadByte (); //streadreader on stream
            if (n == -1) break;
            if (n == '\r') continue;
            if (n == '\n') {
               lines.Add (line); line = ""; continue;
            }
            line += (char)n;
         }
         if (line != "") lines.Add (line);
         sr.Dispose ();
         stm.Dispose ();
         return lines.ToArray ();
      }
      //using Disposable

      int count = 0;

      IEnumerable<string> FileLines2 (string fileName) {
         List<string> lines = [];
         string line = "";
         using (var stm = File.Open (fileName, FileMode.Open))
         using (var sr = new StreamReader (stm)) {
            for (; ; ) {
               int n = sr.Read ();
               count++;
               if (n == -1) break;
               if (n == '\r') continue;
               // if (n == '\n') { lines.Add (line); line = ""; continue; }
               if (n == '\n') { yield return line; line = ""; continue; }  // multiple returns fn doesn't finish, caller will control. state
               line += (char)n;
            }
         }
         //if (line != "") lines.Add (line); //after last line word doesn't ccontains \n
         if (line != "") yield return line;
         //return [.. lines];
      }

      //      string word = FileLines2 ("../../../../Data/words.txt").First (a => a.Length >= 20);
      foreach (var s in FileLines2 ("../../../../Data/words.txt").Where (s => s.Length >= 20))
         Console.WriteLine (s);
      Console.WriteLine (FileLines2 ("../../../../Data/words.txt").Any ());
      Console.WriteLine (count);

      // Linq Operators Implementation
      int[] num = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
      string str = "hello";
      void Print<T> (IEnumerable<T> enble) {
         foreach (var each in enble)
            Console.Write ($"{each}_");
         Console.Write ("\n");
      }
      Print (num.Wheres (a => a % 2 == 0));
      Print (num.Selects (a => a * a));
      Print (num.Select (args => args * 4));
      Print (num.Takes (3));
      Print (num.Skips (3).Take (4));
      Print (num.SkipLasts (10));
      Print (num.SkipLasts (0));
      Console.WriteLine (num.Mins ());
      Print (str);
      Console.WriteLine ("This is Zip extension");
      int[] a = { 11, 12, 13, 14, 15, 16 };
      string[] b = { "eleven", "twelve", "thirteen", "forteen", "fifteen", "sixteen" };
      string c = "helloo";
      Print (a.Zip (b));
      Print (c.Zip (b));
      Console.WriteLine ("This is Merge Sort extension");
      int[] arr1 = { 10, 20, 30, 40, 50, 60, 70, 80, 90 };
      int[] arr2 = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
   }
}
static public class Extension {

   static public IEnumerable<T> Wheres<T> (this IEnumerable<T> enble, Func<T, bool> predicate) {
      foreach (var each in enble) if (predicate (each)) yield return each;
   }

   static public IEnumerable<O> Selects<I, O> (this IEnumerable<I> enble, Func<I, O> transform) {
      foreach (var each in enble) yield return transform (each);
   }

   static public T Mins<T> (this IEnumerable<T> enble) where T : IComparable<T> {
      T min = default!;
      bool first = true;
      foreach (var each in enble) {
         if (first) { min = each; first = false; } else if (each.CompareTo (min) < 0) min = each;
      }
      if (first) throw new Exception ("Sequence empty");
      return min;
   }
   static public IEnumerable<T> Takes<T> (this IEnumerable<T> enble, int count) {
      foreach (var each in enble) {
         if (--count < 0) break;
         yield return each;
      }
   }
   static public IEnumerable<T> Skips<T> (this IEnumerable<T> enble, int count) {
      foreach (var each in enble) {
         if (--count >= 0) continue;
         yield return each;
      }
   }
   //static public IEnumerable<T> SkipLasts<T> (this IEnumerable<T> enble, int count) {
   //   foreach (var each in enble.Take (enble.Count () - count))
   //      yield return each;
   //}
   static public IEnumerable<T> SkipLasts<T> (this IEnumerable<T> enble, int count) {
      var queue = new Queue<T> ();
      foreach (var each in enble) {
         queue.Enqueue (each);      //add all the elemnets to the queue
         if (queue.Count > count) yield return queue.Dequeue ();
         // when the queue exceeds the count, first elemets gets dequeued and returned, so that the last 'count' elements are skipped
      }
   }
   static public IEnumerable<(T, U)> Zips<T, U> (this IEnumerable<T> enble1, IEnumerable<U> enble2) {
      //get two enumerator and movenext
      var (enu1, enu2) = (enble1.GetEnumerator (), enble2.GetEnumerator ());
      var (nxt1, nxt2) = (enu1.MoveNext (), enu2.MoveNext ());
      while (nxt1 && nxt2) {
         // get both and return as tuple
         yield return (enu1.Current, enu2.Current);
         nxt1 = enu1.MoveNext (); nxt2 = enu2.MoveNext ();
      }
   }

   static public IEnumerable<T> MergeSorts<T> (this IEnumerable<T> enble1, IEnumerable<T> enble2) where T : IComparable {
      var (enu1, enu2) = (enble1.GetEnumerator (), enble2.GetEnumerator ());
      var (nxt1, nxt2) = (enu1.MoveNext (), enu2.MoveNext ());
      while (nxt1 || nxt2) {
         bool pickFirst = !nxt2 || (nxt1 && enu1.Current.CompareTo (enu2.Current) < 0);
         if (pickFirst) { yield return enu1.Current; nxt1 = enu2.MoveNext (); } else { yield return enu2.Current; nxt2 = enu2.MoveNext (); }
      }
   }

}

