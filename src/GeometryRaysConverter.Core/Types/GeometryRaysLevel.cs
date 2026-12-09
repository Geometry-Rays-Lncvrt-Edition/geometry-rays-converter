using System;
using System.Collections.Generic;
using System.Drawing;
using Newtonsoft.Json;

namespace GeometryRaysConverter.Core.Types
{
    public class GeometryRaysLevel
    {
        [JsonProperty("backgroundColor")]
        public Color BackgroundColor { get; set; }

        [JsonProperty("groundColor")]
        public Color GroundColor { get; set; }

        [JsonProperty("platformer")]
        public bool Platformer { get; set; }

        [JsonProperty("song")]
        public int Song { get; set; }

        [JsonProperty("objects")]
        public List<GeometryRaysObject> Objects { get; set; } = [];
    }
}
