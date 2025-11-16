using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Lesson1.Models
{
    public class Calculator
    {
        public int a;
        public int b;
        public int cem;

        public Calculator(int eded1, int eded2)
        {
            a = eded1;
            b = eded2;
        }
        public int Topla(int a, int b)
        {
            int cem = a + b;
            return cem;
        }
        public int Cixma(int a, int b)
        {
            int cem = a - b;
            return cem;
        }
        public int Vurma(int a, int b)
        {
            int cem = a * b;
            return cem;
        }
        public int Bolme(int a, int b)
        {
            int cem = a / b;
            return cem;
        }
    }
}
