using CSharpScript.Game.Module.Map.MapDefine;

namespace CSharpScript.Game.Module.WorldMap;

public class WorldMapChangeMapParams
{
	public int MarkId;

	public EMarkType MarkType;

	public int MapId;

	public int? AreaId;

	public bool? Focal;

	public bool? FocusTween;

	public EMapGravityDirection? Gravity;

	public bool? NeedTempShow;
}
