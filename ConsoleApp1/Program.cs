// Demonstration of variables and types in C#

using System.Diagnostics;

int firstNumber = 5;
int secondNumber = 0;



double rate = 0.06;
double dublingtTime = Math.Log(2) / Math.Log(1 + rate);
Console.WriteLine($"The doubling time at a growth rate of {rate * 100}% is approximately {dublingtTime:F2} years.");



try
{
    if (secondNumber == 0)
    {
        Console.WriteLine($"Cannot divide {firstNumber} by {secondNumber} (division by zero).");

    }
    else
    {
        int thirdNumber = firstNumber / secondNumber;
        Console.WriteLine($"The result of dividing {firstNumber} by {secondNumber} is: {thirdNumber}");
    }
}
catch (DivideByZeroException ex)
{
    Console.WriteLine("Error: Cannot divide by zero. " + ex.Message);
}

// Integer variable
int age = 25;
int var1 = 8;
int var2 = 7;
int var3 = var1 + var2; // var3 will be 15


// String variable
string name = "Alice";

// Double variable (for decimal numbers)
double height = 1.75;

// Boolean variable
bool isStudent = true;

// Output the variables
Console.WriteLine($"Name: {name}, Age: {age}, Height: {height}m, Is Student: {isStudent}");


Console.WriteLine("The value of var1 is " + var1);
Console.WriteLine("The value of var2 is " + var2);  
Console.WriteLine("The value of var3 is " + var3);




int income = 100000;
int taxLiability;
decimal taxRate;

if (income < 40000)
{
    taxLiability = 0;
}
else
{
    taxRate = 0.5M;
    taxLiability = (int)(income * taxRate); // 50% tax rate for higher income
}