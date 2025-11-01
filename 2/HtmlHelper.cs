
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace _2
{
    public class HtmlHelper
    {
        public string[] AllTags { get; }
        public string[] SelfClosingTags { get; }

        private readonly static HtmlHelper _instance = new HtmlHelper();
        public static HtmlHelper Instance => _instance;

        private HtmlHelper()
        {

            AllTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlTags.json"));
            SelfClosingTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlVoidTags.json"));

        }

    }


}