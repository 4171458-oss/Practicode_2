

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    public class Selector
    {


        public string TagName { get; set; } = null;
        public string Id { get; set; } = null;
        public List<string> Classes { get; set; } = new List<string>();

        public Selector Parent { get; set; } = null;
        public Selector Child { get; set; } = null;

        public static Selector FromString(string query, List<string> validTags)
        {
            var parts = query.Split(' '); // מפריד לפי רמות בעץ
            Selector root = new Selector();
            Selector current = root;

            foreach (var part in parts)
            {
                var selector = new Selector();

                // פיצול לפי # ו-.
                string remaining = part;
                if (part.Contains("#"))
                {
                    var hashParts = remaining.Split('#', 2);
                    if (!string.IsNullOrEmpty(hashParts[0]) && validTags.Contains(hashParts[0]))
                        selector.TagName = hashParts[0];

                    var idPart = hashParts[1];
                    if (idPart.Contains("."))
                    {
                        var idAndClass = idPart.Split('.', 2);
                        selector.Id = idAndClass[0];
                        selector.Classes = idAndClass[1].Split('.').ToList();
                    }
                    else
                    {
                        selector.Id = idPart;
                    }
                }
                else if (part.Contains("."))
                {
                    var dotParts = remaining.Split('.');
                    if (validTags.Contains(dotParts[0]))
                        selector.TagName = dotParts[0];

                    selector.Classes = dotParts.Skip(1).ToList();
                }
                else
                {
                    if (validTags.Contains(remaining))
                        selector.TagName = remaining;
                }

                current.Child = selector;
                selector.Parent = current;
                current = selector;
            }

            return root.Child ?? root;
        }


    }
}