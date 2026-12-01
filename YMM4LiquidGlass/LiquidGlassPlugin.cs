using YukkuriMovieMaker.Plugin;
using YukkuriMovieMaker.Plugin.Update;

namespace YMM4LiquidGlass;

[PluginDetails(AuthorName = "namakemono-san", ContentId = "")]
public class LiquidGlassPlugin : IPlugin
{
    public string Name => "YMM4 Liquid Glass";

    public IPluginUpdater? Updater { get; } = new GitHubReleasesPluginUpdater<LiquidGlassPlugin>("namakemono-san", "YMM4-LiquidGlass");
}
