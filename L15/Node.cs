namespace L15;

class Tree<T> where T : IComparable<T> {
   public void Visit (Action<T, int> act) => Root?.Visit (act, 0);
   public Node Root;

   public void Add(T value) {
      Root = Add (Root, value);//reccursive rutine
   }

   Node Add (Node node,T value) {
      if (node == null) return new (value);
      if (value.CompareTo (node.Value) < 0) node.Left = Add (node.Left, value);
      else node.Right = Add (node.Right, value);
      return node;
   }

   public class Node {
      public Node (T value) => Value = value;
      public T Value;
      public Node Left;
      public Node Right;
      public void Visit (Action<T, int> act, int level) {
         Left?.Visit (act, level + 1);
         act (Value, level);
         Right?.Visit (act, level + 1);
      }

      public int Height {
         get {
            int h1 = Left?.Height ?? 0;
            int h2 = Right?.Height ?? 0;
            return Math.Max (h1, h2) + 1;
         }
      }
   }
}