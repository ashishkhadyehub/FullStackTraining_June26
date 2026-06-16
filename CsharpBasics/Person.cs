using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpBasics
{
    internal class Person
    {
        //private string name;  // field
        //public string Name    // property
        //{
        //    get { return name; }
        //    set { name = value; }
        //}

        public static bool AreEqual(int value1, int value2)
        {
            return value1 == value2;
        }
        public static bool AreEqual<T>(T value1, T value2)
        {
            return value1.Equals(value2);
        }


        public string Name { get; set; }
    }
}
