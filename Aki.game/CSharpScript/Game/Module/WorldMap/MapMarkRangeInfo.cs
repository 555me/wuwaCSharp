using CSharpScript.Game.Module.Map.MapDefine;

namespace CSharpScript.Game.Module.WorldMap;

public class MapMarkRangeInfo : IMapMarkRangeInfo
{
	public Vector2D Position { get; set; }

	public int? MapId { get; set; }

	public EMapGravityDirection? Gravity { get; set; }

	public float? Width { get; set; }

	public float? Height { get; set; }
}
