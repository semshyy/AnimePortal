namespace AnimePortal.Areas.Admin.ViewModels
{
    public class QuestionCreateVM
    {
        public string QuestionText { get; set; }
        public List<string> Options { get; set; } = new List<string> { "", "", "", "" }; 
        public int CorrectOptionIndex { get; set; } 
    }
}
