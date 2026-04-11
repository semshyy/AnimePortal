namespace AnimePortal.Models
{
    public class Option
    {
        public int Id { get; set; }
        public string Text { get; set; } // Variantın mətni (məs: "Shanks", "Ace", "Garp")
        public bool IsCorrect { get; set; } // Düzgün cavabı bildirmək üçün

        // Variantın hansı suala aid olduğunu bildirmək üçün
        public int QuestionId { get; set; }
        public Question Question { get; set; }
    }
}
