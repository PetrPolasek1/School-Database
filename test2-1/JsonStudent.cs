using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace test2_1
{
    public class JsonStudent
    {
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("Birth-Day")]
        public int BirthDay { get; set; }
        [JsonPropertyName("Birth-Month")]
        public int BirthMonth { get; set; }
        public string classId { get; set; } = string.Empty;
    }
}
