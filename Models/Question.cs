using Microsoft.CodeAnalysis.Options;

namespace AnimePortal.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; } // Sualın mətni (məs: "Luffy-nin papağını ona kim verib?")

        // Bir sualın bir neçə variantı olur
        public List<Option> Options { get; set; } = new();
    }
}
