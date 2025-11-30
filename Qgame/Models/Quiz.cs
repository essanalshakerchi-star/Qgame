using System.Collections.Generic;

namespace Qgame.Models
{
    public class Quiz
    {
        public string Name { get; set; }
        public List<Question> Questions { get; set; }

        public Quiz() { }
        public Quiz(string name)
        {
            Name = name;
            Questions = new List<Question>();
        }
    }
}
