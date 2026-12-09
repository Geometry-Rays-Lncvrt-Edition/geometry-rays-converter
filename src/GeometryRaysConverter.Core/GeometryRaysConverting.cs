using GeometryRaysConverter.Core.Types;

namespace GeometryRaysConverter.Core
{
    public class GeometryRaysConverting
    {
        public static string ConvertGeometryRaysToGeometryDash(GeometryRaysLevel level)
        {
            var gdString = $"kS38,1_{level.BackgroundColor.R}_2_{level.BackgroundColor.G}_3_{level.BackgroundColor.B}_11_255_12_255_13_255_4_-1_6_1000_7_1_15_1_18_0_8_1|1_{level.GroundColor.R}_2_{level.GroundColor.G}_3_{level.GroundColor.B}_11_255_12_255_13_255_4_-1_6_1001_7_1_15_1_18_0_8_1|1_0_2_102_3_255_11_255_12_255_13_255_4_-1_6_1009_7_1_15_1_18_0_8_1|1_255_2_255_3_255_11_255_12_255_13_255_4_-1_6_1002_5_1_7_1_15_1_18_0_8_1|1_40_2_125_3_255_11_255_12_255_13_255_4_-1_6_1013_7_1_15_1_18_0_8_1|1_40_2_125_3_255_11_255_12_255_13_255_4_-1_6_1014_7_1_15_1_18_0_8_1|1_125_2_255_3_0_11_255_12_255_13_255_4_-1_6_1005_5_1_7_1_15_1_18_0_8_1|1_0_2_255_3_255_11_255_12_255_13_255_4_-1_6_1006_5_1_7_1_15_1_18_0_8_1|1_255_2_255_3_255_11_255_12_255_13_255_4_-1_6_1004_7_1_15_1_18_0_8_1|,kA13,0,kA15,0,kA16,0,kA14,,kA6,0,kA7,0,kA25,0,kA17,0,kA18,0,kS39,0,kA2,0,kA3,0,kA8,0,kA4,0,kA9,0,kA10,0,kA22,{(level.Platformer ? "1" : "0")},kA23,0,kA24,0,kA27,1,kA40,1,kA41,1,kA42,1,kA28,0,kA29,0,kA31,1,kA32,1,kA36,0,kA43,0,kA44,0,kA45,1,kA46,0,kA33,1,kA34,1,kA35,0,kA37,1,kA38,1,kA39,1,kA19,0,kA26,0,kA20,0,kA21,0,kA11,0;1,3016,2,-15,3,15,155,1,36,1,51,1,138,1;1,1755,2,0,3,15,57,1,155,2,128,2,129,2,36,1;1,8,2,0,3,15,135,1,57,1.2,155,2;1,1049,2,-15,3,45,155,1,36,1,51,2";
            foreach (var obj in level.Objects)
            {
                int id = 1;
                float x = (obj.PosX / (40f / 30f)) + 15f;
                float y = (480f - obj.PosY) / (40f / 30f) + 15f;
                obj.Rotation = ((obj.Rotation % 360) + 360) % 360;
                bool skip = false;
                string extra = string.Empty;
                switch (obj.ID)
                {
                    case 1:
                        id = 8;
                        break;
                    case 2:
                        id = 1;
                        break;
                    case 3:
                        id = 35;
                        switch (obj.Rotation)
                        {
                            case 0:
                                y -= 13f;
                                break;
                            case 270:
                                x -= 13f;
                                break;
                            case 180:
                                y += 13f;
                                break;
                            case 90:
                                x += 13f;
                                break;
                        }
                        break;
                    case 21:
                        id = 67;
                        switch (obj.Rotation)
                        {
                            case 0:
                                y -= 13f;
                                break;
                            case 270:
                                x -= 13f;
                                break;
                            case 180:
                                y += 13f;
                                break;
                            case 90:
                                x += 13f;
                                break;
                        }
                        break;
                    case 4:
                        id = 36;
                        break;
                    case 22:
                        id = 84;
                        break;
                    case 26:
                        id = 1594;
                        extra = ",155,1,156,2,11,1,36,1,51,2,56,1";
                        break;
                    case 5:
                        id = 11;
                        extra += ",128,0.75,129,0.75";
                        switch (obj.Rotation)
                        {
                            case 0:
                                y -= 15f;
                                break;
                            case 270:
                                x -= 15f;
                                break;
                            case 180:
                                y += 15f;
                                break;
                            case 90:
                                x += 15f;
                                break;
                        }
                        break;
                    case 6:
                        id = 10;
                        extra += ",128,0.75,129,0.75";
                        switch (obj.Rotation)
                        {
                            case 0:
                                y -= 15f;
                                break;
                            case 270:
                                x -= 15f;
                                break;
                            case 180:
                                y += 15f;
                                break;
                            case 90:
                                x += 15f;
                                break;
                        }
                        break;
                    case 7:
                        id = 39;
                        switch (obj.Rotation)
                        {
                            case 0:
                                y -= 9f;
                                break;
                            case 270:
                                x += 9f;
                                break;
                            case 180:
                                y += 9f;
                                break;
                            case 90:
                                x -= 9f;
                                break;
                        }
                        break;
                    case 8:
                        id = 12;
                        extra += ",128,0.75,129,0.75";
                        switch (obj.Rotation)
                        {
                            case 0:
                                y -= 15f;
                                break;
                            case 270:
                                x -= 15f;
                                break;
                            case 180:
                                y += 15f;
                                break;
                            case 90:
                                x += 15f;
                                break;
                        }
                        break;
                    case 9:
                        id = 13;
                        extra += ",128,0.75,129,0.75,111,1";
                        switch (obj.Rotation)
                        {
                            case 0:
                                y -= 15f;
                                break;
                            case 270:
                                x -= 15f;
                                break;
                            case 180:
                                y += 15f;
                                break;
                            case 90:
                                x += 15f;
                                break;
                        }
                        break;
                    case 24:
                        id = 47;
                        extra += ",128,0.75,129,0.75,111,1";
                        switch (obj.Rotation)
                        {
                            case 0:
                                y -= 15f;
                                break;
                            case 270:
                                x -= 15f;
                                break;
                            case 180:
                                y += 15f;
                                break;
                            case 90:
                                x += 15f;
                                break;
                        }
                        break;
                    case 25:
                        id = 660;
                        extra += ",128,0.75,129,0.75,111,1";
                        switch (obj.Rotation)
                        {
                            case 0:
                                y -= 15f;
                                break;
                            case 270:
                                x -= 15f;
                                break;
                            case 180:
                                y += 15f;
                                break;
                            case 90:
                                x += 15f;
                                break;
                        }
                        break;
                    case 10:
                        id = 467;
                        break;
                    case 11:
                        id = 470;
                        break;
                    case 12:
                        id = 471;
                        break;
                    case 13:
                        id = 469;
                        break;
                    case 14:
                        id = 468;
                        switch (obj.Rotation)
                        {
                            case 0:
                                y += 14.25f;
                                break;
                            case 270:
                                x -= 14.25f;
                                break;
                            case 180:
                                y -= 14.25f;
                                break;
                            case 90:
                                x += 14.25f;
                                break;
                        }
                        break;
                    case 15:
                        id = 3600;
                        extra += ",155,1,11,1,36,1,487,1";
                        break;
                    case 16:
                        id = 94;
                        break;
                    case 17:
                        id = 200;
                        extra += ",128,0.75,129,0.75";
                        switch (obj.Rotation)
                        {
                            case 0:
                                y -= 15f;
                                x += 30f;
                                break;
                            case 270:
                                x -= 15f;
                                y += 30f;
                                break;
                            case 180:
                                y += 15f;
                                x -= 30f;
                                break;
                            case 90:
                                x += 15f;
                                y -= 30f;
                                break;
                        }
                        break;
                    case 18:
                        id = 201;
                        extra += ",128,0.75,129,0.75";
                        switch (obj.Rotation)
                        {
                            case 0:
                                y -= 15f;
                                x += 30f;
                                break;
                            case 270:
                                x -= 15f;
                                y += 30f;
                                break;
                            case 180:
                                y += 15f;
                                x -= 30f;
                                break;
                            case 90:
                                x += 15f;
                                y -= 30f;
                                break;
                        }
                        break;
                    case 19:
                        id = 202;
                        extra += ",128,0.75,129,0.75";
                        switch (obj.Rotation)
                        {
                            case 0:
                                y -= 15f;
                                x += 30f;
                                break;
                            case 270:
                                x -= 15f;
                                y += 30f;
                                break;
                            case 180:
                                y += 15f;
                                x -= 30f;
                                break;
                            case 90:
                                x += 15f;
                                y -= 30f;
                                break;
                        }
                        break;
                    case 20:
                        id = 203;
                        extra += ",128,0.75,129,0.75";
                        switch (obj.Rotation)
                        {
                            case 0:
                                y -= 15f;
                                x += 30f;
                                break;
                            case 270:
                                x -= 15f;
                                y += 30f;
                                break;
                            case 180:
                                y += 15f;
                                x -= 30f;
                                break;
                            case 90:
                                x += 15f;
                                y -= 30f;
                                break;
                        }
                        break;
                    case 23:
                        id = 899;
                        extra += $",155,2,36,1,11,1,7,{(obj.Properties == null ? 255 : obj.Properties[0])},8,{(obj.Properties == null ? 255 : obj.Properties[1])},9,{(obj.Properties == null ? 255 : obj.Properties[2])},10,0,35,1,23,100{(obj.Properties == null ? 1 : obj.Properties[3]) - 1}";
                        break;
                    case 27:
                        id = 83;
                        extra += ",121,1";
                        break;
                    case 28:
                        id = 2;
                        extra += ",121,1";
                        break;
                    case 29:
                        id = 3;
                        extra += ",121,1";
                        break;
                    case 30:
                        id = 502;
                        extra += ",121,1";
                        break;
                    case 31:
                        id = 5;
                        extra += ",121,1";
                        break;
                    case 32:
                        id = 6;
                        extra += ",121,1";
                        break;
                    case 33:
                        id = 7;
                        extra += ",121,1";
                        break;
                    default:
                        skip = true;
                        break;
                }
                if (skip) continue;
                gdString += $";1,{id},2,{x},3,{y},6,{obj.Rotation}{extra}";
            }
            gdString += ";";

            return gdString;
        }
    }
}
