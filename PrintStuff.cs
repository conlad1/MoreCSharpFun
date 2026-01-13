namespace MoreCSharpFun;

public class PrintStuff
{
    private string language;
    //constructor
    public PrintStuff()
    {
        language = "en";
    }
    
    public PrintStuff(string lang)
    {
        language = lang;
    }
    public void PrintName(string name)
    {
        if (language == "en")
        {
            System.Console.WriteLine("Hello, " + name + "!");
        }
        if (language == "pt")
        {
            System.Console.WriteLine("Oi, " + name + "!");
        }
    }
    
    public void PrintName()
    {
        if (language == "en")
        {
            System.Console.WriteLine("Hello, John or Jane Doe!");
        }
        if (language == "pt")
        {
            System.Console.WriteLine("Oi, John or Jane Doe!");
        }
    }
}