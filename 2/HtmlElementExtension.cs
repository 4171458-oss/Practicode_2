


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{

    public static class HtmlElementExtensions
    {
        // פונקציית הרחבה
        public static HashSet<HtmlElement> FindElements(this HtmlElement element, Selector selector)
        {
            var results = new HashSet<HtmlElement>();
            FindRecursive(element, selector, results);
            return results;
        }

        private static void FindRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            foreach (var desc in element.Descendants())
            {
                bool matchesCurrent =
                    (selector.TagName == null || desc.Name == selector.TagName) &&
                    (selector.Id == null || desc.Id == selector.Id) &&
                    (selector.Classes.Count == 0 || selector.Classes.All(c => desc.Classes.Contains(c)));

                if (matchesCurrent)
                {
                    // אם יש סלקטור בן, נבדוק האם יש מתאימים לו בתוך האלמנט
                    if (selector.Child != null)
                    {
                        var childMatches = desc.FindElements(selector.Child);
                        if (childMatches.Count > 0)
                        {
                            results.Add(desc); // נוסיף רק את האב שיש לו ילד תואם
                        }
                    }
                    else
                    {
                        // אין child, אז אפשר להוסיף את האלמנט עצמו
                        results.Add(desc);
                    }
                }
            }
        }

    }

}