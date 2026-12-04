namespace L15;

class Program {
   static void Main (string[] args) {
      Console.WriteLine ("Hello, World!");
      var r = new Random ();
      Tree<int> tree = new ();
      for(int i=0;i<20;i++)
         tree.AddSH (r.Next(100));
      tree.Visit (Print);
   }

   static void Print (int n, int level) => Console.WriteLine (new string (' ', level * 3) + n);
}