using _2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace _2
{
    internal class HtmlTreeBuilder
    {
        public HtmlElement BuildTree(List<string> lines)
        {
            HtmlElement root = new HtmlElement { Name = "root" };
            HtmlElement current = root;

            foreach (var line in lines)
            {
                string trimmed = line.Trim();
                if (trimmed == "html/") break;

                if (trimmed.StartsWith("/"))
                {
                    if (current.Parent != null) current = current.Parent;
                    continue;
                }

                string[] parts = trimmed.Split(new[] { ' ' }, 2);
                string tagName = parts[0];
                string remainder = parts.Length > 1 ? parts[1] : "";

                if (Array.Exists(HtmlHelper.Instance.AllTags, t => t.Equals(tagName, StringComparison.OrdinalIgnoreCase)))
                {
                    HtmlElement element = new HtmlElement { Name = tagName };

                    var matches = Regex.Matches(remainder, @"([^\s=]+)=""([^""]*)""");
                    foreach (Match match in matches)
                    {
                        string attrName = match.Groups[1].Value;
                        string attrValue = match.Groups[2].Value;
                        element.Attributes.Add($"{attrName}=\"{attrValue}\"");

                        if (attrName.Equals("id", StringComparison.OrdinalIgnoreCase))
                            element.Id = attrValue;
                        else if (attrName.Equals("class", StringComparison.OrdinalIgnoreCase))
                            element.Classes.AddRange(attrValue.Split(' ', StringSplitOptions.RemoveEmptyEntries));

                    }


                    current.Children.Add(element);
                    element.Parent = current;

                    bool selfClosing = remainder.EndsWith("/") || Array.Exists(HtmlHelper.Instance.SelfClosingTags, t => t.Equals(tagName, StringComparison.OrdinalIgnoreCase));
                    if (!selfClosing) current = element;
                }
                else
                {
                    current.InnerHtml = trimmed;
                }
            }

            return root;
        }

    }
}
