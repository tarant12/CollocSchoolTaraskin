using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace olll
{
    public class PerformanceComparer : IComparer<Student>
    {
        public int Compare(Student x, Student y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            int gradeComparison = x.Grade.CompareTo(y.Grade);
            if (gradeComparison != 0) return gradeComparison;
            int performanceComparison = y.Performance.CompareTo(x.Performance);
            if (performanceComparison != 0) return performanceComparison;
            return string.Compare(x.FIO, y.FIO);
        }
    }
}
