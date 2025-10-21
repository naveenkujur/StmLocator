using Nori;

class Program {
   static void Main (string[] args) {
      Lib.Init ();

      FileStmLocator locator = new ("mine:", @"C:\Data"); // Set the absolute path to Data folder

      using (Stream s = locator.Open ("mine:file1.txt")!) {
         using (TextReader r = new StreamReader (s)) {
            Console.WriteLine (r.ReadToEnd ());
         }
      }

      using (Stream s = locator.Open (@"mine:folder1\file1.txt")!) {
         using (TextReader r = new StreamReader (s)) {
            Console.WriteLine (r.ReadToEnd ());
         }
      }
   }
}