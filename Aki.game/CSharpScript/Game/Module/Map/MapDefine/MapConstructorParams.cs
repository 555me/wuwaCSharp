using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class MapConstructorParams : IMapConstructorParams
{
	public int InstanceId { get; set; }

	public EMapType MapType { get; set; }

	public float MapDefaultScale { get; set; }

	public EMapGravityDirection? Gravity { get; set; }

	public float? MarkScale { get; set; }

	public float? ClickRange { get; set; }

	public Dictionary<string, UTexture>? PreloadTiles { get; set; }
}
