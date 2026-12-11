using System;
using System.Collections.Generic;
using System.Text;

namespace Wordle;

public class DisplayConsole {
   public void DisplayBoard (string ck, int chCount, int currentLine, List<string> lst, string secretWord) {
      for (int i = 0, count = 5; i < 6; i++) {
         string circle = "◌ ", dot = "· ", print = "";
         if (i < currentLine) {
            Validation (TrimmedStrings (lst[i]), secretWord); continue;
         }
         print += (i == currentLine && chCount <= 5) ?
            ck + ((chCount < 5) ? circle : "") + PrintSymbols (dot, count - chCount - 1)
            : PrintSymbols (dot, count);
         //print = print.Trim ();
         PrintCentered (print);
      }
      DisplayKeypad ();
   }
   Dictionary<char, ConsoleColor> keyPad = [];
   public void PrintStatus (string str) => PrintCentered (str);
   public void DisplayKeypad () {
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
   public string PrintSymbols (string str, int count) {
      string strOut = "";
      for (int i = 0; i < count; i++) strOut += str;
      return strOut;
   }
   void PrintCentered (string text) {
      int width = Console.WindowWidth;
      int left = (width - text.Length) / 2;
      Console.SetCursorPosition (left, Console.CursorTop);
      Console.WriteLine (text);
   }
   public void Validation (string guess, string secret) {
      int left = (Console.WindowWidth - guess.Length * 2) / 2;
      Console.SetCursorPosition (left, Console.CursorTop);

      var colors = new ConsoleColor[guess.Length];
      var remaining = new Dictionary<char, int> ();

      // Pass 1: greens, and count the unmatched secret letters
      for (int i = 0; i < guess.Length; i++) {
         if (guess[i] == secret[i]) colors[i] = ConsoleColor.Green;
         else remaining[secret[i]] = remaining.GetValueOrDefault (secret[i]) + 1;
      }

      // Pass 2: blues and grays, consuming from the remaining pool
      for (int i = 0; i < guess.Length; i++) {
         if (colors[i] == ConsoleColor.Green) continue;
         if (remaining.GetValueOrDefault (guess[i]) > 0) {
            colors[i] = ConsoleColor.Blue;
            remaining[guess[i]]--;
         } else colors[i] = ConsoleColor.DarkGray;
      }

      // Output + keypad update
      for (int i = 0; i < guess.Length; i++) {
         WriteColored (guess[i], colors[i]);
         if (colors[i] == ConsoleColor.Green
             || !keyPad.TryGetValue (guess[i], out var value)
             || (colors[i] == ConsoleColor.Blue && value != ConsoleColor.Green))
            keyPad[guess[i]] = colors[i];
      }
      Console.WriteLine ();
   }
   public void WriteColored (char ch, ConsoleColor color) {
      Console.ResetColor ();
      Console.ForegroundColor = color;
      Console.Write (ch + " ");
      Console.ResetColor ();
   }
   public string TrimmedStrings (string str) {
      string trimStr = "";
      foreach (var ch in str) if (char.IsLetter (ch)) trimStr += ch;
      return trimStr;
   }
}

