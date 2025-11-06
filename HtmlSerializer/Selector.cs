using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    internal class Selector
    {
        // מאפיינים: מייצגים את הקריטריונים של הסלקטור הנוכחי
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new List<string>();

        // מאפייני ההיררכיה: יוצרים עץ בינארי מנוון
        public Selector Parent { get; set; }
        public Selector Child { get; set; } // האב מחפש את הבן ברמת העומק הבאה (רווח)

        /// <summary>
        /// ממיר מחרוזת שאילתה (Selector String) לעץ אובייקטי Selector.
        /// </summary>
        public static Selector FromString(string selectorString)
        {
            // 1. פירוק לפי רווחים (מציין חיפוש בדורות הבאים/עומק)
            var depthSelectors = selectorString.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // יצירת אוביקט שורש, שהוא ה-Selector שיוחזר
            Selector rootSelector = new Selector();
            Selector currentSelector = rootSelector;

            foreach (var selectorPart in depthSelectors)
            {
                // 2. פרק את המחרוזת לחלקים לפי המפרידים # ו- . (נקודה)
                // Regex לפרמוט: מזהה חלקים המופרדים ע"י # או . ושומר את המפריד.
                var parts = Regex.Split(selectorPart, @"([#\.])").Where(p => !string.IsNullOrWhiteSpace(p)).ToList();

                // 3. עדכון מאפייני הסלקטור הנוכחי
                for (int i = 0; i < parts.Count; i++)
                {
                    var part = parts[i];
                    if (i == 0 || parts[i - 1] == ".") // שם תגית (חלק ראשון) או המשך של חלקים צמודים
                    {
                        if (part.StartsWith("#"))
                        {
                            currentSelector.Id = part.Substring(1);
                        }
                        else if (part.StartsWith("."))
                        {
                            currentSelector.Classes.Add(part.Substring(1));
                        }
                        else if (HtmlHelper.Instance.HtmlTags.Contains(part)) // בדיקה האם שם תקין של תגית
                        {
                            currentSelector.TagName = part;
                        }
                        else
                        {
                            // התעלמות מחלק לא חוקי
                        }
                    }
                }

                // 4. יצירת Selector חדש עבור הרמה הבאה (אם יש עוד חלקים בשאילתה)
                if (selectorPart != depthSelectors.Last())
                {
                    var nextSelector = new Selector();
                    currentSelector.Child = nextSelector;
                    nextSelector.Parent = currentSelector;
                    currentSelector = nextSelector;
                }
            }

            return rootSelector;
        }

        /// <summary>
        /// בודק האם אלמנט HTML נתון עונה לקריטריונים של הסלקטור הנוכחי.
        /// </summary>
        public bool Matches(HtmlElement element)
        {
            // בדיקת שם התגית
            if (TagName != null && !element.Name.Equals(TagName, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // בדיקת ID
            if (Id != null && !Id.Equals(element.Id, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // בדיקת כל ה-Classes הנדרשים
            if (Classes.Any() && !Classes.All(c => element.Classes.Contains(c, StringComparer.OrdinalIgnoreCase)))
            {
                return false;
            }

            return true;
        }

        
    }
}
