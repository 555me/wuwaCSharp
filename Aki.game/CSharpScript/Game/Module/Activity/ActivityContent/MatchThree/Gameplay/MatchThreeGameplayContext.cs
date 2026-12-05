namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public class MatchThreeGameplayContext(int levelId, string traceId, int roleId = 0, bool isGm = false)
{
	public int LevelId { get; } = levelId;

	public string TraceId { get; } = traceId;

	public int RoleId { get; } = roleId;

	public bool IsGm { get; } = isGm;
}
