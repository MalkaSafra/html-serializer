using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    public static class HtmlElementSelectorExtensions
    {

        internal static List<HtmlElement> FindElements(this HtmlElement rootElement, Selector selector)
        {
            var results = new HashSet<HtmlElement>();

            FindElementsRecursive(rootElement, selector, results);

            return results.ToList();
        }

        private static void FindElementsRecursive(HtmlElement currentHtmlElement, Selector currentSelector, HashSet<HtmlElement> results)
        {
            if (currentSelector == null)
            {
                // Base case: we've processed all selectors
                return;
            }

            var searchScope = currentHtmlElement.Descendants().ToList();
            searchScope.Insert(0, currentHtmlElement); // Include the current element in search

            // Filter descendants that match the current selector criteria
            var matchingElements = searchScope.Where(e => currentSelector.Matches(e)).ToList();

            // Check if we've reached the final selector in the chain
            if (currentSelector.Child == null)
            {
                // This is the last selector, so add all matches to results
                foreach (var element in matchingElements)
                {
                    results.Add(element); // HashSet automatically prevents duplicates
                }
                return;
            }

            // Continue recursively for each matching element with the next selector
            foreach (var matchedElement in matchingElements)
            {
                // Search starts from the matched element and looks for its child selector
                FindElementsRecursive(matchedElement, currentSelector.Child, results);
            }
        }

    }
}
