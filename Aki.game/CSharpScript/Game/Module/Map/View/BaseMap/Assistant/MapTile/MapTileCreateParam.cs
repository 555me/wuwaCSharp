using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapTile;

public class MapTileCreateParam : IMapTileCreateParam
{
	public int TileX { get; set; }

	public int TileY { get; set; }

	public Vector2D AnchorOffset { get; set; }

	public Action<UTexture> LoadMapTileCallBack { get; set; }

	public Dictionary<string, string> AssetData { get; set; }

	public FColor FogDefaultColor
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public EMapType MapType { get; set; }

	public UUITextureBase MapTile { get; set; }

	public int MapId { get; set; }
}
