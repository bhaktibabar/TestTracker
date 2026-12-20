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

Console.WriteLine("--Test Tracker--");

List<String> testNames = new List<String> {"login","search","checkout","logout"};
foreach(String name in testNames)
{
    Console.WriteLine($"test run : {name}");
}