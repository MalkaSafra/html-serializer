using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    internal class HtmlHelper
    {
        private static readonly HtmlHelper _instance = new HtmlHelper();
        public static HtmlHelper Instance => _instance;
        public string[] HtmlTags { get; set; }
        public string[] HtmlVoidTags { get; set; }
        private HtmlHelper()
        {
            var tags = File.ReadAllText("JSON files/HtmlTags.json");
            var voidTags = File.ReadAllText("JSON files/HtmlVoidTags.json");
             HtmlTags = JsonSerializer.Deserialize<string[]>(tags);
             HtmlVoidTags = JsonSerializer.Deserialize<string[]>(voidTags);
        }
    }
}
