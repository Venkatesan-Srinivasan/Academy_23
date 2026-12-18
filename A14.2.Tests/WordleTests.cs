using System.Diagnostics;
using Wordle;

namespace WordleTests;

[TestClass]
public class WordleTests {
   [TestMethod]
   public void WinInOneTry () {
      var wg = Play ("WATER", "REFERENCE-1", "WATER");
      Assert.IsTrue (wg.Won);
      Assert.IsTrue (wg.GameOver);
      Assert.AreEqual ("You found the word in 1 tries", wg.Message);
   }


   static WordleGame Play (string word, string name, string secret) {
      string actual = Path.Combine (AppContext.BaseDirectory, $"{name}-OUTPUT.txt");
      string expected = Path.Combine (AppContext.BaseDirectory, "Reference", $"{name}.txt");
      string frame = Path.Combine (Path.GetTempPath (), $"{name}-frame.txt");
      File.Delete (actual);
      var wg = new WordleGame (secret);
      Append (wg, frame, actual);                                   // initial empty board
      foreach (char ch in word.ToUpper ()) {
         wg.UpdateGameState ((ConsoleKey)ch);
         Append (wg, frame, actual);
      }
      wg.UpdateGameState (ConsoleKey.Enter);
      Append (wg, frame, actual);                                   // final colored board
      File.AppendAllText (actual, wg.Message + "\n");               // final message, as in the reference
      Assert.IsTrue (CheckTextFilesEqual (expected, actual), $"{name} does not match");
      return wg;
   }

   // SaveBoard overwrites its file, so save to a temp file and append that to the output.
   static void Append (WordleGame wg, string frame, string actual) {
      wg.SaveBoard (frame);
      File.AppendAllText (actual, File.ReadAllText (frame) + "\n");
   }

   static void Type (WordleGame wg, string word) {
      foreach (char ch in word.ToUpper ()) wg.UpdateGameState ((ConsoleKey)ch);
      wg.UpdateGameState (ConsoleKey.Enter);
   }

   static bool CheckTextFilesEqual (string expected, string actual) {
      if (File.Exists (expected) && File.Exists (actual) && Normalize (expected) == Normalize (actual))
         return true;
      Process.Start ("C:\\Program Files\\WinMerge\\WinMergeU.exe", $"\"{expected}\" \"{actual}\"")?.WaitForExit ();
      return false;
   }

   // Ignore line-ending and trailing-whitespace differences
   static string Normalize (string file) => File.ReadAllText (file).Replace ("\r\n", "\n").TrimEnd ();
}