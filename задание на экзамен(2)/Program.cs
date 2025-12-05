using System;
using System.Text.RegularExpressions;
class Program
{
    static void Main()
    {
        string text = "З а д а н и е _ 1 5 ( 2 )";

        RepProb r = new RepProb();
        Console.WriteLine(r.Repp(text));
    }

}
class RepProb
{
    public string Repp(string x) => x.Trim().Replace(" ", "");
}
// z gbljfc