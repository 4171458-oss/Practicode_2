using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;using _2;
async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    var html = await response.Content.ReadAsStringAsync();
    return html;
}

// קריאה לדף האינטרנט
string html = await Load("https://learn.malkabruk.co.il/practicode/projects/pract-2");
// ניקוי רווחים וירידות שורה
string cleanHtml = new Regex(@"\s").Replace(html, " ");

// פירוק למחרוזות (תגיות או תוכן)
List<string> htmlLines = new Regex("<(.*?)>").Split(cleanHtml)
                    .Where(s => s.Length > 0).ToList();

var item = new HtmlTreeBuilder();
var htmlRoot = item.BuildTree(htmlLines);
var selector = Selector.FromString(".md-sidebar--secondary .md-nav__link", HtmlHelper.Instance.AllTags.ToList());
HashSet<HtmlElement> matchingElements = htmlRoot.FindElements(selector);

foreach (var el in matchingElements)
{
    Console.WriteLine(el.Name + " " + el.Id);
    //for (int i = 0; i < el.Classes.Count; i++)
    //{
    //    Console.WriteLine(el.Classes[i]);
    //}

}


