using HtmlSerializer;
using System.IO;
using System.Text.RegularExpressions;


async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    var html = await response.Content.ReadAsStringAsync();
    return html;
}

void ParseAttributes(string attributes, HtmlElement element)
{
    // Updated regex pattern to handle all attribute formats properly
    var attributeRegex = new Regex(@"(?<key>[a-zA-Z0-9_-]+)\s*=\s*(?:""(?<value>[^""]*)""|'(?<value>[^']*)'|(?<value>[^>\s/]*))|(?<key>[a-zA-Z0-9_-]+)", RegexOptions.Compiled);
    var matches = attributeRegex.Matches(attributes);
    foreach (Match match in matches)
    {
        var key = match.Groups["key"].Value;
        var value = match.Groups["value"].Value;

        if (string.IsNullOrEmpty(key)) continue;

        // Handle boolean attributes (like <input disabled>)
        if (string.IsNullOrEmpty(match.Groups["value"].ToString()))
        {
            value = key; // Set value to key name for boolean attributes
        }

        element.Attributes[key] = value;

        // Special handling for class attribute
        if (key.Equals("class", StringComparison.OrdinalIgnoreCase))
        {
            // Split class names by spaces
            element.Classes.AddRange(value.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }
        // Special handling for id attribute
        else if (key.Equals("id", StringComparison.OrdinalIgnoreCase))
        {
            element.Id = value;
        }
    }
}

var html = await Load("https://perach-prj.weizmann.ac.il/PerachStudent");


HtmlElement Parse(string html)
{
    var tagRegex = new Regex(@"<(\/?)(\w+)([^>]*)>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
    var matches = tagRegex.Matches(html);

    // Set up the root element and parsing state
    HtmlElement Root = new HtmlElement("Root");
    HtmlElement CurrentElement = Root;
    int lastIndex = 0;

    foreach (Match match in matches)
    {
        // Handle inner text content that appears before the tag
        if (match.Index > lastIndex)
        {
            var innerHtml = html.Substring(lastIndex, match.Index - lastIndex).Trim();
            if (!string.IsNullOrEmpty(innerHtml))
            {
                // Add inner HTML to the current element
                if (CurrentElement.InnerHtml == null)
                    CurrentElement.InnerHtml = innerHtml;
                else
                    CurrentElement.InnerHtml += " " + innerHtml;
            }
        }

        // Parse and handle the tag
        var isClosing = match.Groups[1].Value == "/";
        var tagName = match.Groups[2].Value.ToLower(); // Use lowercase for tag names
        var attributesString = match.Groups[3].Value.Trim();

        // Handle closing tags (</tag>)
        if (isClosing)
        {
            if (CurrentElement.Parent != null)
            {
                // Move up to parent element (could add validation for matching tag names)
                CurrentElement = CurrentElement.Parent;
            }
            // If Parent is null, we're at the root and can't go higher
        }

        // Handle opening tags (<tag...>)
        else if (HtmlHelper.Instance.HtmlTags.Contains(tagName)) // Verify it's a valid HTML tag
        {
            HtmlElement newElement = new HtmlElement(tagName);

            CurrentElement.Children.Add(newElement);
            newElement.Parent = CurrentElement;

            // Parse the attributes
            ParseAttributes(attributesString, newElement);

            // Check if this is a self-closing tag
            bool isVoidTag = HtmlHelper.Instance.HtmlVoidTags.Contains(tagName); // Like img, br
            bool endsWithSlash = attributesString.EndsWith("/"); // XHTML/Self-closing syntax

            bool isSelfClosing = isVoidTag || endsWithSlash;
            newElement.IsSelfClosing = isSelfClosing;

            // Update current element (only if it's not self-closing)
            if (!isSelfClosing)
            {
                CurrentElement = newElement;
            }
        }

        // Update the position after processing this match
        lastIndex = match.Index + match.Length;
    }

    // Handle any remaining inner HTML after the last tag
    if (html.Length > lastIndex)
    {
        var innerHtml = html.Substring(lastIndex).Trim();
        if (!string.IsNullOrEmpty(innerHtml))
        {
            // Add remaining text to the current element
            if (CurrentElement.InnerHtml == null)
                CurrentElement.InnerHtml = innerHtml;
            else
                CurrentElement.InnerHtml += " " + innerHtml;
        }
    }

    return Root;
}



HtmlElement root = Parse(html);
string selector2String = "div p";
Selector selector2 = Selector.FromString(selector2String);
Console.WriteLine($"\n--- Search query: {selector2String} ---");
var results2 = root.FindElements(selector2);

PrintResults(results2);

static void PrintResults(List<HtmlElement> elements)
{
    if (elements == null || !elements.Any())
    {
        Console.WriteLine("No elements found");
        return;
    }

    Console.WriteLine($"Found {elements.Count} elements");
    foreach (var el in elements)
    {
        // Create a readable tag representation
        string tagInfo = $"<{el.Name}";
        if (!string.IsNullOrEmpty(el.Id)) tagInfo += $" id='{el.Id}'";
        if (el.Classes.Any()) tagInfo += $" class='{string.Join(" ", el.Classes)}'";
        tagInfo += ">";

        Console.WriteLine($"  -> {tagInfo}");
    }
}
