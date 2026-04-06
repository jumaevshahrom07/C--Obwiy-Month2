using System;

namespace ClassTask3;

public class Calculator
{
    public double _firstNumber;
    public double _secondNumber;


    public Calculator(double firstNum, double secondNUm)
    {
        _firstNumber = firstNum;
        _secondNumber = secondNUm;
    }

    public double Sum()
    {
        return _firstNumber + _secondNumber;
    }

    public double Subtract()
    {
        return _firstNumber - _secondNumber;
    }

    public double Multiplication()
    {
        return _firstNumber * _secondNumber;
    }

    public double Division()
    {
        return _firstNumber / _secondNumber;
    }
}
