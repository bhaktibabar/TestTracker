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
Console.WriteLine($"total tests: {testNames.Count}");

Console.WriteLine("--Variables and printing--");

String Name = "Bhakti";
int Age = 27;
String City = "Pune";

Console.WriteLine($"My Name is {Name} I am {Age} years old and live in {City}");


Console.WriteLine("--Test case details--");
int testId = 1234;
String testName2 = "Verify login";
String priority = "p1";


Console.Write($"{testId}|{testName2}|{priority}");


Console.WriteLine("--Pass or fail--");
int statusCode = 200;
if(statusCode == 200)
{
    Console.WriteLine("Test passed");
}
else
{
    Console.WriteLine("Test Failed");
}

Console.WriteLine("--Case-insensitive check--");
string browser = "Chrome";
if(browser == "chrome")
{
    Console.WriteLine("Supported");
}
else
{
    Console.WriteLine("not Supported");
}

Console.WriteLine("--Three-way decision--");
int durationSeconds = 13;
if (durationSeconds < 5)
{
    Console.WriteLine("Fast");
}
else if(durationSeconds >= 5 && durationSeconds <= 10 )
{
    Console.WriteLine("Normal");
}
else
{
    Console.WriteLine("Slow");
}

Console.WriteLine("--Loop through a list--");

List<String> browsersList = new List<String> {"edge","chrome","firefox","safari"};
foreach(String browserName in browsersList)
{
    Console.WriteLine($"Running tests on : {browserName}");
}

Console.WriteLine($"Total tests: {browsersList.Count}");

Console.WriteLine("--Loop with a decision--");
List<String> Result = new List<string> {"Passed", "Failed", "Passed", "Passed"};
foreach(String testResult in Result)
{
    Console.WriteLine($"{testResult}");
}