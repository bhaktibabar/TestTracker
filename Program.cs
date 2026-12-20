String testName = "Test bb";
String result = "Passed";
int duration = 4; 

Console.WriteLine($"{testName} -> {result} ({duration})");

if (result == "Passed")
{
    Console.WriteLine("good.");
}
else
{
    Console.WriteLine("no good");
}