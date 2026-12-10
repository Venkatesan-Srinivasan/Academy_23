using System;
using System.Collections.Generic;
using System.Text;

namespace Wordle;


#region class WordleGame ----------------------------------------------------------------------
/// <summary>The class contains all the method required for displaying the board</summary>
public class WordleGame {
   #region Methods --------------------------------------------------
   public void Run () {
      Console.OutputEncoding = Encoding.UTF8;
      string secretWord = GetSecretWord ();
      Redraw ();
      for (; ; ) {
         if (sLst.Count == 6) {
            PrintStatus ($"Sorry. The word was {secretWord}");
            return;
         }
         var option = Console.ReadKey (true).Key;
         switch (option) {
            case >= ConsoleKey.A and <= ConsoleKey.Z:
               char key = (char)option;
               sKeys += key + " ";
               Redraw ();
               if (sKeys.Length > 10) {
                  sKeys = sKeys[..^2];
                  Redraw ();
                  PrintStatus ("Word is greater than 5 letter, enter backspace to continue");
               }
               break;
            case ConsoleKey.Backspace when sKeys.Length != 0:
               sKeys = sKeys[..^2];
               Redraw ();
               break;
            case ConsoleKey.Enter when sKeys.Length == 10:
               if (WordPresence (TrimmedStrings (sKeys)) && !sLst.Contains (sKeys)) {
                  sLst.Add (sKeys);
                  sCurrentLine++;
                  if (TrimmedStrings (sKeys) == secretWord) {
                     sKeys = "";
                     Redraw ();
                     PrintStatus ($"You found the word in {sLst.Count} tries");
                     return;
                  }
                  sKeys = "";
                  Redraw ();
               } else {
                  Redraw ();
                  if (sLst.Contains (sKeys)) { PrintStatus ("Word already guessed"); continue; }
                  PrintStatus ($"{TrimmedStrings (sKeys)} is not a word");
               }
               break;
         }
      }
      void Redraw () {
         Console.Clear ();
         DisplayBoard (sKeys, sKeys.Length / 2, sCurrentLine, sLst, secretWord);
      }
   }


   /// <summary>Gets the secretword in the puzzle list</summary>
   public string GetSecretWord () {
      string[] words = File.ReadAllLines ("../../../../Data/puzzle-5.txt");
      int rd = new Random ().Next (0, words.Length);
      return words[rd];
   }

   /// <summary>Checks for the word present in the dictionary</summary>
   public bool WordPresence (string str) =>
      File.ReadLines ("../../../../Data/Dict-5.txt")
                 .Any (line => line.Contains (str));

   public void DisplayBoard (string str, int chCount, int currentLine, List<string> lst, string word) {
      for (int i = 0, count = 5; i < 6; i++) {
         string circle = "◌ ", dot = "· ", print = "";
         if (i < currentLine) { Validation (TrimmedStrings (lst[i]), word); continue; }
         print += (i == currentLine && chCount <= 5) ?
            str + ((chCount < 5) ? circle : "") + PrintSymbols (dot, count - chCount - 1)
            : PrintSymbols (dot, count);
         PrintCentered (print);
      }
      DisplayKeypad ();
   }

   public void PrintStatus (string str) => PrintCentered (str);

   public string TrimmedStrings (string str) {
      string trimStr = "";
      foreach (var ch in str) if (char.IsLetter (ch)) trimStr += ch;
      return trimStr;
   }
   #endregion

   #region Implementations ------------------------------------------
   void DisplayKeypad () {
      PrintCentered ("───────────────────────────\n");
      for (int i = 0; i < 26; i++) {
         char letter = (char)('A' + i);
         if (i % 7 == 0) {
            if (i > 0) Console.WriteLine ();
            Console.SetCursorPosition ((Console.WindowWidth - 25) / 2, Console.CursorTop);
         }
         Console.ForegroundColor = keyPad.GetValueOrDefault (letter, ConsoleColor.White);
         Console.Write (letter + "   ");
      }
      Console.ResetColor ();
      Console.WriteLine ();
      PrintCentered ("───────────────────────────\n");
   }
   void PrintCentered (string text) {
      int left = (Console.WindowWidth - text.Length) / 2;
      Console.SetCursorPosition (left, Console.CursorTop);
      Console.WriteLine (text);
   }
   string PrintSymbols (string str, int count) {
      string strOut = "";
      for (int i = 0; i < count; i++) strOut += str;
      return strOut;
   }

   void Validation (string guess, string secret) {
      int left = (Console.WindowWidth - guess.Length * 2) / 2;
      Console.SetCursorPosition (left, Console.CursorTop);
      var colors = new ConsoleColor[guess.Length];
      var remaining = new Dictionary<char, ConsoleColor> ();
      for (int i = 0; i < guess.Length; i++) {
         if (guess[i] == secret[i]) colors[i] = ConsoleColor.Green;
         else remaining[secret[i]] = remaining.GetValueOrDefault (secret[i])+1;
      }
      for (int i = 0; i < guess.Length; i++) {
         if (colors[i] == ConsoleColor.Green) continue;
         if (remaining.GetValueOrDefault (guess[i]) > 0) {
            colors[i] = ConsoleColor.Blue;
            remaining[guess[i]]--;
         } else colors[i] = ConsoleColor.DarkGray;
      }

      for (int i = 0; i < guess.Length; i++) {
         WriteColored (guess[i], colors[i]);
         if (colors[i] == ConsoleColor.Green || !keyPad.TryGetValue (guess[i], out var value)
            || (colors[i] == ConsoleColor.Blue && value!= ConsoleColor.Green))
            keyPad[guess[i]] = colors[i];
      }
      Console.WriteLine ();
   }

   void WriteColored (char ch, ConsoleColor color) {
      Console.ResetColor ();
      Console.ForegroundColor = color;
      Console.Write (ch + " ");
      Console.ResetColor ();
   }
   #endregion

   #region Private --------------------------------------------------
   Dictionary<char, ConsoleColor> keyPad = [];
   static List<string> sLst = [];
   static string sKeys = "";
   static int sCurrentLine = 0;
   #endregion
}
#endregion
