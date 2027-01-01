using UnityEngine;

namespace HeavyHaulers.Editor
{
    /// <summary>
    /// Shared visual palette for Heavy Haulers UI generators.
    /// Inspired by SnowRunner's high-contrast utilitarian HUD with a warm
    /// Sudanese desert-construction (Atbara) color identity.
    /// Keeping palette values here prevents color drift across screens while
    /// leaving all gameplay, gearbox, and career logic untouched.
    /// </summary>
    public static class HeavyHaulersUiTheme
    {
        public static readonly Color SlatePanel = new Color(0.055f, 0.068f, 0.082f, 0.80f);
        public static readonly Color SlatePanelSolid = new Color(0.060f, 0.072f, 0.085f, 0.96f);
        public static readonly Color SlateButton = new Color(0.110f, 0.132f, 0.155f, 0.92f);
        public static readonly Color AmberAccent = new Color(0.941f, 0.659f, 0.180f, 1.00f);
        public static readonly Color AmberPressed = new Color(0.780f, 0.510f, 0.110f, 1.00f);
        public static readonly Color SandText = new Color(0.957f, 0.933f, 0.878f, 1.00f);
        public static readonly Color DustMuted = new Color(0.745f, 0.706f, 0.635f, 1.00f);
        public static readonly Color DangerRed = new Color(0.880f, 0.240f, 0.140f, 1.00f);
    }
}
