using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//namespace ConsoleApp4
//{




//internal class Student
//{
//    private string _name;
//    private int _age;


//    public string Name
//    {
//        get
//        {
//            return _name;
//        }
//        set
//        { _name = value; }
//    }
//    public int Age
//    {
//        get
//        {
//            return _age;
//        }
//        set
//        {
//            if (value < 18)
//            {
//                throw new ArgumentException("Age cannot be negative.");
//            }
//            _age = value;
//            }
//        }
//    }
//}
internal class BankAccount
{
    private decimal Balance;





    public decimal Deposit
    {
        get
        {
            return Balance;
        }
        set
        {
            Balance = value;
        }
    }

    public decimal GETBalance()
    {
        return Balance;
    }
    
 
        
    }
