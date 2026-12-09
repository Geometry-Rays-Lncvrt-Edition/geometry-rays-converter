using System.Collections.Generic;
using Newtonsoft.Json;

namespace GeometryRaysConverter.Core.Types
{
    public class GeometryRaysObject
    {
        [JsonProperty("posX")]
        public int PosX { get; set; }

        [JsonProperty("posY")]
        public int PosY { get; set; }
        
        [JsonProperty("rotation")]
        public int Rotation { get; set; }

        [JsonProperty("noTouch")]
        public bool NoTouch { get; set; }

        [JsonProperty("hide")]
        public bool Hide { get; set; }

        [JsonProperty("layer")]
        public int Layer { get; set; }

        [JsonProperty("id")]
        public int ID { get; set; }

        [JsonProperty("selected")]
        public bool Selected { get; set; }

        [JsonProperty("properties")]
        public List<int>? Properties { get; set; }
    }
}
