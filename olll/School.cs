using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace olll
{
    public class School
    {
        public string Name {  get; private set; }
        private List<Student> _students = new List<Student>();
        public School(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Название школы не может быть пустым");
            Name = name;
            
        }
        public void Add(Student student)
        {
            _students.Add(student);
        }
        public override string ToString()
        {
            if (_students.Count == 0)
                return $"Школа '{Name}' не имеет учащихся";

            string result = "";
            for (int i = 0; i < _students.Count; i++)
            {
                result += $"{i + 1}. {_students[i]}\n";
            }
            return result;
        }
        public void Sort(IComparer<Student> comparer)
        {
            _students.Sort(comparer);
        }
    }
}
