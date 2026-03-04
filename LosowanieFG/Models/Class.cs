using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LosowanieFG.Models
{
    internal class Class
    {
        public string ClassName { get; set; }
        public ObservableCollection<Student> Students { get; set; } = new ObservableCollection<Student>();
        public Queue<Guid> RecentDrawQueue { get; private set; } = new Queue<Guid>(); 

        public List<Guid> GetAvailableStudentIds(int luckyNumber)
        {
            var available = new List<Guid>();
            for (int i = 0; i < Students.Count; i++)
            {
                var student = Students[i];
                if (!student.IsPresent) continue;
                if (RecentDrawQueue.Contains(student.Id)) continue;
                if (i + 1 == luckyNumber) continue;   
                available.Add(student.Id);
            }
            return available;
        }

        public void AddToRecentDraw(Guid studentId)
        {
            RecentDrawQueue.Enqueue(studentId);
            if (RecentDrawQueue.Count > 3)
                RecentDrawQueue.Dequeue();
        }

        public void RemoveFromRecentDraw(Guid studentId)
        {
            var newQueue = new Queue<Guid>(RecentDrawQueue.Where(id => id != studentId));
            RecentDrawQueue = newQueue;
        }
    }
}
