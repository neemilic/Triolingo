using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanguageDiary.Models;

public class StudySession
{
    public int Id { get; set; }
    public int LanguageId { get; set; }
    public int TopicId { get; set; }
    public DateTime Date { get; set; }
    public int Duration { get; set; }
    public string Notes { get; set; } = "";
}
