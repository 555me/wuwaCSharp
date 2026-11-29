using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapTile;

public interface IMapTileCreateParam
{
	int TileX { get; set; }

	int TileY { get; set; }

	Vector2D AnchorOffset { get; set; }

	Action<UTexture> LoadMapTileCallBack { get; set; }

	Dictionary<string, string> AssetData { get; set; }

	FColor FogDefaultColor { get; set; }

	EMapType MapType { get; set; }

	UUITextureBase MapTile { get; set; }

	int MapId { get; set; }
}
