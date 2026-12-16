using System.Diagnostics;
using Wordle;

[TestClass]
public class WordleTests {
   [TestMethod]
   public void EmptyBoard () {
      //var wg = new WordleGame ("TOAST");
      //string actual = Path.Combine (Path.GetTempPath (), "REFERENCE_1.txt");
      //wg.DisplayBoard (actual);
      //Assert.IsTrue (CheckTextFilesEqual (actual, "REFERENCE.txt"));
      var wg = new WordleGame ("WATER");
      Type (wg, "WATER");
      Assert.IsTrue (wg.Won);
      Assert.IsTrue (wg.GameOver);
      Assert.AreEqual ("You found the word in 1 tries", wg.Message);
      Check (wg, "REFERENCE-1");
   }
   // Saves the board and compares it with Reference\<name>.txt
   static void Check (WordleGame wg, string name) {
      string actual = Path.Combine (Path.GetTempPath (), $"{name}-actual.txt");
      string expected = Path.Combine (AppContext.BaseDirectory, "../../../Reference", $"{name}.txt");
      wg.DisplayBoard (actual);
      Assert.IsTrue (CheckTextFilesEqual (actual, expected), $"Board differs: {name}");
   }
   static void Type (WordleGame wg, string word) {
      foreach (char ch in word.ToUpper ()) wg.UpdateGameState ((ConsoleKey )(ch));
      wg.UpdateGameState (ConsoleKey.Enter);
   }

   // Returns true if two files are equal else displays the differences in winmerge.
   static bool CheckTextFilesEqual (string actual, string expected) {
      if (File.Exists (actual) && File.Exists (expected)
         && File.ReadAllText (actual).ReplaceLineEndings () == File.ReadAllText (expected).ReplaceLineEndings ())
         return true;
      Process.Start ("\"C:\\Program Files\\WinMerge\\WinMergeU.exe\"", $"\"{actual}\" \"{expected}\"")?.WaitForExit ();
      return false;
   }

}