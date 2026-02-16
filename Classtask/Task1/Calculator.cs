namespace Task1;

public class Calculator
{
    public double FirstNumber{get;set;}
    public double SecondNumber{get;set;}
    public Calculator(double firstName,double secondNum)
    {
        FirstNumber = firstName;
        SecondNumber = secondNum;
    }
    public double Sum()
    {
        return FirstNumber + SecondNumber;
    }
    public double Subtruct()
    {
        return FirstNumber - SecondNumber;
    }
    public double Multiplication()
    {
        return FirstNumber * SecondNumber;
    }
    public double Division()
    {
        return FirstNumber / SecondNumber;
    }    
}
