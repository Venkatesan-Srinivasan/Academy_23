namespace L15;

class Tree<T> where T : IComparable<T> {
   public void Visit (Action<T, int> act) => Root?.Visit (act, 0);
   public Node Root;

   public void AddBST(T value) {
      Root = AddBST (Root, value);//reccursive rutine
   }

   Node AddBST (Node node,T value) {
      if (node == null) return new (value);
      if (value.CompareTo (node.Value) < 0) node.Left = AddBST (node.Left, value);
      else node.Right = AddBST (node.Right, value);
      return node;
   }

   /*
    * Binary tree in repesentation of binary digits:
    *              1
    *           /     \
    *         10      11
    *        /  \     /  \            0=> left
    *      100  101 110  111          1=> right
    *      /      \
    *   1000     1001
    * */
   public void AddSH (T value) {
      int n = ++Count;
      string guide=Convert.ToString (n, 2); // convert to base 2 string
      Root = AddSH (Root, value, guide);
   }
   int Count;
   Node AddSH (Node node, T value, string guide) {
      if (node == null) return new (value);
      guide = guide[1..];
      //guide = guide[1..4] range from 1 to 3
      // guide = guide[..^2] range from 0 to length-2
      if (guide[0] == '0') node.Left = AddSH (node.Left, value, guide);
      else node.Right = AddSH (node.Right, value, guide);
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