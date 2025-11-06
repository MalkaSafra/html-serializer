using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    public static class HtmlElementSelectorExtensions
    {

        /// <summary>
        /// מוצאת אלמנטים שעונים לקריטריונים של ה-Selector הנתון.
        /// </summary>
        /// <param name="rootElement">אלמנט השורש ממנו מתחילים לחפש.</param>
        /// <param name="selector">אובייקט Selector המייצג את השאילתה.</param>
        /// <returns>רשימה של אלמנטים תואמים, ללא כפילויות.</returns>
        internal static List<HtmlElement> FindElements(this HtmlElement rootElement, Selector selector)
        {
            // שימוש ב-HashSet למניעת כפילויות (הדרך המומלצת)
            var results = new HashSet<HtmlElement>();

            // הפעלת פונקציית החיפוש הרקורסיבית
            FindElementsRecursive(rootElement, selector, results);

            return results.ToList();
        }

        /// <summary>
        /// פונקציה רקורסיבית הממפה את עץ ה-HTML לעץ ה-Selector.
        /// </summary>
        private static void FindElementsRecursive(HtmlElement currentHtmlElement, Selector currentSelector, HashSet<HtmlElement> results)
        {
            if (currentSelector == null)
            {
                // תנאי עצירה 1: עברנו את הסלקטור האחרון (לא אמור לקרות אם תנאי הסיום מטופל נכון)
                return;
            }

            // 1. קבלת רשימת כל הצאצאים של האלמנט הנוכחי (כולל האלמנט הנוכחי עצמו, למקרה שהסלקטור מחפש אותו)
            // הערה: נשתמש ב-Descendants() ובנוסף נוסיף את האלמנט הנוכחי, כי Descendants מחזירה רק צאצאים.
            var searchScope = currentHtmlElement.Descendants().ToList();
            searchScope.Insert(0, currentHtmlElement); // הוספת האלמנט הנוכחי

            // 2. סינון רשימת הצאצאים לפי קריטריוני הסלקטור הנוכחי
            var matchingElements = searchScope.Where(e => currentSelector.Matches(e)).ToList();

            // 3. תנאי עצירה 2: אם הגענו לסלקטור האחרון
            if (currentSelector.Child == null)
            {
                // אם זה הסלקטור האחרון, הוסף את כל ההתאמות לאוסף התוצאה
                foreach (var element in matchingElements)
                {
                    // HashSet מטפל אוטומטית במניעת כפילויות
                    results.Add(element);
                }
                return;
            }

            // 4. הפעלה רקורסיבית: עבור כל אלמנט שמצאנו, הפעל חיפוש לעומק עם הסלקטור הבא
            foreach (var matchedElement in matchingElements)
            {
                // החיפוש הבא מתחיל מהאלמנט התואם שמצאנו, ומחפש את ה-Child Selector שלו.
                FindElementsRecursive(matchedElement, currentSelector.Child, results);
            }
        }

    }
}
