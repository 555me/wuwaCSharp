using CSharpScript.Game.Module.Map.MapDefine;

namespace CSharpScript.Game.Module.WorldMap;

public interface IMapMarkRangeInfo
{
	Vector2D Position { get; set; }

	int? MapId { get; set; }

	EMapGravityDirection? Gravity { get; set; }

	float? Width { get; set; }

	float? Height { get; set; }
}
