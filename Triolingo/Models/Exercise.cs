using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanguageDiary.Models;

public class Exercise
{
    public int Id { get; set; }
    public int TopicId { get; set; }
    public string Type { get; set; } = "";
    public string Question { get; set; } = "";
    public string CorrectAnswer { get; set; } = "";
    public List<string> Options { get; set; } = new();

    public bool CheckAnswer(string answer)
    {
        return string.Equals(
            CorrectAnswer.Trim(),
            answer?.Trim(),
            StringComparison.OrdinalIgnoreCase);
    }
}
