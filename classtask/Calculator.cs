namespace classtask;

public class Calculator
{
    public double FirstNumber {get; set;}
    public double SecondNumber {get; set;}
    public Calculator(double firstNum, double secondNum)
    {
        FirstNumber = firstNum;
        SecondNumber = secondNum;
    }

    public double Sum()
    {
        return FirstNumber + SecondNumber;
    }

    public double Subtract()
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
