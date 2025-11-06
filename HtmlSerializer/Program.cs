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
    // תיקון: כל ה-Regex בשורה אחת כדי למנוע פרשנות שגויה של שבירות שורה
    var attributeRegex = new Regex(@"(?<key>[a-zA-Z0-9_-]+)\s*=\s*(?:""(?<value>[^""]*)""|'(?<value>[^']*)'|(?<value>[^>\s/]*))|(?<key>[a-zA-Z0-9_-]+)", RegexOptions.Compiled);
    var matches = attributeRegex.Matches(attributes);
    foreach (Match match in matches)
    {
        var key = match.Groups["key"].Value;
        var value = match.Groups["value"].Value;

        if (string.IsNullOrEmpty(key)) continue;

        // אם אין ערך, זהו Attribute בוליאני (למשל: <input disabled>)
        if (string.IsNullOrEmpty(match.Groups["value"].ToString()))
        {
            value = key; // או string.Empty, תלוי במימוש
        }

        element.Attributes[key] = value;

        // טיפול מיוחד ב-class
        if (key.Equals("class", StringComparison.OrdinalIgnoreCase))
        {
            // פירוק לחלקים לפי רווח
            element.Classes.AddRange(value.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }
        // טיפול מיוחד ב-id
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

    // 💡 3. הגדרת אלמנט השורש
    HtmlElement Root = new HtmlElement("Root");
    HtmlElement CurrentElement = Root;
    int lastIndex = 0;

    foreach (Match match in matches)
    {
        // א. טיפול בטקסט פנימי (InnerHtml) שנמצא לפני התגית
        if (match.Index > lastIndex)
        {
            var innerHtml = html.Substring(lastIndex, match.Index - lastIndex).Trim();
            if (!string.IsNullOrEmpty(innerHtml))
            {
                // הוספת InnerHtml לאלמנט הנוכחי (לאלמנט הפותח האחרון)
                if (CurrentElement.InnerHtml == null)
                    CurrentElement.InnerHtml = innerHtml;
                else
                    CurrentElement.InnerHtml += " " + innerHtml;
            }
        }

        // ב. פירוק וטיפול בתגית
        var isClosing = match.Groups[1].Value == "/";
        var tagName = match.Groups[2].Value.ToLower(); // שימוש ב-ToLower לשמות תגיות
        var attributesString = match.Groups[3].Value.Trim();

        // -------------------------------------
        // 🚨 לוגיקת סגירת תגית (</tag>)
        // -------------------------------------
        if (isClosing)
        {
            if (CurrentElement.Parent != null)
            {
                // ניתן להוסיף בדיקה ש-tagName תואם ל-CurrentElement.Name, אך לצורך פשטות נמשיך הלאה
                CurrentElement = CurrentElement.Parent;
            }
            // אם Parent == null, האלמנט הנוכחי הוא השורש ואין לאן לעלות.
        }

        // -------------------------------------
        // 📝 לוגיקת תגית פותחת (<tag...>)
        // -------------------------------------
        else if (HtmlHelper.Instance.HtmlTags.Contains(tagName)) // (יש להניח ש-HtmlHelper ממולא נכון)
        {
            HtmlElement newElement = new HtmlElement(tagName);

            CurrentElement.Children.Add(newElement);
            newElement.Parent = CurrentElement;

            // ג. פרק את ה-Attributes
            ParseAttributes(attributesString, newElement);

            // ד. בדיקת סגירה עצמית (Self-Closing)
            bool isVoidTag = HtmlHelper.Instance.HtmlVoidTags.Contains(tagName); // כמו img, br
            bool endsWithSlash = attributesString.EndsWith("/"); // תחביר XHTML/Self-closing

            bool isSelfClosing = isVoidTag || endsWithSlash;
            newElement.IsSelfClosing = isSelfClosing;

            // עדכון האלמנט הנוכחי (רק אם זו לא תגית סוגרת-עצמית)
            if (!isSelfClosing)
            {
                CurrentElement = newElement;
            }
        }

        // עדכון המיקום האחרון
        lastIndex = match.Index + match.Length;
    }

    // 5. טיפול ב-InnerHtml אחרי התגית האחרונה
    if (html.Length > lastIndex)
    {
        var innerHtml = html.Substring(lastIndex).Trim();
        if (!string.IsNullOrEmpty(innerHtml))
        {
            // אם נשאר טקסט בסוף, נוסיף אותו לאלמנט שעדיין פתוח (ה-CurrentElement הסופי)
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
Console.WriteLine($"\n--- 🔎 queiry 2: {selector2String} ---");
var results2 = root.FindElements(selector2);

PrintResults(results2);

static void PrintResults(List<HtmlElement> elements)
{
    if (elements == null || !elements.Any())
    {
        Console.WriteLine("elements not found");
        return;
    }

    Console.WriteLine($" {elements.Count}elements found ");
    foreach (var el in elements)
    {
        // הדפסה נוחה לזיהוי
        string tagInfo = $"<{el.Name}";
        if (!string.IsNullOrEmpty(el.Id)) tagInfo += $" id='{el.Id}'";
        if (el.Classes.Any()) tagInfo += $" class='{string.Join(" ", el.Classes)}'";
        tagInfo += ">";

        Console.WriteLine($"  -> {tagInfo}");
    }
}
