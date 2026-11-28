using LUMOS.UI;

namespace LUMOS.Design.Mosaic;

/// <summary>
/// Canonical Mosaic presentation module for LUMOS (smartphone and desktop).
/// Owns Mosaic's original 20-color accent palette and registers Mosaic's presentation pack
/// and dynamic Settings -&gt; Personalization options into <see cref="LumosPresentationRegistry"/>.
/// </summary>
public static class MosaicPresentationModule
{
    public const String PackId = "mosaic";

    public static IReadOnlyList<LumosAccentSwatch> AccentPalette => LumosPresentationRegistry.MosaicAccentPalette;

    public static IReadOnlyList<LumosPresentationSetting> PersonalizationSettings =>
        LumosPresentationRegistry.MosaicPersonalizationSettings;

    public static readonly LumosPresentationPack Pack = new(
        Id: PackId,
        Name: "Mosaic",
        Author: "Open System Query",
        Version: "1.0.0",
        Description: "Flat live-tile canvas, editorial typography, and full-bleed surfaces for phone and desktop.",
        IsBuiltIn: true,
        DefaultLauncher: "mosaic",
        DefaultDesktopShell: "mosaic",
        DefaultStatusBar: "standard",
        DefaultKeyboard: "flat",
        DefaultToasts: "top_banner",
        DefaultLockScreen: "editorial",
        DefaultActionCenter: "tiles",
        DefaultTaskSwitcher: "cards",
        TileGapDp: 10,
        StatusBarHeightDp: 34,
        ShowTileBorders: false,
        ShowKeyboardBorders: false,
        AccentPalette: LumosPresentationRegistry.MosaicAccentPalette,
        PersonalizationSettings: LumosPresentationRegistry.MosaicPersonalizationSettings);

    public static readonly LumosPresentationPack EditorialFramedPack = new(
        Id: "mosaic-framed",
        Name: "Mosaic Framed",
        Author: "Open System Query",
        Version: "1.0.0",
        Description: "Mosaic tile language with crisp hairline borders, outlined keys, and floating toasts.",
        IsBuiltIn: false,
        DefaultLauncher: "framed",
        DefaultDesktopShell: "framed",
        DefaultStatusBar: "standard",
        DefaultKeyboard: "outlined",
        DefaultToasts: "floating",
        DefaultLockScreen: "editorial",
        DefaultActionCenter: "tiles",
        DefaultTaskSwitcher: "cards",
        TileGapDp: 10,
        StatusBarHeightDp: 34,
        ShowTileBorders: true,
        ShowKeyboardBorders: true,
        AccentPalette: LumosPresentationRegistry.MosaicAccentPalette,
        PersonalizationSettings: LumosPresentationRegistry.MosaicPersonalizationSettings);

    public static void RegisterAll()
    {
        LumosPresentationRegistry.RegisterPack(Pack);
        LumosPresentationRegistry.RegisterPack(EditorialFramedPack);
    }
}
