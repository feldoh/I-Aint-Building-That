using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace IAintBuildingThat.HarmonyPatches;

public static class PlaySettingsPatch
{
	[HarmonyPatch(typeof(PlaySettings))]
	public static class PlaySettings_BuildingHiding_Patch
	{
		public static readonly Texture2D ToggleTexOn = ContentFinder<Texture2D>.Get(
			"UI/IAintBuildingThat_Toggle_On"
		);

		public static readonly Texture2D ToggleTexOff = ContentFinder<Texture2D>.Get(
			"UI/IAintBuildingThat_Toggle_Off"
		);

		[HarmonyPatch(nameof(PlaySettings.DoPlaySettingsGlobalControls))]
		[HarmonyPostfix]
		public static void DoPlaySettingsGlobalControls_Patch(WidgetRow row)
		{
			bool showHidden = IAintBuildingThat.settings.showHiddenButtons;

			// ToggleableIcon draws the icon plus a tick/cross state overlay in the upper right,
			// matching other play-setting toggles (terrain affordance, beauty display, etc.).
			// It handles the click and toggles the ref bool internally.
			Texture2D ToggleTex = showHidden ? ToggleTexOff : ToggleTexOn;

			row.ToggleableIcon(ref showHidden, ToggleTex, "Taggerung_IAintBuildingThat_ToggleVisibilityTooltip".Translate(), null, null);

			IAintBuildingThat.settings.showHiddenButtons = showHidden;
		}
	}
}
