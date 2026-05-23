using System.Collections.Generic;
using System.Text;

namespace UEPluginBuildTool;

public static class CommandBuilder
{
    public static string Build(EngineInfo engine, string pluginPath, string outputPath, List<string> targetPlatforms)
    {
        var sb = new StringBuilder();

        // Use quotes for paths that may contain spaces
        sb.Append('"').Append(engine.RunUatPath).Append('"');
        sb.Append(" BuildPlugin");
        sb.Append(" -Plugin=\"").Append(pluginPath).Append('"');
        sb.Append(" -Package=\"").Append(outputPath).Append('"');
        sb.Append(" -Rocket");
        sb.Append(" -DeletePackage=false");

        if (targetPlatforms.Count > 0)
        {
            sb.Append(" -TargetPlatforms=");
            sb.Append(string.Join("+", targetPlatforms));
        }

        return sb.ToString();
    }
}
