using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanguageDiary.Models;

public class Word
{
    public int Id { get; set; }
    public int TopicId { get; set; }
    public string Original { get; set; } = "";
    public string Translation { get; set; } = "";
    public bool IsLearned { get; set; }
}
