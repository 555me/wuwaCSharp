namespace CSharpScript.Game.LevelGamePlay.AlertArea;

public static class LawlessZoneAlertAreaDefine
{
	public const float ALERT_THRESHOLD = 0f;

	public const string EXECUTION_SUSPICION_DURATION_PARAM = "LawlessZoneExecutionSuspicionDuration";

	public const float DEFAULT_EXECUTION_SUSPICION_DURATION = 5000f;

	public static int LawLessZoneStealthTagId => GameplayTagDefine.EGameplayTagId["关卡.无法地带.状态.隐身"];

	public static int LawLessZoneExecutionSuspicionTagId => GameplayTagDefine.EGameplayTagId["怪物.common.关卡.潜行感知"];

	public static int LawLessZoneAttractMonsterTagId => GameplayTagDefine.EGameplayTagId["怪物.common.关卡.无法地带.吸引怪物"];
}
