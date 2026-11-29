namespace CSharpScript.Game.Module.QuestMultiLine;

public static class QuestMultiLineDefine
{
	public const int HELP_ID = 617;

	public const float TIME_POINT_ALPHA = 0.5f;

	public const int FIGHT_AREA_MAX = 6;

	public const int PATH_POINT_COUNT = 100;

	public const int MILLISECONDS_PER_SECOND = 1000;

	public const int MAP_TEXTURE_SCALE = 1;

	public const int MAP_DRAG_REBOUND_X = 100;

	public const int MAP_DRAG_REBOUND_Y = 100;

	public const float MAP_DRAG_BOUNCE_DURATION = 0.3f;

	public const int MAP_DRAG_INERTIA_MULTIPLIER = 8;

	public const float MAP_DRAG_INERTIA_DURATION = 0.6f;

	public const float MAP_CENTER_ON_COMPONENT_DURATION = 0.35f;

	public const int MIN_TIME = 20;

	public const int TIPS_TIMER_DURATION_MS = 1000;

	public const float TIME_LINE_SCROLL_TOLERANCE = 0.1f;

	public static string GetUiPrefab(EUiPrefab prefab)
	{
		return prefab switch
		{
			EUiPrefab.ComponentId => "PnlMissionMapRoleItem", 
			EUiPrefab.DialogueLeft => "PnlDialogueL", 
			EUiPrefab.DialogueRight => "PnlDialogueR", 
			_ => string.Empty, 
		};
	}
}
