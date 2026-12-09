using System.ComponentModel;
using GeometryRaysConverter.Core;
using Spectre.Console.Cli;

var app = new CommandApp();
app.Configure(config =>
{
    config.AddCommand<ConvertCommand>("convert")
          .WithDescription("Convert a level format to another");
});

return app.Run(args);

public enum FileKind { GD, GEORAYS }

public class ConvertSettings : CommandSettings
{
    [CommandArgument(0, "<kind>")]
    [Description("The kind of file to convert from (GD or GEORAYS type)")]
    public FileKind Kind { get; set; }

    [CommandArgument(0, "<input>")]
    [Description("Path to the file to convert")]
    public string Input { get; init; } = string.Empty;

    [CommandArgument(0, "<output>")]
    [Description("Output file location")]
    public string Output { get; init; } = string.Empty;
}

public class ConvertCommand : Command<ConvertSettings>
{
    public override int Execute(CommandContext context, ConvertSettings settings, CancellationToken cancellationToken)
    {
        if (settings.Kind == FileKind.GEORAYS)
        {
            var level = GeometryRaysParsing.ParseLevel(File.ReadAllText(settings.Input).Trim());
            if (level == null)
            {
                Console.WriteLine($"Level failed to parse. Please use a valid Geometry Rays level. This converter only supports versions {string.Join(", ", GeometryRaysParsing.validVersions)}. and will not support the level if it is newer. Please check for an update here: https://github.com/Geometry-Rays-Lncvrt-Edition/geometry-rays-converter/releases");
                return 1;
            }
            File.WriteAllText(settings.Output, $"<?xml version=\"1.0\"?><plist version=\"1.0\" gjver=\"2.0\"><dict><k>kCEK</k><i>4</i><k>k2</k><s>Geometry Rays Level</s><k>k4</k><s>{GeometryRaysConverting.ConvertGeometryRaysToGeometryDash(level)}</s><k>k21</k><i>2</i><k>k16</k><i>1</i><k>k50</k><i>45</i></dict></plist>");
        } else
        {
            Console.WriteLine("Converting from GD to Geometry Rays is not supported by the CLI yet.");
        }
        return 0;
    }
}
