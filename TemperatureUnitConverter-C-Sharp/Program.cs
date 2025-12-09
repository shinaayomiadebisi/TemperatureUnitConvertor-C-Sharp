// See https://aka.ms/new-console-template for more information

Console.WriteLine("--------------------------------------------------------------");
Console.WriteLine("------------ Welcome To The Temperature Unit COnvertor  C# ------------");
Console.WriteLine("Please select an option from the list below:");
Console.WriteLine("1. Convert Celsius to Fahrenheit");
Console.WriteLine("2. Convert Fahrenheit to Celsius");
Console.WriteLine("3. Exit");
var choice = Console.ReadLine();
if(choice=="1"||choice=="2")
{
  Console.WriteLine("Please enter a number: ");
  var degree = Convert.ToDouble(Console.ReadLine());

  if(choice== "1")
  {
    var f= degree * 1.8 + 32;
    Console.WriteLine($"{degree} Celsius equal to \"{f}\" Fahrenheit");
  } else if(choice == "2")
  {
    var c = (degree -32) / 1.8;
        Console.WriteLine($"{degree} Fahrenheit equal to \"{c}\" Celsius");
  }
}