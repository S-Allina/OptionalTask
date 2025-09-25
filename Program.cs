using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string s = "using System;\r\nusing System.Text.RegularExpressions;\r\n\r\nclass Program\r\n{\r\n    static void Main()\r\n    {\r\n        string s = s1;\r\n\r\n        Regex reg = new Regex(\"s1\");\r\n        s = reg.Replace(s, Quoted(s), 1);\r\n\r\n        Console.WriteLine($\"console.log({Quoted(s)});\");\r\n    }\r\n\r\n    static string Quoted(string text)\r\n    {\r\n        return $\"\\\"{text.Replace(\"\\\\\", \"\\\\\\\\\").Replace(\"\\\"\", \"\\\\\\\"\").Replace(\"\\n\", \"\\\\n\").Replace(\"\\r\",\"\\\\r\")}\\\"\";\r\n    }\r\n}\r";

        Regex reg = new Regex("s1");
        s = reg.Replace(s, Quoted(s), 1);

        Console.WriteLine($"console.log({Quoted(s)});");
    }

    static string Quoted(string text)
    {
        return $"\"{text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r","\\r")}\"";
    }
}
