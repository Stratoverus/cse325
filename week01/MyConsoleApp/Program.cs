// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
var date = DateTime.Now;
Console.WriteLine($"The current time is {date}");

var futureDate = new DateTime(date.Year,12,25);
var timeUntil = futureDate - date;

int totalDays = timeUntil.Days;

Console.WriteLine($"There are {totalDays} until the next Christmas.");
