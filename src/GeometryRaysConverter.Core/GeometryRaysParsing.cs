using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using GeometryRaysConverter.Core.Types;

namespace GeometryRaysConverter.Core
{
    public class GeometryRaysParsing
    {
        public static string[] validVersions = {
            "BETA",
            "1.3",
            "1.4",
            "1.5",
            "1.6",
            "F-ALPHA",
            "F-1.6"
        };

        public static GeometryRaysLevel? ParseLevel(string lvlString)
        {
            var parts = lvlString.Split(";;;");
            var metadataPairs = parts[0].Split(";");
            string[] objects = { };
            string[] legacyObjects = { };

            if (parts.Length > 1)
            {
                objects = parts[1].Split(";;");
                legacyObjects = parts[1].Split(";");
            }

            var levelVersion = "";

            Color backgroundColor = Color.FromArgb(0, 0, 50);
            Color groundColor = Color.FromArgb(0, 0, 50);
            bool platformer = false;
            var levelObjects = new List<GeometryRaysObject>();
            int song = 0;

            foreach (var pair in metadataPairs)
            {
                var key = pair.Split(":")[0];
                var value = pair.Split(":")[1];

                if (key == "version")
                {
                    if (validVersions.Contains(value))
                    {
                        levelVersion = value;
                    }
                    else
                    {
                        return null;
                    }
                }
                else if (key == "cc_1001" || key == "c1001")
                {
                    var rgb = value.Split(",");

                    backgroundColor = Color.FromArgb(
                        (int)(key == "cc_1001" ? float.Parse(rgb[0]) * 255f : int.Parse(rgb[0])),
                        (int)(key == "cc_1001" ? float.Parse(rgb[1]) * 255f : int.Parse(rgb[1])),
                        (int)(key == "cc_1001" ? float.Parse(rgb[2]) * 255f : int.Parse(rgb[2]))
                    );
                }
                else if (key == "cc_1002" || key == "c1002")
                {
                    var rgb = value.Split(",");

                    groundColor = Color.FromArgb(
                        (int)(key == "cc_1002" ? float.Parse(rgb[0]) * 255f : int.Parse(rgb[0])),
                        (int)(key == "cc_1002" ? float.Parse(rgb[1]) * 255f : int.Parse(rgb[1])),
                        (int)(key == "cc_1002" ? float.Parse(rgb[2]) * 255f : int.Parse(rgb[2]))
                    );
                }
                else if (key == "song")
                {
                    if (levelVersion.StartsWith("F-"))
                    {
                        Match match = Regex.Match(value, @"^\./Resources/Music/main-level-songs/([0-9]+)\.mp3$");
                        if (match.Success && int.TryParse(match.Groups[1].Value, out int songNumber)) song = songNumber;
                    }
                    else
                    {
                        song = int.Parse(value);
                    }
                }
                else if (key == "mode")
                {
                    platformer = value == "2";
                }
            }

            if (levelVersion.StartsWith("F-"))
            {
                foreach (var obj in objects)
                {
                    var objectData = obj.Split(";");
                    var objectValues = new Dictionary<string, string>();

                    foreach (var pair in objectData)
                    {
                        var key = pair.Split(":")[0];
                        var value = pair.Split(":")[1];

                        objectValues.Add(key, value);
                    }

                    string[] properties = { };
                    if (objectValues["id"] == "23")
                        properties = objectValues["props"].Split(",");


                    levelObjects.Add(new GeometryRaysObject
                    {
                        PosX = int.Parse(objectValues["x"]),
                        PosY = int.Parse(objectValues["y"]),
                        Rotation = int.Parse(objectValues["rot"]),
                        NoTouch = objectValues.GetValueOrDefault("no_touch", "0") == "1",
                        Hide = objectValues.GetValueOrDefault("hide", "0") == "1",
                        Layer = int.Parse(objectValues.GetValueOrDefault("layer", "-1")),
                        ID = int.Parse(objectValues["id"]),
                        Selected = false,
                        Properties = objectValues["id"] != "23" ? null : new() {
                            int.Parse(properties[0]),
                            int.Parse(properties[1]),
                            int.Parse(properties[2]),
                            int.Parse(properties[3])
                          }
                    });
                }
            }
            else
            {
                //Console.WriteLine("Loading a level made in the old client!");

                foreach (var obj in legacyObjects)
                {
                    var xyrid = obj.Split(':');
                    int objIdWhar = levelVersion == "BETA" ? int.Parse(xyrid[3]) : int.Parse(xyrid[5]);

                    int objId = objIdWhar;
                    if (objIdWhar == 20)
                        objId = 17;
                    else if (objIdWhar == 19)
                        objId = 20;
                    else if (objIdWhar == 17)
                        objId = 18;
                    else if (objIdWhar == 18)
                        objId = 19;

                    if (parts[1].Trim().Length != 0)
                    {
                        levelObjects.Add(new GeometryRaysObject
                        {
                            PosY = int.Parse(xyrid[0]),
                            PosX = int.Parse(xyrid[1]),
                            Rotation = int.Parse(xyrid[2]),
                            NoTouch = (levelVersion == "BETA" ? 0 : int.Parse(xyrid[3])) == 1,
                            Hide = (levelVersion == "BETA" ? 0 : int.Parse(xyrid[4])) == 1,
                            Layer = -1,
                            ID = objId,
                            Selected = false,
                            Properties = objId != 23 || levelVersion == "BETA" ? null : new() {
                                int.Parse(xyrid[6]),
                                int.Parse(xyrid[7]),
                                int.Parse(xyrid[8]),
                                int.Parse(xyrid[9])
                            }
                        });
                    }
                }
            }

            return new GeometryRaysLevel
            {
                BackgroundColor = backgroundColor,
                GroundColor = groundColor,
                Platformer = platformer,
                Song = song,
                Objects = levelObjects
            };
        }
    }
}
