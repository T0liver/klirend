using System.ComponentModel.DataAnnotations;

namespace movies;

public class Comment
{
    [Required(AllowEmptyStrings = false)]
    public string Name { get; set; } = "";
    [Required(AllowEmptyStrings = false)]
    public string Text { get; set; } = "";
    public DateTime DateTime { get; init; } = DateTime.Now;
}
