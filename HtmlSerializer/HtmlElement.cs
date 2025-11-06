using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    internal class HtmlElement
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public Dictionary<string, string> Attributes { get; set; }
        public List<string> Classes { get; set; }
        public string InnerHtml { get; set; }
        public HtmlElement Parent { get; set; }
        public List<HtmlElement> Children { get; set; }
        public bool IsSelfClosing { get; set; }
        public HtmlElement(string name)
        {
            this.Name = name;
            Attributes = new Dictionary<string, string>();
            Classes = new List<string>();
            Children = new List<HtmlElement>();
        }

        // ⬇️ פונקציית Descendants (איטרטיבית באמצעות Queue)
        /// <summary>
        /// מחזירה רשימה שטוחה של כל צאצאי האלמנט (מכל הדורות) בשיטה איטרטיבית.
        /// </summary>
        public IEnumerable<HtmlElement> Descendants()
        {
            // 1. יצירת Queue
            var queue = new Queue<HtmlElement>();
            // דוחפים את האלמנט הנוכחי
            queue.Enqueue(this);

            // 2. לולאת While כל זמן שהתור לא ריק
            while (queue.Count > 0)
            {
                // שלוף את האוביקט שבתחילת התור
                var element = queue.Dequeue();

                // 3. הוסיפו אותו לרשימה (yield return מאפשר זרימה איטרטיבית)
                // (הערה: אין להחזיר את האלמנט הנוכחי עצמו בשלב זה, רק את צאצאיו)
                if (element != this)
                {
                    yield return element;
                }

                // 4. רוצי בלולאה על הבנים של האוביקט והוסיפו אותם לתור
                foreach (var child in element.Children)
                {
                    queue.Enqueue(child);
                }
            }
        }

        // ⬆️ פונקציית Ancestors
        /// <summary>
        /// מחזירה רשימה שטוחה של כל אבות האלמנט (מכל הדורות).
        /// </summary>
        public IEnumerable<HtmlElement> Ancestors()
        {
            var current = Parent;
            while (current != null)
            {
                yield return current;
                current = current.Parent;
            }
        }
    }

}

