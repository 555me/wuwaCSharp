namespace CSharpScript.Game.Module.Map.MapDefine;

public class QueryNearestTeleporterResult
{
	public int TargetMarkId;

	public EMarkType TargetMarkType;

	public MapTeleportQueryInfo? Info;

	public EQueryNearestTeleporterFailedReason? FailedReason;
}
