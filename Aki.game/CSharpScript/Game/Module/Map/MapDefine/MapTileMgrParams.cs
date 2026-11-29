using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class MapTileMgrParams
{
	public UUIItem MapRootItem { get; set; }

	public UUIItem TileContainer { get; set; }

	public UUITexture TileTexture { get; set; }

	public UUIItem? SubMapContainer { get; set; }

	public UUITexture? SubMapTexture { get; set; }

	public EMapType MapType { get; set; }

	public int MapId { get; set; }

	public int InstanceDungeonId { get; set; }

	public int MapVersion { get; set; }

	public Dictionary<string, UTexture>? PreloadTiles { get; set; }

	public UUIItem? SubMapMask { get; set; }

	public UUIItem? FogUnlockItem { get; set; }

	public EMapGravityDirection? Gravity { get; set; }
}
