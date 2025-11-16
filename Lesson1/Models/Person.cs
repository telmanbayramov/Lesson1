using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson1.Models
{
    public class Person
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Age { get; set; }
        public Person(string name)
        {
            Name= name;
        }
        public Person(string name,string title):this(name)
        {
            Title= title;
        }
        public Person(string name,string title,string description):this(name,title)
        {
            Description = description;
        }
        public Person(string name,string title,string description,int age):this(name,title,description)
        {
            Age= age;
        }
        public  string ToString()
        {
            return $"Name: {Name}, Title: {Title}, Description: {Description}, Age: {Age}";
        }
    }
}
