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
        // Properties representing the criteria of the current selector
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new List<string>();

        // Hierarchy properties: creates a degenerate binary tree structure
        public Selector Parent { get; set; }
        public Selector Child { get; set; } // Parent searches for child at next depth level (space separator)

        /// <summary>
        /// Converts a selector query string into a Selector object tree.
        /// </summary>
        public static Selector FromString(string selectorString)
        {
            // Split by spaces (indicates search in next generations/depth)
            var depthSelectors = selectorString.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // Create the root selector object to be returned
            Selector rootSelector = new Selector();
            Selector currentSelector = rootSelector;

            foreach (var selectorPart in depthSelectors)
            {
                // Parse the string into parts using # and . separators
                // Regex format: identifies parts separated by # or . and preserves the separator
                var parts = Regex.Split(selectorPart, @"([#\.])").Where(p => !string.IsNullOrWhiteSpace(p)).ToList();

                // Update the current selector's properties
                for (int i = 0; i < parts.Count; i++)
                {
                    var part = parts[i];
                    if (i == 0 || parts[i - 1] == ".") // Tag name (first part) or continuation of adjacent parts
                    {
                        if (part.StartsWith("#"))
                        {
                            currentSelector.Id = part.Substring(1);
                        }
                        else if (part.StartsWith("."))
                        {
                            currentSelector.Classes.Add(part.Substring(1));
                        }
                        else if (HtmlHelper.Instance.HtmlTags.Contains(part)) // Check if it's a valid tag name
                        {
                            currentSelector.TagName = part;
                        }
                        else
                        {
                            // Ignore invalid parts
                        }
                    }
                }

                // Create a new selector for the next level (if there are more parts in the query)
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
        /// Checks if a given HTML element meets the criteria of the current selector.
        /// </summary>
        public bool Matches(HtmlElement element)
        {
            // Check tag name
            if (TagName != null && !element.Name.Equals(TagName, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // Check ID
            if (Id != null && !Id.Equals(element.Id, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // Check that all required classes are present
            if (Classes.Any() && !Classes.All(c => element.Classes.Contains(c, StringComparer.OrdinalIgnoreCase)))
            {
                return false;
            }

            return true;
        }

        
    }
}
