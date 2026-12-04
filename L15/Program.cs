namespace L15;

class Program {
   static void Main (string[] args) {
      Console.WriteLine ("Hello, World!");
      //Node<int> root = new (12);
      Tree<int> tree = new ();
      /*[1] 
   var root = tree.Root = new (12);
   root.Left = new (5);
   root.Right = new (35);
   root.Left.Left = new (3);
   root.Left.Right = new (17);
   [1] */
      //root.Visit (Print, 0); // root is at level 0
      tree.Add (12);
      tree.Add (5);
      tree.Add (17);
      tree.Visit (Print);
   }

   static void Print (int n, int level) => Console.WriteLine (new string (' ', level * 3) + n);
}
/*
 * Syntax an dsemantic tree:
 * syntax tree: a tree representation of the syntactic structure of source code written in a programming language.
 * 1. pascal intrepreter
 * 2.pascal compiler
 *
 * Tree data structure: central of CS
 * Graph theory: study of graphs, which are mathematical structures used to model pairwise relations between objects.
 *
 * Graph contains node which connected by edges. circle is nodes adn lines are edges
 * edges (directional):cyclic graph(loops closed direction), acyclic graph
 * tree is Directional Acyclic graph(DAG) when wvery node are connected to the root node.
 * root  are not connecetd.
 *
 * Binary tree ahs only two child for a parent class:
 *    subproperty: ledt and right ordering- ordred tree.
 *
 *no child for a node is leaf node.
 *
 *
 * a tree is a special type of graph that is connected and acyclic.
 *
 */