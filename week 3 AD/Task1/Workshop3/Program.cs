using System.ComponentModel;

public  class Program
{
    int addedValue;
    int subtractedValue;
    int multipliedValue;
    int dividedValue;
    bool isEven;


    public  static void Main(String[] args)
    {
        Program program = new Program();
        program.add(20,30);
        program.subtract(20,10);
        program.multiply(5,4);
        program.divide(20,5);
        program.OddEvenFinder(10);

        Console.WriteLine(program.addedValue);
        Console.WriteLine(program.subtractedValue);
        Console.WriteLine(program.multipliedValue);
        Console.WriteLine(program.dividedValue);
        Console.WriteLine(program.isEven);
    }
    public  int add(int a, int b)
    {
        addedValue =  a + b;
        return addedValue;
    }
    public int subtract(int a, int b)
    {
        subtractedValue = a - b;
        return subtractedValue;
    }
    public int multiply(int a, int b)
    {
        multipliedValue = a * b;

        return multipliedValue;
    }
    public int divide(int a, int b)
    {
        dividedValue = a / b;
        return dividedValue;
    }

    public bool OddEvenFinder(int a)
    {
       
         isEven = a % 2 == 0 ? true: false;
        return isEven;
    }

   
}