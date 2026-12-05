using CSharpScript.Game.Module.Map.MapDefine;

namespace CSharpScript.Game.Module.Map.Mark;

public class MarkData
{
	public required string Icon;

	public TTrackTarget? TrackTarget;

	public bool? TrackHudEnable;

	public float? TrackAutoCancelDistance;

	public int TargetInstanceOrMapId;

	public int? MultiMapId;

	public int? AreaId;
}
