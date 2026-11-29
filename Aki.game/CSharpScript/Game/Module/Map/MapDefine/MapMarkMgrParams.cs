using UnrealEngine;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class MapMarkMgrParams
{
	public EMapType MapType { get; set; }

	public int MapId { get; set; }

	public int InstanceDungeonId { get; set; }

	public UUIItem MarkContainer { get; set; }

	public float MarkScale { get; set; }

	public EMapGravityDirection? Gravity { get; set; }
}
