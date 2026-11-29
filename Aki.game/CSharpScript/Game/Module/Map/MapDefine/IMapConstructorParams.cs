using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.MapDefine;

public interface IMapConstructorParams
{
	int InstanceId { get; set; }

	EMapType MapType { get; set; }

	float MapDefaultScale { get; set; }

	EMapGravityDirection? Gravity { get; set; }

	float? MarkScale { get; set; }

	float? ClickRange { get; set; }

	Dictionary<string, UTexture>? PreloadTiles { get; set; }
}
