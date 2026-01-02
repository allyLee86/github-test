using System.Data.Common;

string[] IDs ={"B123", "C234", "A345", "C15", "B177", "G3003", "C235", "B179"};

foreach(string id in IDs){
    if (id.StartsWith("B"))
    {   
        Console.WriteLine("Changed Line in branch Develop");
        Console.WriteLine(id);
    }
}