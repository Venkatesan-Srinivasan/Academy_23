using System.ComponentModel.DataAnnotations;

using Wordle;

namespace T14._2.Tests;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void TestPrintSymbols()
    {
      var dc = new DisplayConsole ();
      Assert.AreEqual ("◌", dc.PrintSymbols ("◌", 1));
    }
}
