using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanguageDiary.Models;

public class Topic
{
    public int Id { get; set; }
    public int LanguageId { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "Изучаю";
    public DateTime? LastStudied { get; set; }
}
