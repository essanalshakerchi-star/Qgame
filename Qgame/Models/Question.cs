namespace Qgame.Models
{
    public class Question
    {
        public string Text { get; set; }
        public string[] Answers { get; set; }  // exakt 3
        public int CorrectIndex { get; set; }  // 0..2

        public Question() { }
        public Question(string text, string[] answers, int correctIndex)
        {
            Text = text;
            Answers = answers;
            CorrectIndex = correctIndex;
        }
    }
}
