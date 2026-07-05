using Microsoft.AspNetCore.Razor.TagHelpers;

public class GreetingTagHelper : TagHelper
{
    public string Name { get; set; } = string.Empty;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "h3";
        output.Content.SetContent($"Hello, {Name}! Welcome to MVC.");
    }
}