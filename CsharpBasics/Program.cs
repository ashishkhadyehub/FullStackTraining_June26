// See https://aka.ms/new-console-template for more information
using CsharpBasics;
using System.Collections;
using System.Data;



ArrayList al = new ArrayList();
string str = "kiran teja jallepalli";
int x = 7;
DateTime dt = DateTime.Parse("8-oct-1985");
al.Add(str);
al.Add(x);
al.Add(dt);

List<int> lst = new List<int>();
lst.Add(100);
lst.Add(200);
lst.Add(300);
lst.Add(400);
foreach (int i in lst)
{
    Console.WriteLine(i);

}

List<string> lststr = new List<string>();


foreach (object o in al)
{
    Console.WriteLine(o);

}

try
{
    int[] myNumbers = { 1, 2, 3 };
    Console.WriteLine(myNumbers[10]);
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}



string writeText = "Hello World!";  // Create a text string
File.WriteAllText("filename.txt", writeText);  // Create a file and write the contents of writeText to it

string readText = File.ReadAllText("filename.txt"); // Read the contents of the file
Console.WriteLine(readText); // Output the content

Animal a1 = new Animal();
a1.animalSound();

Dog d = new Dog();
d.animalSound();

Tiger t = new Tiger();
t.animalSound();

Car1 mycar1 = new Car1();
mycar1.honk();
Console.WriteLine(mycar1.brand);
Console.WriteLine(mycar1.modelName);

int taxper = 18;

Person p = new Person();
p.Name = "Mr ABC";
Console.WriteLine(p.Name);

Car myCar = new Car();
myCar.color = "Gray";
Console.WriteLine(myCar.color);
Console.WriteLine(myCar.model);



void printNames(string name)
{
    Console.WriteLine("Hello, " +name);
}

int calculateSum(int t, int y)
{
    return t + y;
}


printNames("Shree");
printNames("Abhishek");

int result = calculateSum(40,80);
Console.WriteLine(result);



string[] cars = { "Suzuki", "Hyundai", "Toyota", "Audi","BMW","VW" };
//Console.WriteLine(cars.Length);
//Console.WriteLine(cars[1]);
foreach(string car in cars)
{
    Console.WriteLine(car);
}

//int[] myNumbers = { 5, 1, 8, 9 };
//Console.WriteLine(myNumbers.Max());  // returns the largest value
//Console.WriteLine(myNumbers.Min());  // returns the smallest value
//Console.WriteLine(myNumbers.Sum());  // returns the sum of elements

//int i = 0;
//while (i < 5)
//{
//    Console.WriteLine(i);
//    i++;
//}

//int i = 10;
//do
//{
//    Console.WriteLine(i);
//    i++;
//}
//while (i < 5);

//for (int i = 0; i <= 100; i++)
//{
//    Console.WriteLine(i);
//}


int day = 4;
switch (day)
{
    case 1:
        Console.WriteLine("Monday");
        break;
    case 2:
        Console.WriteLine("Tuesday");
        break;
    case 3:
        Console.WriteLine("Wednesday");
        break;
    case 4:
        Console.WriteLine("Thursday");
        break;
    case 5:
        Console.WriteLine("Friday");
        break;
    case 6:
        Console.WriteLine("Saturday");
        break;
    case 7:
        Console.WriteLine("Sunday");
        break;
    default:
        Console.WriteLine("No Match");
        break;
}
// Outputs "Thursday" (day 4)

Console.WriteLine("Hello, World!");

int a = 20;


string name = "Test";
Console.WriteLine(name);



Console.WriteLine(a);

int myInt = 9;
double myDouble = myInt;
Console.WriteLine(myInt);
Console.WriteLine(myDouble);

double myDouble1 = 9.78;
int myInt1 = (int)myDouble1;    // Manual casting: double to int
Console.WriteLine(myDouble1);
Console.WriteLine(myInt1);

Console.WriteLine("Enter your name:");
string nameInput = Console.ReadLine();
Console.WriteLine(nameInput);

Console.WriteLine(Math.Max(100,190));
Console.WriteLine(Math.Min(100,190));
Console.WriteLine(Math.Sqrt(625));
Console.WriteLine(Math.Abs(-25));
Console.WriteLine(Math.Round(99.888888888,0));


string companyName = "Microsoft Corporation";
Console.WriteLine(companyName.Length);
Console.WriteLine(companyName.ToUpper() );
Console.WriteLine(companyName.ToLower());

Console.WriteLine("Hello, Welcome to-" + " " + companyName );

//int x = 10;
//int y = 9;
//Console.WriteLine(x > y); // returns True, because 10 is higher than 9