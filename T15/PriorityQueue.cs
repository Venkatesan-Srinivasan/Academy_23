
namespace PriorityQueue;

class PriorityQueue<T> where T : IComparable<T> {
   public void Enqueue (T value) {
      mList.Add (value);
      SiftUp ();
   }
   public T Dequeue (){
      if (IsEmpty) throw new InvalidOperationException ("Queue is empty");
      T value = mList[0];
      int last = mList.Count - 1;
      mList[0] = mList[last];
      mList.RemoveAt (last);
      SiftDown ();
      return value;
   }
   public bool IsEmpty => mList.Count == 0;

   void SiftUp () {
      int child = mList.Count - 1;
      while (child > 0) {
         int parent = (child - 1) / 2;
         if (mList[child].CompareTo (mList[parent]) >= 0) break;
         (mList[parent], mList[child]) = (mList[child], mList[parent]);
         child = parent;
      }
   }

   void SiftDown () {
      int parent = 0, n = mList.Count;
      while (true) {
         int left = 2 * parent + 1, right = left + 1, smallest = parent;
         if (left < n && mList[left].CompareTo (mList[smallest]) < 0) smallest = left;
         if (right < n && mList[right].CompareTo (mList[smallest]) < 0) smallest = right;
         if (smallest == parent) break;
         (mList[parent], mList[smallest]) = (mList[smallest], mList[parent]);
         parent = smallest;
      }
   }
   List<T> mList = [];
}