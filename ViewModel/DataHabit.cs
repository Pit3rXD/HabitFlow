using HabitFlow.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HabitFlow.ViewModel
{
    public class HabitData
    {
        public List<Habit> Active { get; set; }
        public List<Habit> Completed { get; set; }
    }
}
