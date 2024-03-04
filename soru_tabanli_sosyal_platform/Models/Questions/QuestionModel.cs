namespace soru_tabanli_sosyal_platform.Models.Questions
{
    public class QuestionModel
    {
        public int QuestionsId { get; set; }
        public string Content { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; }
        public bool IsExpired { get; set; }
    }
}
