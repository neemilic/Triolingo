using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanguageDiary.Models;

public class SessionResult
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public int ExerciseId { get; set; }
    public string UserAnswer { get; set; } = "";
    public bool IsCorrect { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
}
