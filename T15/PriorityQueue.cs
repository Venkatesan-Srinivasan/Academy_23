using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace PriorityQueue;

class PriorityQueue<T> where T : IComparable<T> {
   public void Enqueue (T value) {
      lst.Add (value);
      Process ();
      mCount++;
   }
   public T Dequeue () {
      if (IsEmpty) throw new Exception ("Something");
      T value = lst.First ();
      lst.Remove (lst[0]);
      Process ();
      mCount--;
      return value;
   }
   public bool IsEmpty => mCount == 0;

   public void Process () {

   }
   List<T> lst = [];
   int mCount;

}