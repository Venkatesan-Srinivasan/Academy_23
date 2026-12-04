namespace L15;
/*
 *       12
 *       |
 *   --------------
 *   |            |
 *   5            35
 *   |
 *--------
 *|      |
 *3      17
 *

   */

//[3]
//class Node<T> {
//   public Node (T value) => Value = value;
//   public T Value;
//   public Node<T> Left;
//   public Node<T> Right;

//   // FUNCTION TO PRINT THE VALUE POF EACG NIDE:
//   // visitor pattern: specfic pattern to see/ visit every elemet in the datastructure

//   // call the function by pasing the node itself and the level of the node in the tree

//   /* [1]
//   public void Visit (Action<T, int> act) {
//      // preorder travesal: root to child
//      // act (Value,Height);
//      if (Left != null) Left.Visit (act);

//      //Inorder traversal: left child to root to right child : Binaty tree
//      //act (Value, Height);
//      if (Right != null) Right.Visit (act);

//      // Post order traversal: left child to right child to root
//      //act (Value, Height);
//   }
//  [1]*/
//   public void Visit (Action<T, int> act, int level) {
//      /* [2] // null check for left child, if not null then call visit on left child and increase level by 1
//      if (Left != null) Left.Visit (act, level + 1);
//      act (Value, level);
//      if (Right != null) Right.Visit (act, level + 1);
//      [2]*/
//      Left?.Visit (act, level + 1);
//      Right?.Visit (act, level + 1);
//      act (Value, level);


//   }

//   /* [1]
//   // depth of each node: distance from the root :  0,1,2 level
//   // height of the node: distance below that node extends to leaf node: 2,1,0
//   public int Height {
//      get {
//         int h1 = Left == null ? 0 : Left.Height;
//         int h2 = Right == null ? 0 : Right.Height;
//         return Math.Max (h1, h2) + 1;
//      }
//   }
//   [1] */
//   public int Height {
//      get {
//         //replace Left==null => Left?.Height append the propert by .
//         /*
//          * int h1?=Left?.Height;
//          * int h2?=Right?.Height;
//          * return Math.Max (h1.GetValueDefault(), h2.GetValueDefault()) + 1;
//          */
//         // null conditional operator: if left is not null then get the height of left node otherwise return 0
//         // if expression on the left is null , return expression in the right
//         int h1 = Left?.Height ?? 0;
//         int h2 = Right?.Height ?? 0;
//         return Math.Max (h1, h2) + 1;
//      }
//   }
//} [3]

class Tree<T> where T : IComparable<T> {
   public void Visit (Action<T, int> act) => Root?.Visit (act, 0);
   public Node Root;

   //RULE 1- root: left is less and right is more
   /*[1]
   public void Add (T value) {
      if (Root == null) { Root = new (value); return; }
      if (value.CompareTo (Root.Value) < 0) {
         if (Root.Left == null) { Root.Left = new Node (value); return; }
         if (value.CompareTo (Root.Left.Value )< 0) {

         }
      }
   }[1]*/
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