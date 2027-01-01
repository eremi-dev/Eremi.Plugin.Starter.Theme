using Eremi.Hosting;

namespace Eremi.StarterTheme.Plugin.GUI;

/// <summary>
/// A plugin that does nothing but ship a theme.
/// </summary>
/// <remarks>
/// <para>
/// <b>This is the whole file, and that is on purpose.</b> Building a theme means editing
/// <c>Theme/theme.json</c>, not writing C#. That file can be downloaded straight from the theme editor in
/// the Showcase and dropped in here; it is the same format Eremi reads when a theme is imported by hand.
/// </para>
/// <para>
/// <b>No tool, no settings page, no strings.</b> A theme has no user interface — its name lives in the
/// file. That is why <c>AddLocalizationResources</c> and a <c>PluginCatalog</c>, which every other plugin
/// has, are absent here.
/// </para>
/// </remarks>
public sealed class Plugin : IEremiPlugin
{
    public void Register(FrontendOptions options) => options.AddTheme<Plugin>();
}
