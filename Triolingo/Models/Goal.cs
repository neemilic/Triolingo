using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanguageDiary.Models;

public class Goal
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Type { get; set; } = "Занятия";
    public int TargetValue { get; set; }
    public int CurrentValue { get; set; }
    public DateTime Deadline { get; set; }
    public bool IsCompleted { get; set; }
}
