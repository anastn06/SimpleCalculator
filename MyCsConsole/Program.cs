using System;
using System.Drawing;
using System.Windows;
namespace ConsoleApp
{

    enum enOperator
    {
        Add = '+', Subtract = '-', Multiply = '*', Divide = '/'
    }


    class clsCalculator
    {
        private int _PreviousValue = 0;
        private int _NewValue = 0;
        private int _Result = 0;
        private enOperator _operator;
        public void Clear()
        {
            
            _Result = 0;
            _NewValue = 0;
        }
        public void Add(int NewValue)
        {
            _PreviousValue = _Result;
            _operator = enOperator.Add;
            _NewValue = NewValue;
            _Result = _Result + NewValue;

        }
        public void Minus(int NewValue)
        {
            _PreviousValue = _Result;
            _operator = enOperator.Subtract;
            _NewValue = NewValue;
            _Result = _Result - NewValue;
        }

        public void Multiply(int NewValue)
        {
            _PreviousValue = _Result;
            _operator = enOperator.Multiply;
            _NewValue = NewValue;
            _Result = _Result * NewValue;

        }
        public void Divide(int NewValue)
        {
            _PreviousValue = _Result;
            _operator = enOperator.Divide;
            _NewValue = NewValue;
            _Result =
            (NewValue != 0) ?
           (_Result / NewValue) : 0;

        }
        public void PrintResult()
        {
            Console.WriteLine("{0} {1} {2} = {3}", _PreviousValue, Convert.ToChar(_operator), _NewValue, _Result);
        }



    }


    internal class Program
    {

        static void Main(string[] args)
        {

            clsCalculator Calc = new clsCalculator();


            Calc.Add(10);
            Calc.PrintResult();

            Calc.Minus(10);
            Calc.PrintResult();
            
            Calc.Add(10);
            Calc.PrintResult();
            
            Calc.Multiply(10);
            Calc.PrintResult();
            
            Calc.Divide(10);
            Calc.PrintResult();

            Calc.Divide(0);
            Calc.PrintResult();
        }

    }


}
  