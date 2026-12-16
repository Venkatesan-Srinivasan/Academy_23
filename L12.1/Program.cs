using System.Text;

namespace Wordle;

#region class Program -----------------------------------------------------------------------------
class Program {
   static void Main () {
      Console.CursorVisible = false;
      WordleGame wg = new ();
      wg.Run ();
   }
}
#endregion