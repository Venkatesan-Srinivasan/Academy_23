using System.Diagnostics;

namespace L14._1;

class Program {

   // Logic to add the anagrams string to the key and thier anagrams corresponding to the key in the value list

   static void Main (string[] args) {
      var anagrams = File.ReadAllLines ("../../../../Data/words.txt")
         // Grouping the words by their sorted character sequence to find anagrams
         .GroupBy (w => new string ([.. w.ToLower ().OrderBy (c => c)]))
         // Allows only Anagram list contains more than 1 element, grouping the anagrams by their count and ordering them in descending order
         .Where (g => g.Count () > 1).GroupBy (g => g.Count ()).OrderByDescending (g => g.Key)
         // Converting the group to dictionary with key as count and value as list of anagrams
         .ToDictionary (g => g.Key, g => g.Select (x => x.ToList ()).ToList ());

      // Printing the anagrams with their count
      foreach (var (count, groups) in anagrams)
         // Printing each anagrams in value of dictionary.
         foreach (var g in groups)
            Console.WriteLine ($"{count} -> [ {string.Join (", ", g)} ]");
   }
   //   var key = new string (word.OrderBy (a => a).ToArray ());
   //   if (!anagrams.ContainsKey (key)) {
   //      anagrams[key] = new List<string> ();
   //   }
   //   anagrams[key].Add (word);

   //}

   //if (anagrams.Count == 0) {
   //   Console.WriteLine ("No anagrams found");
   //} else {
   //   foreach (var item in anagrams) {
   //      Console.WriteLine ($"{item.Key} : {string.Join (", ", item.Value)}");
   //   }
   //}
   static bool Anagram (string s, string t) {
      var chcount = new int[26];
      for (int i = 0; i < s.Length; i++) {
         chcount[s[i] - 'a']++;
         chcount[t[i] - 'a']--;
      }
      return chcount.Any (a => a != 0);
   }
}
/*

//Intoduction to LINQ
/* namespace LINQ
 * collections, files,strings, ADO.datasets
 * extension method bases syntax: can be appended to any collection that implements IEnumerable<T> interface
 *    var output = books Where (condition).OrderBy(property).Select(property);
 *    good familrity with lambda operators.
 *
 * Select operator also allows to define a new type with selected property
 *    Property:
 *       var data = books,Select (b=> new{
 *          BookName = b.Name,
 *          Cost=b.Price
 *          });f ff
 *
 * query based syntax: SQL queries
 *    var output =from b in books where condition orderby b.property select b.property;
 */
