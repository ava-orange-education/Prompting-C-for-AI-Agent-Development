namespace PromptEngineering.StructuredOutput;
using System.ComponentModel.DataAnnotations;

public class UserInfo
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public string City { get; set; } = "";
}

public class ValidatedUserInfo
{
    [Required]
    [MinLength(2)]
    public string Name { get; set; } = "";

    [Range(0, 150)]
    public int Age { get; set; }

    [Required]
    public string City { get; set; } = "";
}
