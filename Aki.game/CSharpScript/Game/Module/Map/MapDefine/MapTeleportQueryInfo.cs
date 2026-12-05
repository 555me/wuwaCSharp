using System;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class MapTeleportQueryInfo
{
	public int MarkId { get; set; }

	public EMarkType MarkType { get; set; }

	public int MapId { get; set; }

	public int InstanceDungeonId { get; set; }

	public EMapGravityDirection Gravity { get; set; }

	public int MultiMapId { get; set; }

	public int[] ConnectMultiMapIds { get; set; } = Array.Empty<int>();

	public Vector WorldPosition { get; set; }
}
